using System.Security.Cryptography;
using System.Text;
using kgs_api.Common;
using kgs_api.Domain.Entity;
using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Domain.Rules;
using kgs_api.Dtos;
using kgs_api.Interfaces;
using kgs_api.Repositories;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using static kgs_api.Common.Common;
using static kgs_api.Domain.Enums;

namespace kgs_api.Services
{
    /// <summary>Ghép đôi hai chiều giữa chủ tin và người đang tìm nhà.
    ///
    /// "Khớp" ở đây dùng ĐÚNG <see cref="SavedSearchService.BuildMatchQuery"/> — cùng một định
    /// nghĩa với email báo tin mới. Hai bên mà hiểu "khớp" khác nhau thì sẽ có chuyện chủ tin
    /// mời một người mà tin của mình không hề lọt vào bộ lọc của họ, và người đó nhận một lời
    /// mời vô nghĩa — đúng loại làm phiền mà tính năng này phải tránh.</summary>
    public sealed class MatchmakingService : IMatchmakingService
    {
        /// <summary>Lời mời chưa trả lời quá chừng này ngày thì coi như hết hạn: chủ tin có thể
        /// đã cho thuê, người tìm có thể đã tìm được nhà.</summary>
        public static readonly TimeSpan InvitationLifetime = InvitationClaim.Lifetime;

        /// <summary>Trần lời mời mỗi chủ tin trong 24 giờ — đủ cho người có vài tin làm việc
        /// nghiêm túc, không đủ để rải lời mời hàng loạt.</summary>
        public const int MaxInvitationsPerDay = 30;

        private const string AlreadyAnswered = "Bạn đã trả lời lời mời này rồi.";

        /// <summary>Số nhu cầu tối đa đem ra đối chiếu mỗi lần (mới bật trước), tính SAU lọc sơ theo
        /// loại tin và tỉnh/thành — trần cứng cho khối lượng truy vấn khớp.</summary>
        private const int MaxDemandsScanned = 300;

        /// <summary>Số nhu cầu gộp vào một câu SQL (UNION ALL). 300 nhu cầu = 12 lượt hỏi CSDL thay
        /// vì 300–600 như khi mỗi nhu cầu một truy vấn.</summary>
        private const int MatchBatchSize = 25;

        private readonly IRepository<Listing> _listings;
        private readonly IRepository<SavedSearch> _searches;
        private readonly IRepository<ListingInvitation> _invitations;
        private readonly IRepository<ListingInquiry> _inquiries;
        private readonly IMarketplaceEngagementService _engagement;
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _currentUser;
        private readonly GeometryFactory _geometryFactory;
        private readonly INotificationSender _notifier;
        private readonly ILogger<MatchmakingService> _logger;

        public MatchmakingService(
            IRepository<Listing> listings,
            IRepository<SavedSearch> searches,
            IRepository<ListingInvitation> invitations,
            IRepository<ListingInquiry> inquiries,
            IMarketplaceEngagementService engagement,
            IUnitOfWork uow,
            ICurrentUserService currentUser,
            GeometryFactory geometryFactory,
            INotificationSender notifier,
            ILogger<MatchmakingService> logger)
        {
            _listings = listings; _searches = searches; _invitations = invitations;
            _inquiries = inquiries; _engagement = engagement; _uow = uow;
            _currentUser = currentUser; _geometryFactory = geometryFactory;
            _notifier = notifier; _logger = logger;
        }

        // ==================== PHÍA CHỦ TIN ====================

        public async Task<IReadOnlyList<ListingDemandCountDto>> GetDemandCountsAsync(CancellationToken ct = default)
        {
            var uid = _currentUser.UserId;
            var mine = _listings.Query().AsNoTracking().Where(l => l.Asset.UserId == uid);
            var kinds = await mine.Where(l => l.Status == ListingStatus.Approved)
                .Select(l => new { l.Type, l.Asset.Address.City })
                .Distinct()
                .ToListAsync(ct);
            if (kinds.Count == 0)
                return Array.Empty<ListingDemandCountDto>();

            // Không tin nào của tôi cùng loại, cùng tỉnh với nhu cầu thì khỏi đem đối chiếu.
            var demands = await LoadCandidateDemandsAsync(
                uid, c => kinds.Any(k => PassesPrefilter(c, k.Type, k.City)), ct);

            // Mỗi cặp (nhu cầu, tin CỦA TÔI lọt vào nhu cầu đó), theo bản nới giá — bao cả khớp
            // hoàn toàn lẫn gần khớp, đúng hai nhóm chủ tin thấy khi mở danh sách.
            var hits = await MatchAsync(mine, demands, ct);
            return hits.GroupBy(h => h.ListingId)
                .Select(g => new ListingDemandCountDto(g.Key, g.Count()))
                .ToList();
        }

        public async Task<IReadOnlyList<AnonymousDemandDto>> GetDemandsForListingAsync(
            Guid listingId, CancellationToken ct = default)
        {
            var uid = _currentUser.UserId;
            var listing = await GetOwnedApprovedListingAsync(listingId, uid, ct);

            var invited = await _invitations.Query().AsNoTracking()
                .Where(i => i.ListingId == listingId && i.SavedSearchId != null)
                .ToDictionaryAsync(i => i.SavedSearchId!.Value, ct);

            var demands = await LoadCandidateDemandsAsync(
                uid, c => PassesPrefilter(c, listing.Type, listing.City), ct);
            var matched = await MatchedDemandIdsAsync(listingId, demands, ct);

            var result = new List<AnonymousDemandDto>();
            foreach (var (s, c) in demands)
            {
                if (!matched.Contains(s.Id)) continue;
                invited.TryGetValue(s.Id, out var inv);
                result.Add(ToAnonymous(s, c, listing.Location, inv,
                    ClassifyByPrice(c, listing.Price, listing.MonthlyCost)));
            }
            // Chưa mời lên trước, rồi khớp hoàn toàn trước gần khớp, rồi nhu cầu mới bật trước —
            // chủ tin nhìn vào là thấy việc cần làm.
            return result
                .OrderBy(d => d.InvitationStatus is null ? 0 : 1)
                .ThenBy(d => d.MatchKind)
                .ThenByDescending(d => d.ActiveSince)
                .ToList();
        }

        public async Task<int> CountMatchingDemandsAsync(Guid listingId, CancellationToken ct = default)
        {
            var listing = await LoadListingAsync(listingId, ownerId: null, ct);
            if (listing.Status != ListingStatus.Approved) return 0;

            var demands = await LoadCandidateDemandsAsync(
                listing.OwnerId, c => PassesPrefilter(c, listing.Type, listing.City), ct);
            return (await MatchedDemandIdsAsync(listingId, demands, ct)).Count;
        }

        public async Task<AnonymousDemandDto> InviteAsync(
            Guid listingId, InviteRequest request, CancellationToken ct = default)
        {
            var uid = _currentUser.UserId;
            var listing = await GetOwnedApprovedListingAsync(listingId, uid, ct);

            var demand = await _searches.Query().AsNoTracking()
                .Where(DemandExpiry.OpenAt(DateTime.UtcNow))
                .FirstOrDefaultAsync(s => s.Id == request.DemandId, ct)
                ?? throw new NotFoundException("Nhu cầu này không còn mở cho chủ tin.");

            if (demand.UserId == uid)
                throw new ValidationFailedException("Đây là nhu cầu của chính bạn.");

            // Kiểm tra lại phía máy chủ: client có thể gửi bất kỳ mã nhu cầu nào, kể cả nhu cầu
            // mà tin này không hề khớp.
            var criteria = SavedSearchService.Deserialize(demand.CriteriaJson);
            if (await ClassifyAsync(criteria, listing, ct) is not { } match)
                throw new ValidationFailedException("Tin này không khớp nhu cầu đó nên không mời được.");

            var offerError = InvitationOffer.Validate(request.OfferPrice, request.OfferNote, listing.Price);
            if (offerError is not null) throw new ValidationFailedException(offerError);

            if (await _invitations.Query().AnyAsync(
                    i => i.ListingId == listingId && i.SavedSearchId == demand.Id, ct))
                throw new ConflictException(UniqueConflicts.InvitationOncePerDemandMessage);

            var since = DateTime.UtcNow.AddDays(-1);
            var today = await _invitations.Query()
                .CountAsync(i => i.OwnerUserId == uid && i.CreatedAt > since, ct);
            if (today >= MaxInvitationsPerDay)
                throw new ConflictException(
                    $"Mỗi ngày chỉ gửi được tối đa {MaxInvitationsPerDay} lời mời. Hãy thử lại sau.");

            var invitation = new ListingInvitation
            {
                ListingId = listingId,
                SavedSearchId = demand.Id,
                OwnerUserId = uid,
                SeekerUserId = demand.UserId,
                Message = string.IsNullOrWhiteSpace(request.Message) ? null : request.Message.Trim(),
                OfferPrice = request.OfferPrice,
                OfferNote = string.IsNullOrWhiteSpace(request.OfferNote) ? null : request.OfferNote.Trim(),
                Status = InvitationStatus.Pending,
                // Gán tường minh: hạn mức mỗi ngày và hạn 14 ngày đều tính từ cột này, không
                // được phụ thuộc vào chuyện DbContext có tự điền CreatedAt hay không.
                CreatedAt = DateTime.UtcNow
            };
            await _invitations.AddAsync(invitation, ct);
            await _uow.SaveChangesAsync(ct);

            var loiNhan = invitation.Message is null ? "" : $" Lời nhắn của chủ nhà: \"{invitation.Message}\".";
            if (invitation.OfferPrice is not null || invitation.OfferNote is not null)
                loiNhan += " Kèm ưu đãi riêng cho bạn"
                           + (invitation.OfferPrice is { } op ? $": giá {op:#,0} đ thay vì {listing.Price:#,0} đ" : "")
                           + (invitation.OfferNote is null ? "" : $" — {invitation.OfferNote}")
                           + ".";
            await NotifyAsync(
                demand.UserId,
                $"Chủ nhà mời bạn xem nhà: {listing.Title}",
                $"Tin này khớp nhu cầu \"{demand.Name}\" bạn đang tìm.{loiNhan} " +
                "Chủ nhà chưa biết bạn là ai — thông tin liên hệ chỉ được gửi đi khi bạn nhận lời.",
                "/nhu-cau", "Xem lời mời", ct);

            return ToAnonymous(demand, criteria, listing.Location, invitation, match);
        }

        // ==================== PHÍA NGƯỜI TÌM ====================

        public async Task<IReadOnlyList<SeekerInvitationDto>> GetMyInvitationsAsync(CancellationToken ct = default)
            => await ProjectSeeker(_invitations.Query().AsNoTracking()
                    .Where(i => i.SeekerUserId == _currentUser.UserId)
                    .OrderByDescending(i => i.CreatedAt))
                .ToListAsync(ct);

        public async Task<SeekerInvitationDto> RespondAsync(
            Guid invitationId, RespondInvitationRequest request, CancellationToken ct = default)
        {
            var uid = _currentUser.UserId;
            // Đọc KHÔNG theo dõi: trạng thái lời mời chỉ được đổi qua câu UPDATE có điều kiện bên
            // dưới, không qua change tracker (đọc rồi ghi thì hai yêu cầu đồng thời cùng thấy "Chờ").
            var inv = await _invitations.Query().AsNoTracking()
                .Where(i => i.Id == invitationId && i.SeekerUserId == uid)
                .Select(i => new
                {
                    i.ListingId, i.Status, i.CreatedAt, i.OfferPrice, i.OfferNote,
                    ListingStatus = i.Listing.Status, i.Listing.Slug, i.Listing.Price
                })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Không tìm thấy lời mời.");

            // Kiểm trước để trả lỗi dễ hiểu trong trường hợp thường gặp; chốt chặn thật là câu
            // UPDATE có điều kiện trong transaction.
            if (inv.Status != InvitationStatus.Pending)
                throw new ConflictException(AlreadyAnswered);
            if (IsExpired(inv.CreatedAt))
                throw new ConflictException("Lời mời đã hết hạn.");
            if (request.Accept && (inv.ListingStatus != ListingStatus.Approved || inv.Slug is null))
                throw new ConflictException("Tin này không còn hiển thị — chủ nhà có thể đã cho thuê.");

            var now = DateTime.UtcNow;
            if (request.Accept) InputRules.ViewingTime(request.PreferredViewingAt, now);
            var target = request.Accept ? InvitationStatus.Accepted : InvitationStatus.Declined;
            Guid? newInquiryId = null;

            await using (var tx = await _uow.BeginTransactionAsync(ct))
            {
                // Chiếm lời mời: chỉ một yêu cầu đổi được Chờ → Nhận lời/Từ chối. Câu UPDATE giữ khoá
                // dòng tới khi commit, nên yêu cầu đồng thời phải chờ rồi thấy 0 dòng → 409. Lỗi ở
                // bất kỳ bước nào sau đây thì transaction rollback, lời mời quay về "Chờ".
                var claimed = await _invitations.Query()
                    .Where(InvitationClaim.Claimable(invitationId, uid, now))
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(i => i.Status, target)
                        .SetProperty(i => i.RespondedAt, (DateTime?)now)
                        // ExecuteUpdate bỏ qua AuditableEntityInterceptor: tự điền dấu vết sửa.
                        .SetProperty(i => i.UpdatedAt, (DateTime?)now)
                        .SetProperty(i => i.UpdatedBy, uid), ct);
                if (claimed == 0)
                    throw new ConflictException(AlreadyAnswered);

                if (request.Accept)
                {
                    // Nhận lời = gửi một yêu cầu xem nhà bình thường. Nhờ vậy chủ tin nhận nó ở
                    // đúng hộp thư quen thuộc, kèm liên hệ của người tìm, và luồng hẹn xem nhà chạy
                    // tiếp mà không cần đường riêng. Chưa báo chủ tin ở đây: thông báo mang danh
                    // tính người tìm, chỉ gửi sau khi commit.
                    var message = "Nhận lời mời xem nhà của bạn."
                                  + (string.IsNullOrWhiteSpace(request.Message) ? "" : " " + request.Message.Trim());
                    Guid inquiryId;
                    try
                    {
                        inquiryId = await _engagement.CreateInquiryWithoutNotifyAsync(
                            inv.Slug!, new CreateInquiryRequest(message, request.PreferredViewingAt), ct);
                        newInquiryId = inquiryId;
                    }
                    catch (ConflictException)
                    {
                        // Người tìm đã tự gửi yêu cầu cho tin này từ trước và chủ tin chưa xử lý
                        // xong: gắn lời mời vào chính yêu cầu đó thay vì báo lỗi.
                        inquiryId = await _inquiries.Query()
                            .Where(i => i.ListingId == inv.ListingId && i.FromUserId == uid
                                        && (i.Status == InquiryStatus.New
                                            || i.Status == InquiryStatus.Contacted
                                            || i.Status == InquiryStatus.Viewed))
                            .Select(i => i.Id)
                            .FirstAsync(ct);
                    }

                    // Ghi cứng ưu đãi vào yêu cầu xem nhà: cả hai bên cùng thấy đúng con số đã hứa
                    // trong hộp thư, kể cả khi tin đổi giá sau đó.
                    // Giá ưu đãi chỉ ghi khi còn thấp hơn giá tin lúc nhận lời (xem InvitationOffer.Effective).
                    var offerPrice = InvitationOffer.Effective(inv.OfferPrice, inv.Price);
                    if (offerPrice is not null || inv.OfferNote is not null)
                    {
                        var inquiry = await _inquiries.Query().FirstAsync(i => i.Id == inquiryId, ct);
                        if (inquiry.OfferPrice is null && inquiry.OfferNote is null)
                        {
                            inquiry.OfferPrice = offerPrice;
                            inquiry.OfferNote = inv.OfferNote;
                            await _uow.SaveChangesAsync(ct);
                        }
                    }

                    await _invitations.Query()
                        .Where(i => i.Id == invitationId)
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(i => i.InquiryId, (Guid?)inquiryId)
                            .SetProperty(i => i.UpdatedAt, (DateTime?)now)
                            .SetProperty(i => i.UpdatedBy, uid), ct);
                }

                await tx.CommitAsync(ct);
            }

            // Sau commit mới báo chủ tin (kèm tên, số điện thoại người tìm). Hỏng gửi thì yêu cầu
            // xem nhà vẫn nằm trong hộp thư /yeu-cau của chủ tin.
            if (newInquiryId is { } createdId)
                await _engagement.NotifyOwnerOfInquiryAsync(createdId, ct);

            return await ProjectSeeker(_invitations.Query().AsNoTracking().Where(i => i.Id == invitationId))
                .FirstAsync(ct);
        }

        // ==================== Nội bộ ====================

        /// <summary>Nhu cầu đang mở (trừ của chính chủ tin), đã lọc sơ, tối đa
        /// <see cref="MaxDemandsScanned"/> nhu cầu mới bật nhất.
        ///
        /// Đọc hết nhu cầu đang mở rồi mới lọc sơ và cắt trần: cắt trần trước (như trước đây) thì
        /// 300 nhu cầu mới nhất ở một tỉnh đẩy mất mọi nhu cầu ở tỉnh khác. Tiêu chí nằm trong jsonb
        /// nên lọc tỉnh/loại tin bằng SQL cần chỉ mục riêng; số nhu cầu đang mở có trần tự nhiên vì
        /// mỗi nhu cầu chỉ mở 30 ngày.</summary>
        private async Task<List<(SavedSearch Demand, PublicListingSearchQuery Criteria)>> LoadCandidateDemandsAsync(
            string ownerId, Func<PublicListingSearchQuery, bool> passesPrefilter, CancellationToken ct)
        {
            var newestFirst = await _searches.Query().AsNoTracking()
                .Where(DemandExpiry.OpenAt(DateTime.UtcNow))
                .Where(s => s.UserId != ownerId)
                .OrderByDescending(s => s.DiscoverableSince)
                .ToListAsync(ct);
            return SelectCandidates(newestFirst, passesPrefilter, MaxDemandsScanned);
        }

        /// <summary>Lọc sơ TRƯỚC, cắt trần SAU, giữ thứ tự mới bật trước.</summary>
        public static List<(SavedSearch Demand, PublicListingSearchQuery Criteria)> SelectCandidates(
            IEnumerable<SavedSearch> newestFirst, Func<PublicListingSearchQuery, bool> passesPrefilter, int max)
            => newestFirst
                .Select(s => (Demand: s, Criteria: SavedSearchService.Deserialize(s.CriteriaJson)))
                .Where(x => passesPrefilter(x.Criteria))
                .Take(max)
                .ToList();

        /// <summary>Một cặp (nhu cầu, tin) lọt bộ lọc nới giá của nhu cầu.</summary>
        public sealed class DemandHit
        {
            public Guid DemandId { get; init; }
            public Guid ListingId { get; init; }
        }

        /// <summary>Một câu SQL (UNION ALL) trả mọi cặp (nhu cầu, tin) khớp trong lô, theo bản nới giá
        /// (nếu có) — bao cả khớp hoàn toàn lẫn gần khớp; phân loại sau bằng <see cref="ClassifyByPrice"/>.
        /// Mỗi nhánh vẫn đi qua đúng <see cref="SavedSearchService.BuildMatchQuery"/>.</summary>
        public static IQueryable<DemandHit> BuildDemandHitsQuery(
            IQueryable<Listing> listings,
            IReadOnlyList<(Guid DemandId, PublicListingSearchQuery Criteria)> demands,
            GeometryFactory geometryFactory)
        {
            if (demands.Count == 0) throw new ArgumentException("Lô nhu cầu rỗng.", nameof(demands));
            IQueryable<DemandHit>? query = null;
            foreach (var (demandId, criteria) in demands)
            {
                var id = demandId;
                var part = SavedSearchService
                    .BuildMatchQuery(listings, NearMatch.Relax(criteria) ?? criteria, geometryFactory)
                    .Select(l => new DemandHit { DemandId = id, ListingId = l.Id });
                query = query is null ? part : query.Concat(part);
            }
            return query!;
        }

        private async Task<List<DemandHit>> MatchAsync(
            IQueryable<Listing> listings,
            IReadOnlyList<(SavedSearch Demand, PublicListingSearchQuery Criteria)> demands,
            CancellationToken ct)
        {
            var hits = new List<DemandHit>();
            foreach (var chunk in demands.Chunk(MatchBatchSize))
                hits.AddRange(await BuildDemandHitsQuery(
                        listings, chunk.Select(d => (d.Demand.Id, d.Criteria)).ToList(), _geometryFactory)
                    .ToListAsync(ct));
            return hits;
        }

        private async Task<HashSet<Guid>> MatchedDemandIdsAsync(
            Guid listingId,
            IReadOnlyList<(SavedSearch Demand, PublicListingSearchQuery Criteria)> demands,
            CancellationToken ct)
            => (await MatchAsync(_listings.Query().AsNoTracking().Where(l => l.Id == listingId), demands, ct))
                .Select(h => h.DemandId)
                .ToHashSet();

        private Task<bool> MatchesAsync(PublicListingSearchQuery c, Guid listingId, CancellationToken ct)
            => SavedSearchService
                .BuildMatchQuery(_listings.Query().AsNoTracking().Where(l => l.Id == listingId), c, _geometryFactory)
                .AnyAsync(ct);

        /// <summary>Lọc sơ TRONG BỘ NHỚ trước khi hỏi CSDL: nhu cầu ghi loại tin hay tỉnh/thành
        /// khác với tin thì chắc chắn không khớp. Phần lớn nhu cầu rơi ở đây, nên số truy vấn
        /// so khớp giảm theo số khu vực chứ không theo tổng số nhu cầu.</summary>
        public static bool PassesPrefilter(PublicListingSearchQuery c, ListingType listingType, string listingCity)
            => (c.Type is null || c.Type == listingType)
               && (string.IsNullOrWhiteSpace(c.City)
                   || AdministrativeNames.CanonicalCity(c.City) == AdministrativeNames.CanonicalCity(listingCity));

        /// <summary>Nhu cầu khớp tin này thế nào: hoàn toàn, gần khớp theo giá (kèm % vượt ngân
        /// sách), hay không khớp (null). Một truy vấn (bản nới giá), chỉ sau khi đã qua lọc sơ.</summary>
        private async Task<(DemandMatchKind Kind, int? OverBudgetPercent)?> ClassifyAsync(
            PublicListingSearchQuery c, ListingInfo l, CancellationToken ct)
        {
            if (!PassesPrefilter(c, l.Type, l.City)) return null;
            if (!await MatchesAsync(NearMatch.Relax(c) ?? c, l.Id, ct)) return null;
            return ClassifyByPrice(c, l.Price, l.MonthlyCost);
        }

        /// <summary>Phân loại một tin ĐÃ lọt bộ lọc nới giá của nhu cầu. Bản nới chỉ khác bản gốc ở
        /// trần giá và trần tổng chi phí (NearMatch.Relax), nên tin khớp bản gốc khi và chỉ khi nó
        /// nằm trong cả hai trần — so trong bộ nhớ, đúng hai phép so của ListingSearchFilter
        /// (Price ≤ PriceMax, tổng chi phí cố định ≤ TotalCostMax), khỏi một truy vấn thứ hai.</summary>
        public static (DemandMatchKind Kind, int? OverBudgetPercent) ClassifyByPrice(
            PublicListingSearchQuery c, decimal price, decimal monthlyCost)
        {
            var withinPrice = c.PriceMax is not { } pm || price <= pm;
            var withinTotal = c.TotalCostMax is not { } tm || monthlyCost <= tm;
            if (withinPrice && withinTotal) return (DemandMatchKind.Exact, null);

            var over = Math.Max(
                c.PriceMax is { } pm2 ? NearMatch.OverBudgetPercent(price, pm2) : 0,
                c.TotalCostMax is { } tm2 ? NearMatch.OverBudgetPercent(monthlyCost, tm2) : 0);
            return (DemandMatchKind.NearPrice, over);
        }

        private sealed record ListingInfo(
            Guid Id, string OwnerId, string Title, ListingStatus Status, Point? Location,
            ListingType Type, string City, decimal Price, decimal MonthlyCost);

        /// <summary><paramref name="ownerId"/> null = không kiểm chủ sở hữu (tác vụ nền).</summary>
        private async Task<ListingInfo> LoadListingAsync(Guid listingId, string? ownerId, CancellationToken ct)
        {
            var l = await _listings.Query().AsNoTracking()
                .Where(x => x.Id == listingId && (ownerId == null || x.Asset.UserId == ownerId))
                .Select(x => new
                {
                    x.Id, x.Asset.UserId, x.Title, x.Status, x.Asset.Location, x.Type, x.Asset.Address.City,
                    x.Price, x.Terms.ServiceFee, x.Terms.ParkingFee, x.Terms.InternetFee,
                })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Không tìm thấy tin đăng.");
            return new ListingInfo(l.Id, l.UserId, l.Title, l.Status, l.Location, l.Type, l.City, l.Price,
                l.Price + (l.ServiceFee ?? 0) + (l.ParkingFee ?? 0) + (l.InternetFee ?? 0));
        }

        private async Task<ListingInfo> GetOwnedApprovedListingAsync(Guid listingId, string uid, CancellationToken ct)
        {
            var l = await LoadListingAsync(listingId, uid, ct);
            if (l.Status != ListingStatus.Approved)
                throw new ValidationFailedException("Chỉ tin đang hiển thị mới mời được người xem.");
            return l;
        }

        private static bool IsExpired(DateTime createdAt)
            => DateTime.UtcNow - createdAt > InvitationLifetime;

        private static AnonymousDemandDto ToAnonymous(
            SavedSearch s, PublicListingSearchQuery c, Point? listingLocation, ListingInvitation? inv,
            (DemandMatchKind Kind, int? OverBudgetPercent) match)
        {

            double? distance = null;
            if (c.Latitude is not null && c.Longitude is not null && listingLocation is not null)
                distance = Haversine(c.Latitude.Value, c.Longitude.Value, listingLocation.Y, listingLocation.X);

            var safe = AnonymizeCriteria(c);

            return new AnonymousDemandDto(
                s.Id, Alias(s.Id), safe, distance is null ? null : DistanceBand(distance.Value),
                s.DemandNote, s.DiscoverableSince ?? s.CreatedAt,
                inv?.Status, inv?.CreatedAt,
                inv is { Status: InvitationStatus.Pending } && IsExpired(inv.CreatedAt),
                match.Kind, match.OverBudgetPercent,
                c.Occupants, c.AvailableBy, c.PetsAllowed,
                inv?.OfferPrice, inv?.OfferNote);
        }

        /// <summary>Khoảng cách THÔ: chỉ trả về cận trên của một trong vài dải (1 / 2 / 5 / 10 km).
        ///
        /// Không trả khoảng cách chính xác, kể cả đã làm tròn 100 m: một chủ tin có vài tin ở
        /// các vị trí khác nhau, nhìn cùng một nhu cầu từ ba tin là đo tam giác ra được điểm
        /// người tìm ghim — thường chính là chỗ làm của họ. Dải thô đủ để chủ tin biết "người
        /// này tìm quanh đây", không đủ để định vị.</summary>
        /// <summary>Tiêu chí như chủ tin được thấy. Bỏ toạ độ và vùng đi tới — điểm ghim thường là
        /// chỗ làm hay nhà người thân.
        ///
        /// Bán kính cũng phải làm thô: tin đã khớp nghĩa là nó nằm trong bán kính quanh điểm ghim,
        /// nên bán kính thật 300 m cho chủ tin biết điểm ghim cách tin mình dưới 300 m — chính thứ
        /// dải khoảng cách thô đang che. Làm tròn LÊN theo cùng các dải (1 / 2 / 5 / 10 km, trên đó
        /// bội 5 km) thì bán kính không nói gì hơn dải khoảng cách.</summary>
        public static PublicListingSearchQuery AnonymizeCriteria(PublicListingSearchQuery c)
            => c with
            {
                Latitude = null,
                Longitude = null,
                Within = null,
                RadiusMeters = c.RadiusMeters is { } r ? CoarseRadius(r) : null,
            };

        private static double CoarseRadius(double meters)
            => meters <= 1000 ? 1000
                : meters <= 2000 ? 2000
                : meters <= 5000 ? 5000
                : meters <= 10000 ? 10000
                : Math.Ceiling(meters / 5000) * 5000;

        private static double DistanceBand(double meters)
            => meters < 1000 ? 1000 : meters < 2000 ? 2000 : meters < 5000 ? 5000 : 10000;

        /// <summary>Bí danh ổn định cho một nhu cầu. Băm mã nhu cầu chứ không dùng thẳng mã:
        /// bí danh chỉ để nhìn phân biệt, không nên là thứ đoán ngược được.</summary>
        private static string Alias(Guid id)
        {
            var h = SHA256.HashData(Encoding.UTF8.GetBytes(id.ToString()));
            return $"Người tìm #{Convert.ToHexString(h, 0, 2)}";
        }

        private static double Haversine(double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6_371_008.8;
            double rad(double d) => d * Math.PI / 180;
            var dLat = rad(lat2 - lat1);
            var dLng = rad(lng2 - lng1);
            var h = Math.Pow(Math.Sin(dLat / 2), 2)
                    + Math.Cos(rad(lat1)) * Math.Cos(rad(lat2)) * Math.Pow(Math.Sin(dLng / 2), 2);
            return 2 * R * Math.Asin(Math.Min(1, Math.Sqrt(h)));
        }

        private static IQueryable<SeekerInvitationDto> ProjectSeeker(IQueryable<ListingInvitation> q)
        {
            var cutoff = DateTime.UtcNow - InvitationLifetime;
            return q.Select(i => new SeekerInvitationDto(
                i.Id, i.ListingId, i.Listing.Slug!, i.Listing.Title,
                i.Listing.Images.OrderBy(x => x.SortOrder).Select(x => x.File.Url).FirstOrDefault(),
                i.Listing.Price, i.Listing.Type, i.Listing.RentPaymentCycle,
                i.Listing.Asset.Address.City, i.Listing.Asset.Address.District,
                i.Listing.Asset.User.Name,
                i.Message,
                i.SavedSearch != null ? i.SavedSearch.Name : null,
                i.Status,
                i.Status == InvitationStatus.Pending && i.CreatedAt < cutoff,
                i.CreatedAt, i.RespondedAt,
                // Cùng quy tắc InvitationOffer.Effective, viết dạng EF dịch được: tin đã hạ giá
                // xuống bằng/dưới mức ưu đãi thì không còn "giá cho riêng bạn" để hiện.
                i.OfferPrice < i.Listing.Price ? i.OfferPrice : null,
                i.OfferNote));
        }

        private async Task NotifyAsync(
            string userId, string title, string body, string link, string label, CancellationToken ct)
        {
            try
            {
                await _notifier.SendAsync(userId, title, body, link, label, ct);
            }
            catch (Exception ex)
            {
                // Không gửi được email không được phép làm hỏng lời mời đã lưu.
                _logger.LogWarning(ex, "Không gửi được thông báo lời mời tới {UserId}", userId);
            }
        }
    }
}
