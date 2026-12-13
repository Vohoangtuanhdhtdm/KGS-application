using kgs_api.Domain.Rules;
using kgs_api.Services.Seeding;
using static kgs_api.Domain.Enums;

namespace kgs_api.Tests;

/// <summary>Bộ dữ liệu trình diễn phải "sạch" theo đúng chuẩn của hệ thống — nếu không, demo
/// sẽ vấp chính những lỗi mà các bước chuẩn hoá đã sửa (lọc khu vực hụt tin, từ vựng lệch).</summary>
public class ShowcaseCatalogTests
{
    [Fact]
    public void DiaDiem_DungTenHanhChinhChinhThuc()
    {
        foreach (var p in ShowcaseCatalog.Places)
        {
            Assert.Equal(p.City, AdministrativeNames.CanonicalCity(p.City));
            Assert.Equal(p.District, AdministrativeNames.CanonicalDistrict(p.City, p.District));
        }
    }

    [Fact]
    public void MoiLoaiHinh_DeuCoTin()
    {
        var types = ShowcaseCatalog.Specs.Select(s => s.Type)
            .Concat(ShowcaseCatalog.Buildings.Select(b => b.Type)).ToHashSet();
        foreach (var t in Enum.GetValues<AssetDomainType>().Where(t => (int)t is >= 1 and <= 9))
            Assert.Contains(t, types);
        Assert.Contains(ShowcaseCatalog.Specs, s => s.Mode == ListingType.Sale);
        Assert.Contains(ShowcaseCatalog.Specs, s => s.Mode == ListingType.Rent);
    }

    [Fact]
    public void ThamChieu_DeuTonTai()
    {
        var places = ShowcaseCatalog.Places.Select(p => p.Key).ToHashSet();
        Assert.Equal(ShowcaseCatalog.Places.Length, places.Count); // khoá không trùng
        foreach (var s in ShowcaseCatalog.Specs)
        {
            Assert.All(s.Places, k => Assert.Contains(k, places));
            Assert.True(ShowcaseCatalog.ImagePools.ContainsKey(s.Images));
        }
        foreach (var b in ShowcaseCatalog.Buildings)
        {
            Assert.Contains(b.Place, places);
            Assert.True(ShowcaseCatalog.ImagePools.ContainsKey(b.Images));
        }
        var people = ShowcaseCatalog.People.Select(p => p.Key).ToHashSet();
        Assert.All(ShowcaseCatalog.Demands, d => Assert.Contains(d.Person, people));
    }

    [Fact]
    public void NhuCau_DungTuVungChuan()
    {
        foreach (var d in ShowcaseCatalog.Demands)
        {
            Assert.Equal(d.City, AdministrativeNames.CanonicalCity(d.City));
            if (d.District is not null)
                Assert.Equal(d.District, AdministrativeNames.CanonicalDistrict(d.City, d.District));
            Assert.All(d.Legal ?? Array.Empty<string>(), l => Assert.Contains(l, PropertyVocabulary.LegalStatuses));
        }
    }

    private static IEnumerable<ShowcaseCatalog.Demand> OpenDemands
        => ShowcaseCatalog.Demands.Where(d => d.Discoverable);

    /// <summary>Nhịp cầu phải hiện được ở nhiều khu ngay trên dữ liệu trình diễn — nếu không,
    /// trang chủ trống trơn và chức năng lại vô hình như trước.</summary>
    [Fact]
    public void NhuCau_NhipCauDatNguongItNhatBaQuan()
    {
        var groups = DemandPulse.Compute(OpenDemands.Select(d =>
            new PulseInput(d.Person, d.Type, d.City, d.District, d.PriceMax)));
        Assert.True(groups.Count(g => g.District != null && g.Type != null) >= 3);
        Assert.Contains(groups, g => g.Type != null && g.Bands.Count > 0);
    }

    [Fact]
    public void NhuCau_DuSoLuong()
    {
        Assert.InRange(OpenDemands.Count(), 35, 40);
        Assert.True(OpenDemands.Select(d => d.Person).Distinct().Count() >= 12);
        Assert.True(OpenDemands.Count(d => d.Occupants is not null) >= 10);
    }

    [Fact]
    public void NearPriceBudget_VuotKhongQua10PhanTram()
    {
        Assert.Equal(5_200_000m, ShowcaseCatalog.NearPriceBudget(5_500_000m));
        Assert.Equal(3_000_000m, ShowcaseCatalog.NearPriceBudget(3_200_000m));
    }

    [Fact]
    public void TrangThai_MoiBonMuoiTin()
    {
        var s = Enumerable.Range(0, 40).Select(ShowcaseCatalog.StatusFor).ToList();
        Assert.Equal(2, s.Count(x => x == ListingStatus.Pending));
        Assert.Equal(1, s.Count(x => x == ListingStatus.Draft));
        Assert.Equal(1, s.Count(x => x == ListingStatus.ChangesRequested));
        Assert.Equal(1, s.Count(x => x == ListingStatus.Rejected));
        Assert.Equal(2, s.Count(x => x == ListingStatus.Closed));
        Assert.Equal(33, s.Count(x => x == ListingStatus.Approved));
    }

    [Fact]
    public void TinDong_DuCacLyDo()
    {
        var reasons = Enumerable.Range(0, 200).Where(i => ShowcaseCatalog.StatusFor(i) == ListingStatus.Closed)
            .Select(ShowcaseCatalog.CloseReasonFor).ToHashSet();
        Assert.Superset(new HashSet<ListingCloseReason> { ListingCloseReason.TakenViaKgs, ListingCloseReason.TakenElsewhere,
            ListingCloseReason.Withdrawn, ListingCloseReason.Expired }, reasons);
    }

    /// <summary>Tin tự đóng sau 60 ngày hiển thị (ListingExpiryJob): đăng tối đa 35 ngày trước lúc
    /// tạo thì tạo dữ liệu bất kỳ ngày nào trong 25 ngày trước buổi bảo vệ cũng không mất tin.</summary>
    [Fact]
    public void NgayDang_KhongHetHanTruocBuoiBaoVe()
        => Assert.All(Enumerable.Range(0, 300), i => Assert.InRange(ShowcaseCatalog.PublishedDaysAgo(i), 1, 35));

    [Fact]
    public void HanNhuCau_TrongMotThang()
    {
        var d = Enumerable.Range(0, 60).Select(ShowcaseCatalog.DemandOpenDays).ToList();
        Assert.All(d, x => Assert.InRange(x, 4, 30));
        Assert.Contains(d, x => x <= 7);   // còn ca "sắp hết hạn" để trình diễn Gia hạn
    }
}
