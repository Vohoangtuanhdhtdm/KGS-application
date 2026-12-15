using kgs_api.Dtos;
using static kgs_api.Domain.Enums;

namespace kgs_api.Interfaces
{
    /// <summary>Phía CẦU của marketplace: lưu tin và gửi yêu cầu xem nhà.
    /// Tách khỏi IPropertyListingService (phía cung — đăng tin, kiểm duyệt, tìm kiếm)
    /// để hai chiều của thị trường không dồn vào một service.</summary>
    public interface IMarketplaceEngagementService
    {
        // ---- Tin đã lưu ----
        Task SaveAsync(Guid listingId, CancellationToken ct = default);
        Task UnsaveAsync(Guid listingId, CancellationToken ct = default);
        Task<IReadOnlyList<SavedListingDto>> GetSavedAsync(CancellationToken ct = default);

        // ---- Yêu cầu xem nhà ----
        Task<SentInquiryDto> CreateInquiryAsync(string slug, CreateInquiryRequest request, CancellationToken ct = default);

        /// <summary>Lưu yêu cầu xem nhà nhưng CHƯA báo chủ tin. Dành cho luồng chạy trong transaction
        /// (nhận lời mời): thông báo mang tên và số điện thoại người tìm, nên chỉ được gửi sau khi
        /// transaction đã commit — gọi <see cref="NotifyOwnerOfInquiryAsync"/> lúc đó.</summary>
        Task<Guid> CreateInquiryWithoutNotifyAsync(string slug, CreateInquiryRequest request, CancellationToken ct = default);

        /// <summary>Báo chủ tin có yêu cầu xem nhà mới (kèm tên, số điện thoại người gửi).</summary>
        Task NotifyOwnerOfInquiryAsync(Guid inquiryId, CancellationToken ct = default);
        Task<IReadOnlyList<SentInquiryDto>> GetSentInquiriesAsync(CancellationToken ct = default);
        Task<IReadOnlyList<ReceivedInquiryDto>> GetReceivedInquiriesAsync(InquiryStatus? status, CancellationToken ct = default);
        Task<ReceivedInquiryDto> UpdateInquiryStatusAsync(Guid inquiryId, UpdateInquiryStatusRequest request, CancellationToken ct = default);
    }
}
