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
        // Tạo dữ liệu 26/12 thì hạn ≥ 5 ngày còn mở qua 30/12; nhu cầu đầu tiên (khoa — kịch bản
        // ghép đôi chính) không được là nhu cầu hạn ngắn nhất.
        var d = Enumerable.Range(0, ShowcaseCatalog.Demands.Length).Select(ShowcaseCatalog.DemandOpenDays).ToList();
        Assert.All(d, x => Assert.InRange(x, 5, 30));
        Assert.True(d[0] >= 14);
        Assert.Contains(d, x => x <= 7);   // còn ca "sắp hết hạn" để trình diễn Gia hạn
    }

    private static List<(ShowcaseCatalog.Spec Spec, ShowcaseCatalog.Place Place, int I, int Idx)> Public()
        => ShowcaseCatalog.Layout().Where(x => ShowcaseCatalog.StatusFor(x.Idx) == ListingStatus.Approved).ToList();

    /// <summary>Ngưỡng tính trên tin nguyên căn. Căn trong toà nhà 3D (~34 tin công khai, gần như
    /// toàn tin thuê) cộng thêm sẽ đưa cả trang về ~45% tin bán.</summary>
    [Fact]
    public void PhanBo_SoLuongVaBanThue()
    {
        Assert.InRange(ShowcaseCatalog.Layout().Count(), 140, 160);
        var pub = Public();
        var sale = pub.Count(x => x.Spec.Mode == ListingType.Sale) / (double)pub.Count;
        Assert.InRange(sale, 0.52, 0.65);
    }

    [Fact]
    public void PhanBo_TheoTinhThanh()
    {
        var pub = Public();
        double Share(string city) => pub.Count(x => x.Place.City == city) / (double)pub.Count;
        // Căn toà nhà cộng thêm tin ở cả bốn tỉnh/thành cũ (Đà Nẵng, Bình Dương nhiều nhất), nên tin
        // nguyên căn nghiêng về TP.HCM và các tỉnh mới để toàn trang đạt HCM ~45%, HN ~17%,
        // ĐN ~11%, BD ~9%, bốn tỉnh mới ~18%.
        Assert.InRange(Share("Thành phố Hồ Chí Minh"), 0.44, 0.56);
        Assert.InRange(Share("Thành phố Hà Nội"), 0.13, 0.20);
        Assert.InRange(Share("Tỉnh Bình Dương"), 0.04, 0.09);
        Assert.InRange(Share("Thành phố Đà Nẵng"), 0.04, 0.09);
        foreach (var moi in new[] { "Thành phố Hải Phòng", "Thành phố Cần Thơ", "Tỉnh Khánh Hòa", "Tỉnh Đồng Nai" })
            Assert.InRange(Share(moi), 0.04, 0.09);
    }

    /// <summary>Hội đồng bấm thử quận nào trong danh mục cũng phải ra kết quả.</summary>
    [Fact]
    public void PhanBo_MoiQuanItNhatHaiTinCongKhai()
    {
        var pub = Public();
        var thieu = ShowcaseCatalog.Places.Select(p => (p.City, p.District)).Distinct()
            .Where(d => pub.Count(x => x.Place.City == d.City && x.Place.District == d.District) < 2)
            .Select(d => $"{d.District} ({d.City})").ToList();
        Assert.True(thieu.Count == 0, "Thiếu tin công khai: " + string.Join("; ", thieu));
    }

    [Fact]
    public void TinDong_DongSauKhiDang()
        => Assert.All(Enumerable.Range(0, 400).Where(i => ShowcaseCatalog.StatusFor(i) == ListingStatus.Closed),
            i => Assert.InRange(ShowcaseCatalog.ClosedDaysAgo(i), 0, ShowcaseCatalog.PublishedDaysAgo(i) - 1));

    /// <summary>Mọi nhu cầu mở cho chủ nhà phải có tin công khai cùng khu vực, cùng hình thức và
    /// loại hình — nếu không, lời mời trong kịch bản ghép đôi lặng lẽ biến mất và Nhịp cầu chỉ
    /// toàn nhu cầu không có nguồn cung.</summary>
    [Fact]
    public void NhuCau_DeuCoTinCongKhaiPhuHop()
    {
        var pub = Public();
        var thieu = OpenDemands
            .Where(d => !pub.Any(x => x.Place.City == d.City && (d.District == null || x.Place.District == d.District)
                    && x.Spec.Mode == d.Type && (d.Types == null || d.Types.Contains(x.Spec.Type))))
            .Select(d => $"{d.Person}: {d.Name}").ToList();
        Assert.True(thieu.Count == 0, "Nhu cầu không có tin công khai phù hợp: " + string.Join("; ", thieu));
    }
}
