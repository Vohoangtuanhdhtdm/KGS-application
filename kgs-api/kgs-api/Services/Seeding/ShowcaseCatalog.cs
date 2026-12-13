using kgs_api.Domain.ValueObjects;
using static kgs_api.Domain.Enums;

namespace kgs_api.Services.Seeding
{
    /// <summary>Danh mục cố định của bộ dữ liệu trình diễn — địa điểm, người dùng, loại hình,
    /// toà nhà 3D, ảnh. Tách khỏi phần sinh dữ liệu để đọc và sửa nội dung mà không phải đụng
    /// tới logic (xem ShowcaseSeeder).
    ///
    /// Nguyên tắc chọn dữ liệu:
    ///   • Địa điểm là những tuyến phố CÓ THẬT, toạ độ đặt trên phố đó (lệch tối đa ~150 m), nên
    ///     ghim không rơi xuống sông và khối nhà 3D nằm giữa khu dân cư thật.
    ///   • Tên tỉnh/quận viết đúng tên hành chính chính thức (AdministrativeNames) — có test giữ.
    ///   • Hướng, pháp lý, nội thất dùng đúng từ vựng chuẩn (PropertyVocabulary).
    ///   • Đủ chín loại hình, cả bán lẫn thuê, ở tám tỉnh/thành — đề tài không chỉ là phòng trọ.</summary>
    public static class ShowcaseCatalog
    {
        /// <summary>Nhãn trên Asset.Notes — xoá bộ dữ liệu chỉ đụng đúng những gì có nhãn này.</summary>
        public const string Tag = "[showcase]";
        public const string DemoPassword = "Demo@12345";

        // ==================== Người dùng ====================

        public sealed record Person(string Key, string Email, string Name, string Phone, int JoinedMonthsAgo);

        /// <summary>Ba tài khoản đầu trùng với bộ demo cũ (SeedDemoController) — người đã quen
        /// đăng nhập bằng chúng vẫn dùng được.</summary>
        public static readonly Person[] People =
        {
            new("ngoc", "chuthue.demo@kgs.test", "Trần Thị Bích Ngọc", "0903112233", 26),   // chủ nhà trọ TP.HCM
            new("hung", "moigioi.demo@kgs.test", "Nguyễn Văn Hùng", "0912445566", 31),      // môi giới nhà đất
            new("khoa", "nguoithue.demo@kgs.test", "Lê Minh Khoa", "0987778899", 8),        // người đi thuê
            new("bao", "chunha.hanoi@kgs.test", "Phạm Quốc Bảo", "0934556677", 19),         // chủ nhà Hà Nội
            new("ha", "chunha.mientrung@kgs.test", "Đặng Thu Hà", "0905667788", 14),        // chủ nhà Đà Nẵng, Bình Dương
            new("kho", "kinhdoanh.demo@kgs.test", "Công ty TNHH Kho vận Sài Gòn", "0283822468", 40), // văn phòng, kho, mặt bằng
            new("mai", "timnha.giadinh@kgs.test", "Võ Thị Mai", "0978123456", 3),           // gia đình đi mua nhà
            new("huy", "timnha.sinhvien@kgs.test", "Huỳnh Gia Huy", "0966234567", 2),       // sinh viên ĐH Thủ Dầu Một
            // Người đang tìm nhà — đủ đông để Nhịp cầu vượt ngưỡng 3 người ở nhiều khu vực.
            new("lan", "lan.timnha@kgs.test", "Nguyễn Thị Lan", "0971203344", 2),          // nhân viên văn phòng
            new("tuan", "tuan.timnha@kgs.test", "Trần Anh Tuấn", "0962314455", 1),         // kỹ sư mới ra trường
            new("nhi", "nhi.timnha@kgs.test", "Phạm Yến Nhi", "0933425566", 3),            // sinh viên
            new("phong", "phong.timnha@kgs.test", "Lý Thanh Phong", "0944536677", 4),      // cặp vợ chồng trẻ
            new("vy", "vy.timnha@kgs.test", "Đỗ Tường Vy", "0355647788", 1),               // sinh viên Hà Nội
            new("dat", "dat.timnha@kgs.test", "Bùi Tiến Đạt", "0366758899", 2),            // nhân viên công nghệ
            new("trang", "trang.timnha@kgs.test", "Hoàng Thu Trang", "0377869900", 5),     // giáo viên
            new("quan", "quan.timnha@kgs.test", "Ngô Minh Quân", "0388970011", 2),         // nhân viên bán hàng
            new("thao", "thao.timnha@kgs.test", "Vũ Phương Thảo", "0399081122", 6),        // gia đình mua nhà
            new("long", "long.timnha@kgs.test", "Đinh Hoàng Long", "0868192233", 1),       // công nhân KCN
            new("my", "my.timnha@kgs.test", "Trịnh Diễm My", "0879203344", 3),             // nhân viên ngân hàng
            new("son", "son.timnha@kgs.test", "Cao Văn Sơn", "0889314455", 2),             // kỹ thuật viên
            // Tài khoản đăng tin lừa đảo đã bị quản trị khoá — để khu quản trị có ca thật: báo vi
            // phạm đã xử lý, tin bị gỡ, tài khoản bị khoá kèm lý do.
            new("spam", "vipham.demo@kgs.test", "Trương Văn Tâm", "0901000999", 1),
        };

        // ==================== Địa điểm ====================

        /// <param name="Factor">Hệ số giá so với mặt bằng chung (1,0 ≈ quận ven trung tâm TP.HCM).</param>
        /// <param name="Near">Đặc điểm khu vực — đưa vào mô tả để tìm theo mong muốn mềm có cái mà khớp.</param>
        public sealed record Place(
            string Key, string City, string District, string Ward, string Street,
            double Lat, double Lng, double Factor, string Near);

        private const string Hcm = "Thành phố Hồ Chí Minh";
        private const string Hn = "Thành phố Hà Nội";
        private const string Dn = "Thành phố Đà Nẵng";
        private const string Bd = "Tỉnh Bình Dương";
        private const string Hp = "Thành phố Hải Phòng";
        private const string Ct = "Thành phố Cần Thơ";
        private const string Kh = "Tỉnh Khánh Hòa";
        private const string Dnai = "Tỉnh Đồng Nai";

        public static readonly Place[] Places =
        {
            new("q1-letthanhton", Hcm, "Quận 1", "Phường Bến Nghé", "Lê Thánh Tôn", 10.7769, 106.7030, 1.85, "đi bộ ra chợ Bến Thành, phố đi bộ Nguyễn Huệ"),
            new("q1-tandinh", Hcm, "Quận 1", "Phường Tân Định", "Trần Quang Khải", 10.7905, 106.6890, 1.6, "gần chợ Tân Định, nhiều quán ăn"),
            new("q3-nkkn", Hcm, "Quận 3", "Phường Võ Thị Sáu", "Nam Kỳ Khởi Nghĩa", 10.7840, 106.6905, 1.6, "gần Hồ Con Rùa, khu văn phòng sầm uất"),
            new("q3-kydong", Hcm, "Quận 3", "Phường 9", "Kỳ Đồng", 10.7838, 106.6800, 1.45, "yên tĩnh, gần nhà thờ Kỳ Đồng"),
            new("q4-hoangdieu", Hcm, "Quận 4", "Phường 13", "Hoàng Diệu", 10.7600, 106.7020, 1.2, "qua cầu là tới Quận 1, phố ẩm thực Vĩnh Khánh"),
            new("q5-thd", Hcm, "Quận 5", "Phường 11", "Trần Hưng Đạo", 10.7530, 106.6690, 1.25, "khu Chợ Lớn buôn bán sầm uất"),
            new("q7-pmh", Hcm, "Quận 7", "Phường Tân Phong", "Nguyễn Văn Linh", 10.7290, 106.7090, 1.45, "khu Phú Mỹ Hưng, trường quốc tế, công viên"),
            new("q7-nttthap", Hcm, "Quận 7", "Phường Tân Hưng", "Nguyễn Thị Thập", 10.7400, 106.7030, 1.25, "gần Lotte Mart, nhiều tiện ích"),
            new("q10-3thang2", Hcm, "Quận 10", "Phường 12", "Ba Tháng Hai", 10.7720, 106.6670, 1.3, "gần Đại học Bách Khoa, chợ Hòa Hưng"),
            new("bt-xvnt", Hcm, "Quận Bình Thạnh", "Phường 25", "Xô Viết Nghệ Tĩnh", 10.8040, 106.7111, 1.15, "gần chợ Bà Chiểu, đi Quận 1 khoảng 10 phút"),
            new("bt-dbp", Hcm, "Quận Bình Thạnh", "Phường 22", "Điện Biên Phủ", 10.7985, 106.7180, 1.2, "gần Landmark 81, công viên ven sông"),
            new("pn-pxl", Hcm, "Quận Phú Nhuận", "Phường 2", "Phan Xích Long", 10.7990, 106.6870, 1.25, "phố ẩm thực Phan Xích Long"),
            new("gv-quangtrung", Hcm, "Quận Gò Vấp", "Phường 10", "Quang Trung", 10.8370, 106.6650, 0.95, "gần chợ Hạnh Thông Tây, Đại học Công nghiệp"),
            new("tb-hvt", Hcm, "Quận Tân Bình", "Phường 2", "Hoàng Văn Thụ", 10.7990, 106.6650, 1.1, "gần sân bay Tân Sơn Nhất, công viên Hoàng Văn Thụ"),
            new("td-thaodien", Hcm, "Thành phố Thủ Đức", "Phường Thảo Điền", "Xuân Thủy", 10.8030, 106.7350, 1.65, "khu Thảo Điền yên tĩnh, nhiều cây xanh, trường quốc tế"),
            new("td-linhtrung", Hcm, "Thành phố Thủ Đức", "Phường Linh Trung", "Hoàng Diệu 2", 10.8620, 106.7700, 0.75, "gần Làng Đại học Thủ Đức, ga metro Suối Tiên"),
            new("td-anphu", Hcm, "Thành phố Thủ Đức", "Phường An Phú", "Song Hành", 10.8020, 106.7500, 1.4, "sát ga metro An Phú, vào Quận 1 nhanh"),
            new("btan-tenlua", Hcm, "Quận Bình Tân", "Phường Bình Trị Đông B", "Tên Lửa", 10.7530, 106.6130, 0.8, "gần Aeon Mall Bình Tân"),
            new("bchanh-tankien", Hcm, "Huyện Bình Chánh", "Xã Tân Kiên", "Quốc lộ 1A", 10.7110, 106.5880, 0.6, "sát Quốc lộ 1A, gần khu công nghiệp"),
            new("q12-tth", Hcm, "Quận 12", "Phường Tân Thới Hiệp", "Nguyễn Ảnh Thủ", 10.8620, 106.6450, 0.75, "khu dân cư mới, nhiều trường học"),

            new("hn-caugiay", Hn, "Quận Cầu Giấy", "Phường Dịch Vọng Hậu", "Trần Thái Tông", 21.0310, 105.7880, 1.3, "gần Đại học Quốc gia Hà Nội, công viên Cầu Giấy"),
            new("hn-dongda", Hn, "Quận Đống Đa", "Phường Láng Hạ", "Láng Hạ", 21.0150, 105.8140, 1.35, "khu văn phòng, gần hồ Thành Công"),
            new("hn-hoankiem", Hn, "Quận Hoàn Kiếm", "Phường Hàng Bạc", "Hàng Bạc", 21.0340, 105.8530, 2.0, "phố cổ, đi bộ ra hồ Hoàn Kiếm"),
            new("hn-mydinh", Hn, "Quận Nam Từ Liêm", "Phường Mỹ Đình 1", "Lê Đức Thọ", 21.0280, 105.7710, 1.15, "gần sân vận động Mỹ Đình, bến xe Mỹ Đình"),
            new("hn-bachkhoa", Hn, "Quận Hai Bà Trưng", "Phường Bách Khoa", "Tạ Quang Bửu", 21.0040, 105.8470, 1.2, "gần Đại học Bách Khoa Hà Nội"),

            new("dn-haichau", Dn, "Quận Hải Châu", "Phường Thạch Thang", "Bạch Đằng", 16.0740, 108.2240, 1.0, "ven sông Hàn, gần cầu Rồng"),
            new("dn-sontra", Dn, "Quận Sơn Trà", "Phường Phước Mỹ", "Hồ Nghinh", 16.0640, 108.2440, 1.05, "cách biển Mỹ Khê vài trăm mét"),
            new("dn-myan", Dn, "Quận Ngũ Hành Sơn", "Phường Mỹ An", "Châu Thị Vĩnh Tế", 16.0490, 108.2430, 0.95, "gần biển, khu phố du lịch An Thượng"),

            new("bd-phuhoa", Bd, "Thành phố Thủ Dầu Một", "Phường Phú Hòa", "Trần Văn Ơn", 10.9800, 106.6750, 0.7, "gần Đại học Thủ Dầu Một, chợ Phú Hòa"),
            new("bd-hiepthanh", Bd, "Thành phố Thủ Dầu Một", "Phường Hiệp Thành", "Lê Hồng Phong", 10.9930, 106.6560, 0.7, "trung tâm Thủ Dầu Một, gần Becamex Tower"),
            new("bd-dian", Bd, "Thành phố Dĩ An", "Phường Dĩ An", "Nguyễn An Ninh", 10.9060, 106.7690, 0.65, "gần khu công nghiệp Sóng Thần, ga Dĩ An"),
            new("bd-thuanan", Bd, "Thành phố Thuận An", "Phường Bình Hòa", "Đại lộ Bình Dương", 10.9200, 106.7150, 0.65, "mặt tiền Đại lộ Bình Dương, gần KCN Việt Hương"),

            new("hp-ngoquyen", Hp, "Quận Ngô Quyền", "Phường Lạch Tray", "Lạch Tray", 20.8500, 106.6920, 0.9, "gần sân vận động Lạch Tray, Đại học Hàng hải"),
            new("hp-lechan", Hp, "Quận Lê Chân", "Phường Vĩnh Niệm", "Nguyễn Văn Linh", 20.8370, 106.6800, 0.8, "gần AEON Mall Hải Phòng Lê Chân"),

            new("ct-ninhkieu", Ct, "Quận Ninh Kiều", "Phường Xuân Khánh", "30 Tháng 4", 10.0270, 105.7745, 0.75, "gần Đại học Cần Thơ, nhiều quán ăn sinh viên"),
            new("ct-cairang", Ct, "Quận Cái Răng", "Phường Hưng Thạnh", "Võ Nguyên Giáp", 10.0090, 105.7900, 0.65, "khu đô thị Nam Cần Thơ, gần chợ nổi Cái Răng"),

            new("nt-tranphu", Kh, "Thành phố Nha Trang", "Phường Lộc Thọ", "Trần Phú", 12.2385, 109.1960, 1.1, "đối diện biển Trần Phú, nhiều nhà hàng, khách sạn"),
            new("nt-vinhhai", Kh, "Thành phố Nha Trang", "Phường Vĩnh Hải", "Phạm Văn Đồng", 12.2800, 109.2010, 0.95, "ven biển phía bắc, yên tĩnh, gần Hòn Chồng"),

            new("bh-tanmai", Dnai, "Thành phố Biên Hòa", "Phường Tân Mai", "Phạm Văn Thuận", 10.9580, 106.8520, 0.7, "trung tâm Biên Hòa, gần Vincom Biên Hòa"),
            new("bh-longbinh", Dnai, "Thành phố Biên Hòa", "Phường Long Bình", "Bùi Văn Hòa", 10.9470, 106.8770, 0.6, "gần khu công nghiệp Amata, Long Bình"),
        };

        // ==================== Loại hình ====================

        public enum Owner { Ngoc, Hung, Bao, Ha, Kho }

        /// <param name="Places">Địa điểm hợp với loại hình này — lấy lần lượt, vòng lại khi hết.</param>
        /// <param name="Images">Khoá nhóm ảnh trong <see cref="ImagePools"/>.</param>
        public sealed record Spec(
            AssetDomainType Type, ListingType Mode, int Count, string[] Places, string Images,
            (int Min, int Max) Area, string[] Titles, string[] Descriptions);

        public static readonly Spec[] Specs =
        {
            new(AssetDomainType.Room, ListingType.Rent, 23,
                new[] { "gv-quangtrung", "tb-hvt", "btan-tenlua", "q12-tth", "q10-3thang2", "bt-xvnt", "bd-phuhoa", "bd-dian", "hn-caugiay", "hn-bachkhoa", "q5-thd", "hn-dongda", "pn-pxl", "bd-thuanan", "dn-haichau", "td-linhtrung", "hn-hoankiem", "bt-dbp", "hp-lechan", "ct-ninhkieu", "bh-longbinh", "nt-vinhhai", "hn-caugiay" },
                "room", (16, 35),
                new[] { "Phòng trọ {area}m² {hl}, {d}", "Cho thuê phòng {area}m² có gác lửng, {d}", "Phòng mới xây {area}m², {near0}", "Phòng trọ sạch đẹp {area}m², giờ giấc tự do, {d}" },
                new[]
                {
                    "Phòng {area}m² trong hẻm {street}, {d}. {hlSentence} Khu vực {near}. Phòng có cửa sổ thoáng, toilet riêng, chỗ để xe máy miễn phí.",
                    "Cho thuê phòng {area}m² mới sơn sửa, {hlSentence} Vị trí: đường {street}, {near}. Phù hợp sinh viên và người đi làm, chủ nhà dễ tính.",
                    "Phòng trọ {area}m² {hlSentence} Ra đầu hẻm là tiệm tạp hoá, quán cơm. {near}. Điện nước theo giá nhà nước, có camera an ninh.",
                }),
            new(AssetDomainType.Apartment, ListingType.Rent, 15,
                new[] { "q7-pmh", "hn-mydinh", "bt-dbp", "dn-haichau", "td-thaodien", "q4-hoangdieu", "dn-sontra", "q1-tandinh", "td-anphu", "hn-caugiay", "hn-bachkhoa", "q7-nttthap", "nt-tranphu", "ct-ninhkieu", "hp-ngoquyen" },
                "apartment", (45, 110),
                new[] { "Cho thuê căn hộ {bed}PN {area}m² {hl}, {d}", "Căn hộ {bed} phòng ngủ full nội thất, {d}", "Căn hộ {area}m² có ban công, view thoáng — {d}" },
                new[]
                {
                    "Căn hộ {area}m², {bed} phòng ngủ, {bath} WC tại {street}, {d}. {hlSentence} Toà nhà có hồ bơi, phòng gym, bảo vệ 24/7. Khu vực {near}.",
                    "Cho thuê căn hộ {bed}PN đã có nội thất, dọn vào ở ngay. {hlSentence} Gần {near}. Hợp đồng tối thiểu 6 tháng, cọc 2 tháng.",
                }),
            new(AssetDomainType.Apartment, ListingType.Sale, 21,
                new[] { "q7-pmh", "td-anphu", "q4-hoangdieu", "hn-mydinh", "hn-caugiay", "dn-sontra", "bt-dbp", "td-thaodien", "q7-nttthap", "q12-tth", "gv-quangtrung", "btan-tenlua", "bt-xvnt", "hn-dongda", "q10-3thang2", "q1-tandinh", "nt-tranphu", "hp-ngoquyen", "bh-tanmai", "hn-mydinh", "ct-ninhkieu" },
                "apartment", (50, 120),
                new[] { "Bán căn hộ {bed}PN {area}m², {legal}, {d}", "Căn hộ {area}m² tầng cao, view đẹp, {d}", "Bán gấp căn hộ {bed} phòng ngủ {street}, {d}" },
                new[]
                {
                    "Căn hộ {area}m², {bed} phòng ngủ, {bath} WC, pháp lý {legalLower}. {hlSentence} Dự án có hồ bơi, công viên nội khu. Vị trí {street}, {d}: {near}.",
                    "Chính chủ bán căn hộ {bed}PN, nội thất {furnLower}. {hlSentence} Gần {near}. Thanh toán linh hoạt, hỗ trợ vay ngân hàng.",
                }),
            new(AssetDomainType.PrivateHouse, ListingType.Sale, 25,
                new[] { "gv-quangtrung", "tb-hvt", "pn-pxl", "q3-kydong", "td-thaodien", "td-linhtrung", "q12-tth", "btan-tenlua", "td-anphu", "q5-thd", "hn-dongda", "hn-caugiay", "hn-bachkhoa", "hn-hoankiem", "dn-haichau", "bd-hiepthanh", "td-anphu", "bchanh-tankien", "q4-hoangdieu", "q7-nttthap", "hp-lechan", "ct-cairang", "bh-tanmai", "nt-vinhhai", "hn-caugiay" },
                "house", (40, 120),
                new[] { "Bán nhà {floors} tầng hẻm xe hơi {street}, {area}m², {d}", "Nhà phố {area}m² {bed}PN, {legal}, {d}", "Bán nhà {street} {area}m² — {hl}" },
                new[]
                {
                    "Nhà {floors} tầng, diện tích đất {area}m², mặt tiền {front}m, {bed} phòng ngủ, {bath} WC. Hướng {dir}, {legalLower}. {hlSentence} Khu dân cư hiện hữu, {near}.",
                    "Bán nhà hẻm xe hơi đường {street}, {d}. Kết cấu {floors} tầng chắc chắn, {bed} phòng ngủ. {hlSentence} Pháp lý {legalLower}, công chứng ngay. Gần {near}.",
                }),
            new(AssetDomainType.PrivateHouse, ListingType.Rent, 8,
                new[] { "pn-pxl", "q3-kydong", "tb-hvt", "hn-dongda", "dn-haichau", "bt-dbp", "ct-ninhkieu", "hp-ngoquyen" },
                "house", (50, 100),
                new[] { "Cho thuê nhà nguyên căn {floors} tầng {street}, {d}", "Nhà nguyên căn {bed}PN cho gia đình, {d}" },
                new[]
                {
                    "Cho thuê nhà nguyên căn {floors} tầng, {bed} phòng ngủ, {bath} WC, sân để xe. {hlSentence} Phù hợp gia đình hoặc làm văn phòng nhỏ. Khu vực {near}.",
                }),
            new(AssetDomainType.Land, ListingType.Sale, 18,
                new[] { "bchanh-tankien", "q12-tth", "td-linhtrung", "bd-dian", "bd-thuanan", "bd-hiepthanh", "dn-myan", "bchanh-tankien", "hn-dongda", "hn-mydinh", "btan-tenlua", "gv-quangtrung", "q12-tth", "dn-sontra", "ct-cairang", "bh-longbinh", "nt-vinhhai", "hp-lechan" },
                "land", (60, 300),
                new[] { "Bán đất nền {area}m² mặt tiền {front}m, {legal}, {d}", "Đất thổ cư {area}m² hẻm xe hơi, {d}", "Lô đất {area}m² xây dựng tự do — {d}" },
                new[]
                {
                    "Lô đất {area}m² ({front}m ngang), {legalLower}, thổ cư toàn bộ. Hướng {dir}. {hlSentence} Khu vực {near}, dân cư đông, thích hợp xây ở hoặc đầu tư.",
                    "Bán đất nền đường {street}, {d}. Diện tích {area}m², mặt tiền {front}m, đường trước đất rộng, xe hơi vào tận nơi. Pháp lý {legalLower}. Gần {near}.",
                }),
            new(AssetDomainType.Villa, ListingType.Sale, 6,
                new[] { "td-thaodien", "q7-pmh", "dn-myan", "td-anphu", "hn-mydinh", "nt-vinhhai" },
                "villa", (200, 420),
                new[] { "Bán biệt thự sân vườn {area}m², {d}", "Biệt thự {floors} tầng có hồ bơi, {d}" },
                new[]
                {
                    "Biệt thự {area}m² đất, {floors} tầng, {bed} phòng ngủ, sân vườn rộng và hồ bơi riêng. {hlSentence} Khu compound an ninh, {near}. Pháp lý {legalLower}.",
                }),
            new(AssetDomainType.Villa, ListingType.Rent, 2,
                new[] { "td-thaodien", "q7-pmh" },
                "villa", (220, 380),
                new[] { "Cho thuê biệt thự {bed}PN sân vườn, {d}" },
                new[]
                {
                    "Biệt thự {floors} tầng, {bed} phòng ngủ, sân vườn và hồ bơi, nội thất cao cấp. {hlSentence} Thích hợp gia đình chuyên gia nước ngoài. Khu vực {near}.",
                }),
            new(AssetDomainType.Shophouse, ListingType.Sale, 7,
                new[] { "q7-pmh", "td-anphu", "hn-mydinh", "q10-3thang2", "q7-nttthap", "ct-cairang", "hp-lechan" },
                "shop", (90, 160),
                new[] { "Bán shophouse mặt tiền {street} {area}m², {d}" },
                new[]
                {
                    "Shophouse {floors} tầng, {area}m² sàn trệt, mặt tiền {front}m đường {street}. Tầng trệt kinh doanh, tầng trên ở hoặc làm văn phòng. {hlSentence} Khu vực {near}.",
                }),
            new(AssetDomainType.Shophouse, ListingType.Rent, 3,
                new[] { "q7-pmh", "hn-mydinh", "nt-tranphu" },
                "shop", (90, 150),
                new[] { "Cho thuê shophouse {area}m² mặt tiền {front}m, {d}" },
                new[]
                {
                    "Shophouse {floors} tầng mặt tiền {street}, phù hợp showroom, nhà hàng, văn phòng giao dịch. {hlSentence} Lượng khách qua lại đông, {near}.",
                }),
            new(AssetDomainType.Office, ListingType.Rent, 6,
                new[] { "q3-nkkn", "tb-hvt", "q1-tandinh", "hn-dongda", "ct-ninhkieu", "hp-ngoquyen" },
                "office", (60, 250),
                new[] { "Văn phòng {area}m² {street}, {d}", "Cho thuê sàn văn phòng {area}m² hạng B, {d}" },
                new[]
                {
                    "Sàn văn phòng {area}m², trần cao, nhiều ánh sáng tự nhiên. Toà nhà có thang máy, máy phát điện, bãi đậu xe. {hlSentence} Vị trí {street}, {near}.",
                }),
            new(AssetDomainType.CommercialSpace, ListingType.Rent, 9,
                new[] { "q1-letthanhton", "q3-nkkn", "q5-thd", "hn-hoankiem", "pn-pxl", "dn-myan", "nt-tranphu", "bh-tanmai", "ct-ninhkieu" },
                "shop", (40, 200),
                new[] { "Mặt bằng kinh doanh mặt tiền {street} {front}m ngang", "Cho thuê mặt bằng {area}m² {hl}, {d}" },
                new[]
                {
                    "Mặt bằng {area}m², ngang {front}m, mặt tiền đường {street}, {d}. {hlSentence} Phù hợp quán cà phê, cửa hàng thời trang, chuỗi bán lẻ. Khu vực {near}.",
                }),
            new(AssetDomainType.Warehouse, ListingType.Rent, 3,
                new[] { "bchanh-tankien", "btan-tenlua", "bh-longbinh" },
                "warehouse", (300, 2000),
                new[] { "Cho thuê kho xưởng {area}m², xe container vào được, {d}", "Kho {area}m² có PCCC, {d}" },
                new[]
                {
                    "Kho xưởng {area}m², trần cao 9m, nền chịu tải tốt, hệ thống PCCC đạt chuẩn, xe container ra vào thoải mái. {hlSentence} Vị trí {street}, {near}.",
                }),
            new(AssetDomainType.Warehouse, ListingType.Sale, 4,
                new[] { "bd-dian", "bchanh-tankien", "bd-thuanan", "bh-longbinh" },
                "warehouse", (800, 3000),
                new[] { "Bán nhà xưởng {area}m² đang hoạt động, {d}" },
                new[]
                {
                    "Nhà xưởng {area}m² có văn phòng điều hành, điện 3 pha, giấy phép môi trường đầy đủ. Pháp lý {legalLower}. {hlSentence} Gần {near}.",
                }),
        };

        /// <summary>Điểm nhấn ngẫu nhiên — vừa làm tiêu đề đa dạng, vừa là thứ để trợ lý tìm
        /// nhà xếp hạng theo mong muốn mềm ("yên tĩnh", "ban công"...).</summary>
        public static readonly (string Short, string Sentence)[] Highlights =
        {
            ("yên tĩnh", "Hẻm cụt yên tĩnh, ít xe qua lại, rất hợp làm việc tại nhà."),
            ("có ban công", "Có ban công rộng đón nắng sáng, phơi đồ thoải mái."),
            ("thoáng mát", "Nhiều cửa sổ nên thoáng mát, sáng sủa cả ngày."),
            ("gần chợ", "Đi bộ vài phút là tới chợ và siêu thị."),
            ("mới xây", "Nhà mới xây, mọi thứ còn mới tinh."),
            ("an ninh tốt", "Khu dân cư an ninh, có bảo vệ và camera."),
            ("view sông", "Nhìn ra sông, buổi tối có gió mát."),
            ("hẻm xe hơi", "Hẻm xe hơi tránh nhau được, đậu xe trước nhà."),
            ("gần trường", "Gần trường học các cấp, tiện đưa đón con."),
            ("cho nuôi thú cưng", "Chủ nhà cho nuôi thú cưng nhỏ."),
        };

        // ==================== Trạng thái và mốc thời gian ====================
        //
        // Hàm thuần theo số thứ tự tin — tất định giữa các lần tạo, và test kiểm được phân bổ mà
        // không cần cơ sở dữ liệu.

        /// <summary>Trạng thái tin nguyên căn thứ <paramref name="idx"/>. Mỗi 40 tin: 2 chờ duyệt (hàng
        /// đợi kiểm duyệt), 1 nháp, 1 cần sửa (tab "Cần chỉnh sửa" của chủ tin), 1 bị từ chối, 2 đã
        /// đóng — khoảng 17%, đủ cho khu quản trị mà không lấn tin công khai.</summary>
        public static ListingStatus StatusFor(int idx) => (idx % 40) switch
        {
            3 or 23 => ListingStatus.Pending,
            11 => ListingStatus.Draft,
            13 => ListingStatus.ChangesRequested,
            35 => ListingStatus.Rejected,
            19 or 39 => ListingStatus.Closed,
            _ => ListingStatus.Approved,
        };

        /// <summary>Lý do đóng của tin đã đóng — đủ các loại để thẻ "kết quả tin đã đóng" có số liệu.
        /// Tin đóng rơi vào idx % 40 là 19 hoặc 39, nên xoay theo idx / 20 (tin đóng thứ mấy).</summary>
        public static ListingCloseReason CloseReasonFor(int idx) => (idx / 20 % 5) switch
        {
            0 or 1 => ListingCloseReason.TakenViaKgs,
            2 => ListingCloseReason.TakenElsewhere,
            3 => ListingCloseReason.Withdrawn,
            _ => ListingCloseReason.Expired,
        };

        /// <summary>Thứ tự tạo tin nguyên căn: theo <see cref="Specs"/>, tin thứ i của một loại hình
        /// lấy địa điểm thứ i % số địa điểm; Idx đánh số liên tục qua mọi loại hình (và quyết định
        /// trạng thái — <see cref="StatusFor"/>).</summary>
        public static IEnumerable<(Spec Spec, Place Place, int I, int Idx)> Layout()
        {
            var places = Places.ToDictionary(p => p.Key);
            var idx = 0;
            foreach (var spec in Specs)
                for (var i = 0; i < spec.Count; i++, idx++)
                    yield return (spec, places[spec.Places[i % spec.Places.Length]], i, idx);
        }

        /// <summary>Tin nguyên căn được duyệt bao nhiêu ngày trước lúc tạo dữ liệu: 1–35. Tin tự đóng
        /// sau 60 ngày hiển thị (ListingExpiryJob), nên mọi tin còn hiển thị ít nhất 25 ngày sau khi
        /// tạo — trước đây rải tới 55 ngày và tin hết hạn dần chỉ vài tuần sau.</summary>
        public static int PublishedDaysAgo(int idx) => 1 + idx * 13 % 35;

        /// <summary>Tin đã đóng được đóng bao nhiêu ngày trước lúc tạo dữ liệu — luôn sau ngày đăng
        /// (<see cref="PublishedDaysAgo"/>), nếu không thẻ "kết quả tin đã đóng" ra thời gian âm.</summary>
        public static int ClosedDaysAgo(int idx) => PublishedDaysAgo(idx) / 2;

        /// <summary>Nhu cầu mở cho chủ nhà còn hạn bao nhiêu ngày: 5–30 (hạn tối đa là 30 ngày —
        /// DemandExpiry). Tạo dữ liệu trước buổi bảo vệ 4 ngày thì mọi nhu cầu còn mở hôm đó, vài nhu
        /// cầu đang trong cửa sổ "sắp hết hạn" để trình diễn nút Gia hạn — nhưng không phải nhu cầu
        /// đầu tiên (kịch bản ghép đôi chính).</summary>
        public static int DemandOpenDays(int index) => 5 + (index * 7 + 13) % 26;

        // ==================== Toà nhà có mô hình 3D ====================

        /// <param name="Units">Theo tầng: danh sách (tên căn, diện tích). Rỗng = tầng không chia căn.</param>
        /// <param name="SaleShare">Tỉ lệ căn trống đem BÁN (phần còn lại cho thuê).</param>
        public sealed record Building(
            string Key, string Name, string Place, Owner Owner, AssetDomainType Type, int Floors,
            double FloorHeight, double Width, double Depth, double RotateDeg,
            Func<int, (string Name, double Area)[]> Units, double VacantRate, double SaleShare,
            string Images, string Description,
            /// <summary>false = chủ nhà mới khai toà nhà và danh sách căn, CHƯA dựng khung 3D —
            /// trang "Toà nhà" của chủ nhà có ca "Chưa dựng mô hình 3D".</summary>
            bool Modeled = true);

        public static readonly Building[] Buildings =
        {
            new("b-xvnt", "Toà căn hộ dịch vụ Xô Viết Nghệ Tĩnh", "bt-xvnt", Owner.Ngoc, AssetDomainType.Apartment,
                8, 3.3, 26, 16, 18,
                f => f == 1
                    ? new[] { ("Ki-ốt 1", 48.0), ("Ki-ốt 2", 48.0) }
                    : Enumerable.Range(1, 4).Select(k => ($"P.{f}0{k}", k is 1 or 4 ? 38.0 : 30.0)).ToArray(),
                0.33, 0, "apartment",
                "Toà căn hộ dịch vụ 8 tầng, có thang máy, bảo vệ 24/7, giặt sấy chung ở tầng thượng. Gần chợ Bà Chiểu, đi Quận 1 khoảng 10 phút."),
            new("b-ltt", "Toà văn phòng Lê Thánh Tôn", "q1-letthanhton", Owner.Kho, AssetDomainType.Office,
                12, 3.8, 30, 20, -12,
                f => f == 1 ? new[] { ("Sảnh lễ tân", 200.0) }
                    : new[] { ($"Sàn {f}A", 140.0), ($"Sàn {f}B", 110.0) },
                0.3, 0, "office",
                "Toà văn phòng hạng B 12 tầng tại trung tâm Quận 1. Hai thang máy, máy phát điện dự phòng 100%, hầm xe, lễ tân tầng trệt."),
            new("b-caugiay", "Chung cư mini Trần Thái Tông", "hn-caugiay", Owner.Bao, AssetDomainType.Room,
                7, 3.2, 18, 12, 8,
                f => f == 1 ? Array.Empty<(string, double)>()
                    : Enumerable.Range(1, 5).Select(k => ($"P.{f}0{k}", k == 5 ? 35.0 : 26.0)).ToArray(),
                0.3, 0, "room",
                "Chung cư mini 7 tầng, tầng 1 để xe, thang máy, khoá vân tay. Gần Đại học Quốc gia Hà Nội và công viên Cầu Giấy."),
            new("b-tdmu", "Nhà trọ cao tầng Trần Văn Ơn", "bd-phuhoa", Owner.Ha, AssetDomainType.Room,
                5, 3.1, 22, 11, 0,
                f => Enumerable.Range(1, 6).Select(k => ($"P.{f}0{k}", 20.0)).ToArray(),
                0.4, 0, "room",
                "Nhà trọ 5 tầng dành cho sinh viên, cách Đại học Thủ Dầu Một 5 phút đi bộ. Có wifi chung, máy giặt, camera, giờ giấc tự do."),
            new("b-myan", "Toà căn hộ biển Mỹ An", "dn-myan", Owner.Ha, AssetDomainType.Apartment,
                10, 3.2, 24, 18, 25,
                f => f == 1 ? new[] { ("Cửa hàng 1", 80.0), ("Cửa hàng 2", 80.0) }
                    : Enumerable.Range(1, 4).Select(k => ($"Căn {f}.0{k}", k is 1 or 4 ? 72.0 : 56.0)).ToArray(),
                0.4, 0.5, "apartment",
                "Toà căn hộ 10 tầng cách biển Mỹ Khê 300 m, hồ bơi tầng thượng, phù hợp ở hoặc cho thuê du lịch."),
            new("b-dbp", "Nhà trọ Điện Biên Phủ (mới khai)", "bt-dbp", Owner.Ngoc, AssetDomainType.Room,
                6, 3.1, 16, 12, 0,
                f => f == 1 ? Array.Empty<(string, double)>()
                    : Enumerable.Range(1, 4).Select(k => ($"P.{f}0{k}", k == 1 ? 28.0 : 22.0)).ToArray(),
                0.45, 0, "room",
                "Nhà trọ 6 tầng mới hoàn thiện, tầng 1 để xe, thang máy, gần Landmark 81.",
                Modeled: false),
        };

        // ==================== Ảnh ====================

        /// <summary>Ảnh minh hoạ theo nhóm loại hình (Unsplash, đã kiểm tra truy cập được).</summary>
        public static readonly Dictionary<string, string[]> ImagePools = new()
        {
            ["room"] = Ids("photo-1505691938895-1758d7feb511", "photo-1522771739844-6a9f6d5f14af", "photo-1631049307264-da0ec9d70304",
                           "photo-1595526114035-0d45ed16cfbf", "photo-1513694203232-719a280e022f", "photo-1586023492125-27b2c045efd7",
                           "photo-1522708323590-d24dbb6b0267", "photo-1502672260266-1c1ef2d93688"),
            ["apartment"] = Ids("photo-1545324418-cc1a3fa10c00", "photo-1460317442991-0ec209397118", "photo-1502005229762-cf1b2da7c5d6",
                                "photo-1560448204-e02f11c3d0e2", "photo-1484154218962-a197022b5858", "photo-1556909114-f6e7ad7d3136",
                                "photo-1554995207-c18c203602cb", "photo-1493809842364-78817add7ffb", "photo-1618221195710-dd6b41faaea6"),
            ["house"] = Ids("photo-1512917774080-9991f1c4c750", "photo-1570129477492-45c003edd2be", "photo-1564013799919-ab600027ffc6",
                            "photo-1580587771525-78b9dba3b914", "photo-1600047509807-ba8f99d2cdde", "photo-1416331108676-a22ccb276e35",
                            "photo-1449844908441-8829872d2607", "photo-1518780664697-55e3ad937233", "photo-1484101403633-562f891dc89a",
                            "photo-1567496898669-ee935f5f647a"),
            ["villa"] = Ids("photo-1600596542815-ffad4c1539a9", "photo-1613490493576-7fde63acd811", "photo-1600585154340-be6161a56a0c",
                            "photo-1600607687939-ce8a6c25118c", "photo-1600566753190-17f0baa2a6c3", "photo-1567767292278-a4f21aa2d36e"),
            ["land"] = Ids("photo-1500382017468-9049fed747ef", "photo-1628624747186-a941c476b7ef", "photo-1501183638710-841dd1904471",
                           "photo-1430285561322-7808604715df", "photo-1523217582562-09d0def993a6"),
            ["office"] = Ids("photo-1497366216548-37526070297c", "photo-1497366811353-6870744d04b2", "photo-1524758631624-e2822e304c36",
                             "photo-1556761175-b413da4baf72", "photo-1497215728101-856f4ea42174", "photo-1504307651254-35680f356dfd"),
            ["shop"] = Ids("photo-1441986300917-64674bd600d8", "photo-1604719312566-8912e9227c6a", "photo-1599809275671-b5942cabc7a2",
                           "photo-1472851294608-062f824d29cc", "photo-1567401893414-76b7b1e5a7a5", "photo-1595846519845-68e298c2edd8"),
            ["warehouse"] = Ids("photo-1586528116311-ad8dd3c8310d", "photo-1553413077-190dd305871c", "photo-1494526585095-c41746248156",
                                "photo-1536376072261-38c75010e6c9", "photo-1590381105924-c72589b9ef3f"),
        };

        private static string[] Ids(params string[] ids)
            => ids.Select(id => $"https://images.unsplash.com/{id}?w=800").ToArray();

        // ==================== Nhu cầu của người tìm nhà ====================

        /// <summary>Bộ lọc đã lưu của người tìm nhà. <paramref name="Discoverable"/> = cho chủ tin
        /// thấy nhu cầu (ẩn danh) để mời xem nhà — dữ liệu cho tính năng ghép đôi hai chiều.</summary>
        public sealed record Demand(
            string Person, string Name, ListingType Type, string City, string? District,
            decimal? PriceMin, decimal? PriceMax, int? BedroomsMin, AssetDomainType[]? Types,
            bool Has3D, bool Discoverable, string? Note, string[]? Legal = null, int? Occupants = null);

        private static readonly AssetDomainType[] RoomOnly = { AssetDomainType.Room };
        private static readonly AssetDomainType[] Flat = { AssetDomainType.Apartment };
        private static readonly AssetDomainType[] House = { AssetDomainType.PrivateHouse };
        private const string BinhThanh = "Quận Bình Thạnh", GoVap = "Quận Gò Vấp", ThuDuc = "Thành phố Thủ Đức",
            Q7 = "Quận 7", Q10 = "Quận 10", CauGiay = "Quận Cầu Giấy", HaiBaTrung = "Quận Hai Bà Trưng",
            HaiChau = "Quận Hải Châu", Tdm = "Thành phố Thủ Dầu Một";

        /// <summary>Nhu cầu "gần khớp theo giá" — seeder đặt trần ngân sách theo giá THẬT của một
        /// tin đã duyệt (giá tin sinh ngẫu nhiên nên không ghi cứng được ở đây). Tên cố định để
        /// lần chạy lại dọn được.</summary>
        public static readonly (string Person, string Name, string Note)[] NearPriceDemands =
        {
            ("quan", "Phòng trọ ngân sách vừa phải", "Đi làm ca, cần phòng sạch, có chỗ phơi đồ. Giá sát ngân sách thì vẫn xem."),
            ("son", "Phòng có gác, giá mềm", "Ở một mình, ít nấu ăn, cần chỗ để xe máy an toàn."),
        };

        /// <summary>Trần ngân sách thấp hơn giá tin khoảng 5%, làm tròn xuống 100 nghìn — vừa
        /// lọt nhóm "gần khớp theo giá" (vượt không quá 10%).</summary>
        public static decimal NearPriceBudget(decimal listingPrice)
            => Math.Floor(listingPrice / 1.05m / 100_000m) * 100_000m;

        public static readonly Demand[] Demands =
        {
            new("khoa", "Phòng trọ Bình Thạnh dưới 5 triệu", ListingType.Rent, Hcm, "Quận Bình Thạnh",
                null, 5_000_000, null, new[] { AssetDomainType.Room }, false, true,
                "Đi làm ở Quận 1, cần phòng yên tĩnh, có chỗ để xe máy. Dọn vào đầu tháng sau."),
            new("khoa", "Căn hộ dịch vụ xem được 3D", ListingType.Rent, Hcm, null,
                null, 8_000_000, null, null, true, false, null),
            new("mai", "Nhà 3 phòng ngủ ở Thủ Đức dưới 11 tỷ", ListingType.Sale, Hcm, "Thành phố Thủ Đức",
                3_000_000_000, 11_000_000_000, 3, new[] { AssetDomainType.PrivateHouse }, false, true,
                "Gia đình 4 người, cần nhà có sổ, gần trường tiểu học, hẻm xe hơi càng tốt.",
                new[] { "Sổ hồng riêng", "Sổ hồng chung", "Sổ đỏ" }),
            new("huy", "Phòng gần ĐH Thủ Dầu Một dưới 3 triệu", ListingType.Rent, Bd, "Thành phố Thủ Dầu Một",
                null, 3_000_000, null, new[] { AssetDomainType.Room }, false, true,
                "Sinh viên năm 3, ở một mình, cần wifi ổn định để học online."),

            // ---- Bình Thạnh: khu đông người tìm phòng nhất ----
            new("lan", "Phòng gần Hàng Xanh dưới 4,5 triệu", ListingType.Rent, Hcm, BinhThanh, null, 4_500_000, null, RoomOnly, false, true,
                "Làm ở Quận 1, cần phòng có cửa sổ, giờ giấc tự do.", Occupants: 1),
            new("tuan", "Phòng Bình Thạnh cho 2 người", ListingType.Rent, Hcm, BinhThanh, null, 5_000_000, null, RoomOnly, false, true,
                "Hai anh em đi làm, cần phòng có gác, để được 2 xe máy.", Occupants: 2),
            new("my", "Phòng trọ Bình Thạnh 4 triệu", ListingType.Rent, Hcm, BinhThanh, null, 4_000_000, null, RoomOnly, false, true,
                "Nữ, đi làm giờ hành chính, cần khu an ninh.", Occupants: 1),
            new("dat", "Căn hộ 1 phòng ngủ Bình Thạnh", ListingType.Rent, Hcm, BinhThanh, null, 9_000_000, 1, Flat, false, true,
                "Làm việc ở nhà nhiều, cần căn yên tĩnh, internet tốt.", Occupants: 1),
            new("phong", "Căn hộ Bình Thạnh cho vợ chồng", ListingType.Rent, Hcm, BinhThanh, null, 12_000_000, 2, Flat, false, true,
                "Vợ chồng trẻ, có một bé mèo, muốn ở lâu dài.", Occupants: 2),

            // ---- Gò Vấp ----
            new("quan", "Phòng Gò Vấp dưới 3,5 triệu", ListingType.Rent, Hcm, GoVap, null, 3_500_000, null, RoomOnly, false, true,
                "Đi làm ca tối, cần nơi giờ giấc thoải mái.", Occupants: 1),
            new("long", "Phòng trọ Gò Vấp giá rẻ", ListingType.Rent, Hcm, GoVap, null, 3_000_000, null, RoomOnly, false, true,
                "Ở cùng một người bạn, cần chỗ nấu ăn.", Occupants: 2),
            new("nhi", "Phòng Gò Vấp gần trường", ListingType.Rent, Hcm, GoVap, null, 3_500_000, null, RoomOnly, false, true,
                "Sinh viên năm 2, cần phòng sạch, gần trạm xe buýt."),
            new("son", "Phòng Gò Vấp có gác", ListingType.Rent, Hcm, GoVap, null, 4_000_000, null, RoomOnly, false, true,
                "Kỹ thuật viên, đi làm sớm, cần chỗ để xe an toàn.", Occupants: 1),

            // ---- Thủ Đức (thuê) ----
            new("nhi", "Phòng gần làng đại học Thủ Đức", ListingType.Rent, Hcm, ThuDuc, null, 3_000_000, null, RoomOnly, false, true,
                "Ở ghép với một bạn cùng lớp.", Occupants: 2),
            new("tuan", "Phòng Thủ Đức gần khu công nghệ cao", ListingType.Rent, Hcm, ThuDuc, null, 4_000_000, null, RoomOnly, false, true,
                "Kỹ sư mới đi làm, cần wifi mạnh."),
            new("long", "Phòng trọ Linh Trung", ListingType.Rent, Hcm, ThuDuc, null, 2_800_000, null, RoomOnly, false, true,
                "Làm ở khu chế xuất Linh Trung, đi ca.", Occupants: 1),
            new("dat", "Căn hộ Thủ Đức gần metro", ListingType.Rent, Hcm, ThuDuc, null, 10_000_000, 2, Flat, false, true,
                "Muốn đi metro đi làm, cần căn 2 phòng ngủ để làm việc ở nhà.", Occupants: 2),

            // ---- Quận 7 ----
            new("my", "Căn hộ Quận 7 gần Phú Mỹ Hưng", ListingType.Rent, Hcm, Q7, null, 13_000_000, 1, Flat, false, true,
                "Làm ở ngân hàng gần đó, cần căn có hồ bơi càng tốt.", Occupants: 1),
            new("phong", "Căn hộ 2 phòng ngủ Quận 7", ListingType.Rent, Hcm, Q7, null, 15_000_000, 2, Flat, false, true,
                "Gia đình nhỏ, cần gần trường mầm non.", Occupants: 3),
            new("trang", "Căn hộ Quận 7 yên tĩnh", ListingType.Rent, Hcm, Q7, null, 11_000_000, 1, Flat, false, true,
                "Giáo viên, cần căn yên tĩnh để soạn bài.", Occupants: 1),

            // ---- Quận 10 ----
            new("lan", "Phòng Quận 10 gần chợ", ListingType.Rent, Hcm, Q10, null, 5_000_000, null, RoomOnly, false, true,
                "Muốn gần chỗ làm ở Quận 10 để đi bộ được."),
            new("quan", "Phòng Quận 10 có máy lạnh", ListingType.Rent, Hcm, Q10, null, 5_500_000, null, RoomOnly, false, true,
                "Cần máy lạnh và máy giặt chung.", Occupants: 1),
            new("trang", "Phòng Quận 10 cho giáo viên", ListingType.Rent, Hcm, Q10, null, 6_000_000, null, RoomOnly, false, true,
                "Dạy ở trường gần đây, cần phòng sạch, chủ nhà dễ tính."),

            // ---- Thủ Đức (mua) ----
            new("thao", "Nhà phố Thủ Đức dưới 9 tỷ", ListingType.Sale, Hcm, ThuDuc, 4_000_000_000, 9_000_000_000, 3, House, false, true,
                "Gia đình 5 người, cần nhà có sổ, gần chợ.", new[] { "Sổ hồng riêng", "Sổ đỏ" }),
            new("phong", "Nhà Thủ Đức cho gia đình trẻ", ListingType.Sale, Hcm, ThuDuc, 3_000_000_000, 7_000_000_000, 2, House, false, true,
                "Mua lần đầu, cần nhà pháp lý rõ ràng.", new[] { "Sổ hồng riêng" }),

            // ---- Hà Nội: Cầu Giấy ----
            new("vy", "Phòng Cầu Giấy gần ĐH Quốc gia", ListingType.Rent, Hn, CauGiay, null, 3_500_000, null, RoomOnly, false, true,
                "Sinh viên năm cuối, cần phòng yên tĩnh để làm luận văn.", Occupants: 1),
            new("dat", "Phòng Cầu Giấy cho người đi làm", ListingType.Rent, Hn, CauGiay, null, 5_000_000, null, RoomOnly, false, true,
                "Chuyển công tác ra Hà Nội nửa năm."),
            new("trang", "Căn hộ mini Cầu Giấy", ListingType.Rent, Hn, CauGiay, null, 6_500_000, null, Flat, false, true,
                "Cần căn có bếp riêng, thang máy.", Occupants: 1),
            new("my", "Phòng Cầu Giấy gần Duy Tân", ListingType.Rent, Hn, CauGiay, null, 4_500_000, null, RoomOnly, false, true,
                "Làm ở toà văn phòng phố Duy Tân."),

            // ---- Hà Nội: Hai Bà Trưng ----
            new("vy", "Phòng gần Bách Khoa dưới 3 triệu", ListingType.Rent, Hn, HaiBaTrung, null, 3_000_000, null, RoomOnly, false, true,
                "Ở ghép với bạn cùng lớp.", Occupants: 2),
            new("nhi", "Phòng Hai Bà Trưng cho sinh viên", ListingType.Rent, Hn, HaiBaTrung, null, 3_200_000, null, RoomOnly, false, true,
                "Sinh viên trao đổi một học kỳ ở Hà Nội."),
            new("tuan", "Phòng Hai Bà Trưng gần hồ", ListingType.Rent, Hn, HaiBaTrung, null, 4_500_000, null, RoomOnly, false, true,
                "Làm dự án ngắn hạn 6 tháng ở Hà Nội.", Occupants: 1),

            // ---- Đà Nẵng: Hải Châu ----
            new("son", "Phòng Hải Châu gần sông Hàn", ListingType.Rent, Dn, HaiChau, null, 3_500_000, null, RoomOnly, false, true,
                "Chuyển vào Đà Nẵng làm việc, cần phòng gần trung tâm."),
            new("lan", "Căn hộ Hải Châu cho người làm từ xa", ListingType.Rent, Dn, HaiChau, null, 8_000_000, 1, Flat, false, true,
                "Làm việc từ xa, cần internet ổn định, view thoáng.", Occupants: 1),
            new("thao", "Phòng Hải Châu cho mẹ và con", ListingType.Rent, Dn, HaiChau, null, 5_000_000, null, RoomOnly, false, true,
                "Hai mẹ con, con học tiểu học gần đó.", Occupants: 2),

            // ---- Bình Dương: Thủ Dầu Một ----
            new("long", "Phòng Thủ Dầu Một gần khu công nghiệp", ListingType.Rent, Bd, Tdm, null, 2_500_000, null, RoomOnly, false, true,
                "Công nhân, đi ca, cần phòng có chỗ nấu ăn.", Occupants: 2),
            new("quan", "Phòng Thủ Dầu Một có gác", ListingType.Rent, Bd, Tdm, null, 3_000_000, null, RoomOnly, false, true,
                "Ở một mình, cần chỗ để xe."),
            new("nhi", "Phòng gần ĐH Thủ Dầu Một cho 2 người", ListingType.Rent, Bd, Tdm, null, 3_000_000, null, RoomOnly, false, true,
                "Ở cùng em gái đang học năm nhất.", Occupants: 2),
        };
    }
}
