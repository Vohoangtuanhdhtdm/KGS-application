using kgs_api.Dtos;
using static kgs_api.Common.Common;
using static kgs_api.Domain.Enums;

namespace kgs_api.Domain.Rules
{
    /// <summary>Kiểm tra dữ liệu người dùng gửi lên trước khi ghi hoặc truy vấn.
    ///
    /// Đặt ở đây thay vì chỉ dùng thuộc tính [Range] trên DTO vì hai lẽ: câu báo lỗi phải là
    /// tiếng Việt và hiện được cho người dùng (giao diện chỉ hiển thị `detail` của lỗi nghiệp vụ),
    /// và nhiều quy tắc so hai trường với nhau (khoảng giá, cặp toạ độ) mà [Range] không diễn đạt
    /// được. Mọi hàm ném ValidationFailedException → 400.</summary>
    public static class InputRules
    {
        public const decimal MaxPrice = 10_000_000_000_000;   // 10.000 tỷ
        public const double MaxArea = 1_000_000;              // 100 ha
        public const decimal MaxFee = 1_000_000_000;
        public const int MaxDescriptionLength = 10_000;
        public const int MaxKeywordLength = 200;
        private const double MaxRadiusMeters = 500_000;
        private const double MaxFootprintDistanceMeters = 2_000;

        // Khung bao gồm đất liền, Hoàng Sa và Trường Sa.
        private const double South = 6, North = 24, West = 101, East = 118;

        private static ValidationFailedException Fail(string message) => new(message);

        /// <summary>JSON nhận mọi số nguyên cho kiểu enum, kể cả số không ứng với giá trị nào.</summary>
        public static void Defined<T>(T value, string label) where T : struct, Enum
        {
            if (!Enum.IsDefined(value)) throw Fail($"{label} không hợp lệ.");
        }

        public static void Defined<T>(T? value, string label) where T : struct, Enum
        {
            if (value is { } v) Defined(v, label);
        }

        public static void Price(decimal price)
        {
            if (price <= 0) throw Fail("Giá phải lớn hơn 0.");
            if (price > MaxPrice) throw Fail("Giá quá lớn — tối đa 10.000 tỷ đồng. Kiểm tra lại số chữ số 0.");
        }

        public static void Area(double? area)
        {
            if (area is { } a && !(a > 0 && a <= MaxArea))
                throw Fail("Diện tích phải lớn hơn 0 và không quá 1.000.000 m².");
        }

        public static void Description(string description)
        {
            if (description.Length > MaxDescriptionLength) throw Fail("Mô tả tối đa 10.000 ký tự.");
        }

        public static void Location(double? latitude, double? longitude)
        {
            if (latitude is null && longitude is null) return;
            if (latitude is not { } lat || longitude is not { } lng)
                throw Fail("Vị trí phải có đủ cả vĩ độ và kinh độ.");
            if (!(lat >= South && lat <= North && lng >= West && lng <= East))
                throw Fail("Vị trí phải nằm trong lãnh thổ Việt Nam.");
        }

        public static void Terms(ListingTermsDto? t, DateTime now)
        {
            if (t is null) return;
            Fee(t.ElectricityPrice, "Giá điện");
            Fee(t.WaterPrice, "Giá nước");
            Fee(t.ServiceFee, "Phí dịch vụ");
            Fee(t.ParkingFee, "Phí gửi xe");
            Fee(t.InternetFee, "Phí internet");
            Defined(t.WaterPricing, "Cách tính tiền nước");
            // Ngày đã qua là hợp lệ (đang trống sẵn); chỉ chặn năm gõ nhầm.
            if (t.AvailableFrom is { } from && (from.Year < 2000 || from > now.AddYears(5)))
                throw Fail("Ngày trống không hợp lệ — kiểm tra lại năm.");
        }

        private static void Fee(decimal? value, string label)
        {
            if (value is < 0 or > MaxFee) throw Fail($"{label} phải từ 0 đến 1 tỷ đồng.");
        }

        /// <summary>Giờ hẹn xem nhà, trả về theo UTC. Cho trễ 5 phút vì người dùng chọn giờ rồi
        /// mới viết lời nhắn và bấm gửi.</summary>
        public static DateTime? ViewingTime(DateTime? value, DateTime now)
        {
            if (value is not { } v) return null;
            var utc = v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc);
            if (utc < now.AddMinutes(-5)) throw Fail("Thời gian xem nhà đã qua — hãy chọn thời gian khác.");
            if (utc > now.AddYears(1)) throw Fail("Thời gian xem nhà phải trong vòng một năm tới.");
            return utc;
        }

        /// <summary>Điều kiện tìm kiếm, dùng chung cho ô tìm nhà và nhu cầu được lưu.</summary>
        public static void Search(PublicListingSearchQuery q)
        {
            Defined(q.Type, "Loại tin");
            foreach (var t in q.PropertyTypes ?? new()) Defined(t, "Loại bất động sản");

            if (q.PriceMin < 0 || q.PriceMax < 0 || q.TotalCostMax < 0 || q.BedroomsMin < 0
                || Bad(q.AreaMin) || Bad(q.AreaMax) || Bad(q.FrontageMin))
                throw Fail("Giá, diện tích và số phòng trong bộ lọc không được âm.");
            if (q.PriceMin > q.PriceMax) throw Fail("Giá thấp nhất đang lớn hơn giá cao nhất.");
            if (q.AreaMin > q.AreaMax) throw Fail("Diện tích nhỏ nhất đang lớn hơn diện tích lớn nhất.");
            if (q.Keyword?.Length > MaxKeywordLength) throw Fail("Từ khóa tối đa 200 ký tự.");

            if (q.Latitude is { } lat && !(Math.Abs(lat) <= 90) || q.Longitude is { } lng && !(Math.Abs(lng) <= 180))
                throw Fail("Vị trí tìm kiếm không hợp lệ.");
            if (q.RadiusMeters is { } r && !(r > 0 && r <= MaxRadiusMeters))
                throw Fail("Bán kính tìm kiếm phải lớn hơn 0 và không quá 500 km.");
        }

        private static bool Bad(double? v) => v is { } x && !(x >= 0 && double.IsFinite(x));

        /// <summary>Nhu cầu mới đăng: thêm điều kiện ngày dọn vào chưa qua (tính theo giờ Việt Nam).</summary>
        public static void Demand(PublicListingSearchQuery q, DateTime now)
        {
            Search(q);
            if (q.AvailableBy is { } by && by.Date < now.AddHours(7).Date)
                throw Fail("Ngày dọn vào đã qua — hãy chọn ngày khác.");
        }

        /// <summary>Số trang từ 1, chặn trên để phép nhân ra OFFSET không tràn thành số âm.</summary>
        public static int Page(int page, int pageSize) => Math.Clamp(page, 1, int.MaxValue / Math.Max(pageSize, 1));

        /// <summary>Khung toà nhà phải nằm quanh vị trí đã ghim, tránh vẽ nhầm sang toà nhà nơi khác.</summary>
        public static void FootprintNear(List<double[]> ring, double? latitude, double? longitude)
        {
            if (latitude is not { } lat || longitude is not { } lng) return;
            const double mPerDeg = 111_320;
            var dy = (ring.Average(p => p[1]) - lat) * mPerDeg;
            var dx = (ring.Average(p => p[0]) - lng) * mPerDeg * Math.Cos(lat * Math.PI / 180);
            if (Math.Sqrt(dx * dx + dy * dy) > MaxFootprintDistanceMeters)
                throw Fail("Khung toà nhà nằm quá xa vị trí toà nhà — hãy vẽ lại quanh ghim trên bản đồ.");
        }
    }
}
