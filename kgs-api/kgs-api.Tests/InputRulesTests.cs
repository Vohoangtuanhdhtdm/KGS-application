using kgs_api.Domain.Rules;
using kgs_api.Dtos;
using kgs_api.Services;
using Xunit;
using static kgs_api.Common.Common;
using static kgs_api.Domain.Enums;

namespace kgs_api.Tests
{
    /// <summary>Kiểm tra dữ liệu người dùng gửi lên: mỗi ca là một giá trị sai mà API từng nhận,
    /// kèm ca hợp lệ sát ranh giới để quy tắc không chặn nhầm.</summary>
    public class InputRulesTests
    {
        private static readonly DateTime Now = new(2026, 12, 22, 3, 0, 0, DateTimeKind.Utc);

        private static readonly ListingTermsDto NoTerms =
            new(null, null, null, null, null, null, null, null, null, null, null, null, null, null);

        private static readonly PublicListingSearchQuery Query =
            new(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);

        private static void Rejects(Action act, string expectedPart)
            => Assert.Contains(expectedPart, Assert.Throws<ValidationFailedException>(act).Message);

        [Fact]
        public void Ma_khong_ton_tai_bi_tu_choi()
        {
            Rejects(() => InputRules.Defined((ListingType)99, "Loại tin"), "Loại tin");
            Rejects(() => InputRules.Defined((PaymentCycle?)(PaymentCycle)99, "Chu kỳ"), "Chu kỳ");
            InputRules.Defined(ListingType.Rent, "Loại tin");
            InputRules.Defined((PaymentCycle?)null, "Chu kỳ");
            InputRules.Defined(AssetDomainType.Other, "Loại bất động sản");   // 99 là "Khác", hợp lệ
        }

        [Fact]
        public void Gia_tin_phai_duong_va_khong_qua_lon()
        {
            Rejects(() => InputRules.Price(0), "Giá");
            Rejects(() => InputRules.Price(InputRules.MaxPrice + 1), "Giá");
            InputRules.Price(1);
            InputRules.Price(InputRules.MaxPrice);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(1_000_001)]
        [InlineData(1e300)]
        [InlineData(double.NaN)]
        public void Dien_tich_vo_ly_bi_tu_choi(double area)
            => Rejects(() => InputRules.Area(area), "Diện tích");

        [Fact]
        public void Dien_tich_hop_le_hoac_de_trong()
        {
            InputRules.Area(null);
            InputRules.Area(8.5);
            InputRules.Area(1_000_000);
        }

        [Fact]
        public void Phi_am_bi_tu_choi()
        {
            Rejects(() => InputRules.Terms(NoTerms with { ServiceFee = -1 }, Now), "Phí dịch vụ");
            Rejects(() => InputRules.Terms(NoTerms with { ParkingFee = -1 }, Now), "Phí gửi xe");
            Rejects(() => InputRules.Terms(NoTerms with { InternetFee = -1 }, Now), "Phí internet");
            Rejects(() => InputRules.Terms(NoTerms with { ElectricityPrice = -1 }, Now), "Giá điện");
            Rejects(() => InputRules.Terms(NoTerms with { WaterPrice = -1 }, Now), "Giá nước");
            Rejects(() => InputRules.Terms(NoTerms with { ServiceFee = 2_000_000_000 }, Now), "Phí dịch vụ");
        }

        [Fact]
        public void Dieu_kien_thue_hop_le_duoc_nhan()
        {
            InputRules.Terms(null, Now);
            InputRules.Terms(NoTerms, Now);
            InputRules.Terms(NoTerms with { ServiceFee = 0, ElectricityPrice = 3500, WaterPricing = WaterPricingMode.PerPerson }, Now);
            // Ngày trống đã qua nghĩa là đang trống sẵn: sửa một tin cũ không được báo lỗi.
            InputRules.Terms(NoTerms with { AvailableFrom = Now.AddMonths(-8) }, Now);
        }

        [Fact]
        public void Kieu_tinh_nuoc_va_ngay_trong_vo_ly_bi_tu_choi()
        {
            Rejects(() => InputRules.Terms(NoTerms with { WaterPricing = (WaterPricingMode)99 }, Now), "Cách tính tiền nước");
            Rejects(() => InputRules.Terms(NoTerms with { AvailableFrom = new DateTime(1900, 1, 1) }, Now), "Ngày trống");
            Rejects(() => InputRules.Terms(NoTerms with { AvailableFrom = Now.AddYears(6) }, Now), "Ngày trống");
        }

        [Fact]
        public void Vi_tri_phai_du_cap_va_nam_trong_Viet_Nam()
        {
            Rejects(() => InputRules.Location(10.7, null), "đủ cả vĩ độ và kinh độ");
            Rejects(() => InputRules.Location(null, 106.7), "đủ cả vĩ độ và kinh độ");
            Rejects(() => InputRules.Location(48.8, 2.3), "Việt Nam");
            Rejects(() => InputRules.Location(0, 0), "Việt Nam");
            Rejects(() => InputRules.Location(double.NaN, 106), "Việt Nam");
            InputRules.Location(null, null);
            InputRules.Location(10.77, 106.7);
            InputRules.Location(23.36, 105.32);   // Lũng Cú
            InputRules.Location(8.64, 111.92);    // Trường Sa
            InputRules.Location(16.54, 111.6);    // Hoàng Sa
        }

        [Fact]
        public void Noi_dung_tin_bi_gioi_han_do_dai_mo_ta()
        {
            Rejects(() => InputRules.Description(new string('a', InputRules.MaxDescriptionLength + 1)), "Mô tả");
            InputRules.Description(new string('a', InputRules.MaxDescriptionLength));
        }

        [Fact]
        public void Lich_xem_nha_khong_o_qua_khu_va_khong_qua_xa()
        {
            Rejects(() => InputRules.ViewingTime(Now.AddHours(-1), Now), "đã qua");
            Rejects(() => InputRules.ViewingTime(new DateTime(9999, 1, 1), Now), "một năm");
            Assert.Null(InputRules.ViewingTime(null, Now));
            // Giao diện chọn theo phút: giờ vừa trôi qua vài phút trong lúc bấm gửi vẫn nhận.
            InputRules.ViewingTime(Now.AddMinutes(-3), Now);
        }

        [Fact]
        public void Lich_xem_nha_co_mui_gio_duoc_doi_dung_sang_UTC()
        {
            var local = DateTimeOffset.Parse("2026-12-28T10:00:00+07:00").LocalDateTime;
            var utc = InputRules.ViewingTime(local, Now);
            Assert.Equal(new DateTime(2026, 12, 28, 3, 0, 0), utc);
            Assert.Equal(DateTimeKind.Utc, utc!.Value.Kind);
        }

        [Fact]
        public void Bo_loc_co_khoang_nguoc_hoac_so_am_bi_tu_choi()
        {
            Rejects(() => InputRules.Search(Query with { PriceMin = 9, PriceMax = 1 }), "Giá thấp nhất");
            Rejects(() => InputRules.Search(Query with { AreaMin = 100, AreaMax = 10 }), "Diện tích nhỏ nhất");
            Rejects(() => InputRules.Search(Query with { PriceMin = -1 }), "không được âm");
            Rejects(() => InputRules.Search(Query with { PriceMax = -1 }), "không được âm");
            Rejects(() => InputRules.Search(Query with { TotalCostMax = -1 }), "không được âm");
            Rejects(() => InputRules.Search(Query with { AreaMax = double.NaN }), "không được âm");
            Rejects(() => InputRules.Search(Query with { BedroomsMin = -1 }), "không được âm");
        }

        [Theory]
        [InlineData(999, 106, 1000)]
        [InlineData(double.NaN, 106, 1000)]
        [InlineData(10.7, 106.7, -5)]
        [InlineData(10.7, 106.7, 0)]
        [InlineData(10.7, 106.7, double.NaN)]
        [InlineData(10.7, 106.7, double.PositiveInfinity)]
        public void Bo_loc_co_vi_tri_hoac_ban_kinh_sai_bi_tu_choi(double lat, double lng, double radius)
            => Assert.Throws<ValidationFailedException>(() =>
                InputRules.Search(Query with { Latitude = lat, Longitude = lng, RadiusMeters = radius }));

        [Fact]
        public void Bo_loc_hop_le_duoc_nhan()
        {
            InputRules.Search(Query);
            InputRules.Search(Query with { PriceMin = 5, PriceMax = 5, AreaMin = 20, AreaMax = 20 });
            InputRules.Search(Query with { Latitude = 10.7, Longitude = 106.7, RadiusMeters = 3387 });
            InputRules.Search(Query with { PropertyTypes = new() { AssetDomainType.Room } });
        }

        [Fact]
        public void Bo_loc_co_ma_la_hoac_tu_khoa_qua_dai_bi_tu_choi()
        {
            Rejects(() => InputRules.Search(Query with { Type = (ListingType)99 }), "Loại tin");
            Rejects(() => InputRules.Search(Query with { PropertyTypes = new() { (AssetDomainType)55 } }), "Loại bất động sản");
            Rejects(() => InputRules.Search(Query with { Keyword = new string('a', 201) }), "Từ khóa");
        }

        [Fact]
        public void Nhu_cau_khong_nhan_ngay_don_vao_da_qua()
        {
            Rejects(() => InputRules.Demand(Query with { AvailableBy = new DateTime(2020, 1, 1) }, Now), "Ngày dọn vào");
            InputRules.Demand(Query with { AvailableBy = new DateTime(2026, 12, 22) }, Now);
            InputRules.Demand(Query, Now);
        }

        [Fact]
        public void So_trang_cuc_lon_khong_lam_tran_so()
        {
            var page = InputRules.Page(int.MaxValue, 50);
            Assert.True((page - 1) * 50 >= 0);
            Assert.Equal(1, InputRules.Page(-5, 20));
            Assert.Equal(7, InputRules.Page(7, 20));
        }

        [Fact]
        public void Khung_toa_nha_co_diem_rong_bi_tu_choi()
            => Assert.Throws<ValidationFailedException>(() => BuildingModelService.ValidateFootprint(
                new List<double[]> { null!, new[] { 106.68, 10.78 }, new[] { 106.681, 10.78 } }));

        [Fact]
        public void Khung_toa_nha_phai_o_gan_vi_tri_toa_nha()
        {
            var ring = new List<double[]> { new[] { 106.68, 10.78 }, new[] { 106.6802, 10.78 }, new[] { 106.6802, 10.7802 } };
            InputRules.FootprintNear(ring, 10.7805, 106.6805);
            InputRules.FootprintNear(ring, null, null);
            Rejects(() => InputRules.FootprintNear(ring, 10.78, 107.18), "xa vị trí");
        }
    }
}
