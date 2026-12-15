using System.Text.Json;
using kgs_api.Data;
using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;
using kgs_api.Services;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using static kgs_api.Domain.Enums;

namespace kgs_api.Tests;

/// <summary>Ghép đôi: gom truy vấn khớp, chọn nhu cầu đem đối chiếu, phân loại khớp/gần khớp theo
/// giá và làm thô bán kính trước khi trả cho chủ tin.</summary>
public class MatchmakingBatchTests
{
    private const string Hcm = "Thành phố Hồ Chí Minh";
    private const string HaNoi = "Thành phố Hà Nội";

    private static readonly PublicListingSearchQuery Base = new(
        Type: null, City: null, District: null, PriceMin: null, PriceMax: null,
        BedroomsMin: null, Keyword: null, Latitude: null, Longitude: null,
        RadiusMeters: null, TotalCostMax: null, PetsAllowed: null, CurfewFree: null,
        SharedWithOwner: null, AvailableBy: null, Amenities: null, SortBy: null);

    // ---------- Phân loại theo giá (sau khi tin đã lọt bộ lọc nới giá) ----------

    [Fact]
    public void KhongCoTranGia_KhopHoanToan()
        => Assert.Equal((DemandMatchKind.Exact, (int?)null),
            MatchmakingService.ClassifyByPrice(Base, 5_000_000, 5_300_000));

    [Fact]
    public void GiaTrongTran_KhopHoanToan()
        => Assert.Equal((DemandMatchKind.Exact, (int?)null),
            MatchmakingService.ClassifyByPrice(Base with { PriceMax = 5_000_000 }, 5_000_000, 5_300_000));

    [Fact]
    public void GiaVuotTran_GanKhop_KemPhanTramVuot()
        => Assert.Equal((DemandMatchKind.NearPrice, (int?)6),
            MatchmakingService.ClassifyByPrice(Base with { PriceMax = 5_000_000 }, 5_300_000, 5_300_000));

    [Fact]
    public void TongChiPhiVuotTran_GanKhop_TinhTrenTongChiPhi()
        => Assert.Equal((DemandMatchKind.NearPrice, (int?)8),
            MatchmakingService.ClassifyByPrice(Base with { TotalCostMax = 5_000_000 }, 4_900_000, 5_400_000));

    [Fact]
    public void VuotCaHaiTran_LayMucVuotLonHon()
        => Assert.Equal((DemandMatchKind.NearPrice, (int?)8),
            MatchmakingService.ClassifyByPrice(
                Base with { PriceMax = 5_000_000, TotalCostMax = 5_000_000 }, 5_100_000, 5_400_000));

    // ---------- Chọn nhu cầu đem đối chiếu: lọc sơ TRƯỚC, cắt trần SAU ----------

    private static SavedSearch Demand(string city, int minutesAgo) => new()
    {
        Id = Guid.NewGuid(),
        CriteriaJson = JsonSerializer.Serialize(Base with { City = city, Type = ListingType.Rent }),
        DiscoverableSince = DateTime.UtcNow.AddMinutes(-minutesAgo),
    };

    [Fact]
    public void NhieuNhuCauTinhKhac_KhongDayMatNhuCauCuCungTinh()
    {
        // 300 nhu cầu mới ở TP.HCM, rồi một nhu cầu cũ hơn ở Hà Nội. Cắt 300 trước khi lọc sơ thì
        // chủ tin ở Hà Nội không bao giờ thấy nhu cầu đó.
        var newestFirst = Enumerable.Range(0, 300).Select(i => Demand(Hcm, i))
            .Append(Demand(HaNoi, 10_000)).ToList();

        var picked = MatchmakingService.SelectCandidates(
            newestFirst, c => MatchmakingService.PassesPrefilter(c, ListingType.Rent, HaNoi), max: 300);

        Assert.Single(picked);
        Assert.Equal(newestFirst[^1].Id, picked[0].Demand.Id);
    }

    [Fact]
    public void TranApDungSauLocSo_GiuNhuCauMoiNhat()
    {
        var newestFirst = Enumerable.Range(0, 5).Select(i => Demand(Hcm, i)).ToList();

        var picked = MatchmakingService.SelectCandidates(newestFirst, _ => true, max: 3);

        Assert.Equal(newestFirst.Take(3).Select(d => d.Id), picked.Select(p => p.Demand.Id));
    }

    // ---------- Gom truy vấn: một câu SQL cho cả lô nhu cầu ----------

    [Fact]
    public void GomTruyVan_MotCauSqlChoCaLo()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=khong-ket-noi;Database=x", o => o.UseNetTopologySuite()).Options);
        var gf = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        var demands = new List<(Guid, PublicListingSearchQuery)>
        {
            (Guid.NewGuid(), Base with { City = Hcm, PriceMax = 5_000_000 }),
            (Guid.NewGuid(), Base with { Latitude = 10.77, Longitude = 106.70, RadiusMeters = 2000 }),
            (Guid.NewGuid(), Base with { Keyword = "ban công", TotalCostMax = 6_000_000 }),
        };

        // Dịch được sang SQL mà không cần CSDL; hỏng dịch thì ToQueryString ném lỗi.
        var sql = MatchmakingService.BuildDemandHitsQuery(db.Listings, demands, gf).ToQueryString();

        Assert.Equal(2, CountOf(sql, "UNION ALL"));
    }

    private static int CountOf(string s, string token)
        => (s.Length - s.Replace(token, "").Length) / token.Length;

    // ---------- Làm thô bán kính ----------

    [Theory]
    [InlineData(300, 1000)]
    [InlineData(1000, 1000)]
    [InlineData(1500, 2000)]
    [InlineData(4000, 5000)]
    [InlineData(8000, 10000)]
    [InlineData(12000, 15000)]
    public void BanKinh_LamTronLenTheoDai(double radius, double expected)
        => Assert.Equal(expected, MatchmakingService.AnonymizeCriteria(
            Base with { Latitude = 10.77, Longitude = 106.70, RadiusMeters = radius }).RadiusMeters);

    [Fact]
    public void AnDanh_BoToaDoVaVungDiToi()
    {
        var safe = MatchmakingService.AnonymizeCriteria(
            Base with { Latitude = 10.77, Longitude = 106.70, RadiusMeters = 300, Within = "1,2;3,4" });

        Assert.Null(safe.Latitude);
        Assert.Null(safe.Longitude);
        Assert.Null(safe.Within);
    }

    [Fact]
    public void KhongCoBanKinh_GiuNguyenRong()
        => Assert.Null(MatchmakingService.AnonymizeCriteria(Base with { City = Hcm }).RadiusMeters);
}
