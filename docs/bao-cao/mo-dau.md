# MỞ ĐẦU

## 1. LÝ DO CHỌN ĐỀ TÀI

Thuê hay mua nhà là quyết định ảnh hưởng lâu dài tới chi phí và sinh hoạt của người tìm nhà. Các nền tảng tin rao trực tuyến đã giúp việc đăng và lọc tin dễ dàng hơn, nhưng một tin rao vẫn khó trả lời ba câu hỏi: tổng chi phí là bao nhiêu và có hợp lý không, nơi ở có thuận tiện đi lại không, và làm sao để người có nhà phù hợp biết tới nhu cầu của người tìm. Mục 1.1 phân tích ba câu hỏi này, mục 1.2 khảo sát cách các nền tảng hiện có đáp ứng.

Để trả lời các câu hỏi đó, cần kết hợp truy vấn không gian theo mạng đường, mô hình học máy trên dữ liệu giá, mô hình ngôn ngữ để hiểu câu mô tả và một quy trình kết nối giữ kín danh tính người tìm. Bài toán vì vậy phù hợp để vận dụng trọn quy trình kỹ thuật phần mềm, từ phân tích yêu cầu đến kiểm thử, và đồ án chọn đề tài "Xây dựng nền tảng hỗ trợ tìm kiếm và kết nối bất động sản BigFortune".

## 2. MỤC TIÊU NGHIÊN CỨU

### Mục tiêu tổng quát

Đề tài hướng đến xây dựng một nền tảng công nghệ hỗ trợ quá trình tìm kiếm, kết nối và giao dịch bất động sản giữa người có nhu cầu mua/thuê và người có nhu cầu bán/cho thuê, ứng dụng dữ liệu không gian địa lý và các kỹ thuật trí tuệ nhân tạo AI (Artificial Intelligence) nhằm nâng cao chất lượng trải nghiệm tìm kiếm cũng như độ tin cậy của thông tin trên nền tảng.

### Mục tiêu cụ thể

Theo đề cương đã đăng ký, đồ án có ba nhóm mục tiêu nghiên cứu và một yêu cầu chung về sản phẩm:

1. Nghiên cứu và xây dựng hạ tầng thu thập, xử lý, tổ chức dữ liệu bất động sản từ nhiều nguồn (dữ liệu nội bộ nền tảng và dữ liệu thu thập từ thị trường), tạo nền tảng dữ liệu chung phục vụ các phân tích và huấn luyện mô hình.
2. Nghiên cứu, đề xuất và thử nghiệm các phương pháp tìm kiếm bất động sản dựa trên yếu tố không gian địa lý ở mức độ nâng cao hơn so với tìm kiếm thông thường, nhằm phản ánh sát hơn nhu cầu tiếp cận thực tế của người tìm kiếm.
3. Nghiên cứu và ứng dụng các mô hình học máy/trí tuệ nhân tạo phục vụ hai bài toán trọng tâm: (a) hỗ trợ định giá tham khảo bất động sản dựa trên dữ liệu thị trường và đặc trưng không gian, và (b) đánh giá, nâng cao độ tin cậy của thông tin trong các tin đăng công khai trên nền tảng.

Về sản phẩm, đề cương đặt ra một phần mềm có khả năng vận hành thực tế. Mức độ đạt từng mục tiêu được đối chiếu ở mục 5.6.

## 3. ĐỐI TƯỢNG VÀ PHẠM VI NGHIÊN CỨU

### Đối tượng nghiên cứu

Đối tượng nghiên cứu là quy trình tìm kiếm và kết nối bất động sản trực tuyến giữa người tìm nhà và người đăng tin, cùng các kỹ thuật hỗ trợ quy trình đó: tìm kiếm theo vùng đi lại, dịch câu tự nhiên thành bộ lọc, mô hình định giá và chỉ số giá học từ giá rao bán, ghép đôi nhu cầu với tin đăng và kiểm soát chất lượng thông tin.

### Phạm vi nghiên cứu

**Nội dung.** Đồ án xây dựng ứng dụng web gồm tìm kiếm, đăng và kiểm duyệt tin, đăng nhu cầu và ghép đôi, hỗ trợ quyết định, tài khoản và quản trị. Nền tảng dừng ở bước kết nối. Định giá chỉ áp dụng cho tin bán và dựa trên giá rao bán, không phải giá giao dịch. Phần triển khai trên đám mây được trình bày ở mức kiến trúc, mã hạ tầng và quy trình.

**Không gian.** Mô hình định giá học từ tin rao bán trên cả nước. Thực nghiệm tìm kiếm không gian thực hiện tại Thành phố Hồ Chí Minh với ba điểm gốc ở Quận 1, Bình Thạnh và Thủ Đức, trên dữ liệu mô phỏng.

**Thời gian.** Chuỗi chỉ số giá gồm các tuần từ 02/06/2025 đến 22/09/2025; <!-- nguon: PI_TUAN_DAU, PI_TUAN_CUOI --> khảo sát nền tảng, kiểm thử hệ thống và đo thời gian truy vấn thực hiện trong tháng 12 năm 2026. Thời gian thực hiện đồ án: [SINH VIÊN BỔ SUNG: ngày bắt đầu và kết thúc theo quyết định giao đề tài].

### Điều chỉnh phạm vi so với đề cương

Đề cương cho phép chọn lại phương pháp và kỹ thuật theo dữ liệu, điều kiện thực tế, miễn là giữ đúng mục tiêu, và ưu tiên chiều sâu thay vì dàn trải. Đồ án có các điều chỉnh sau:

- **Loại ba phân hệ** Đối tác và Giao dịch, Tài chính và Báo cáo, Vận hành. Đây là thay đổi về nội dung, lớn hơn việc chọn lại kỹ thuật. Ba phân hệ này phục vụ quản lý hợp đồng, thu chi và bảo trì tài sản, không nằm trong ba mục tiêu cụ thể, nên được bỏ để tập trung vào tìm kiếm và kết nối.
- **Dừng trước bước giao dịch.** Phân hệ Đối tác và Giao dịch gắn với vế "giao dịch" của mục tiêu tổng quát, nên khi bỏ phân hệ này, mục tiêu tổng quát cũng thu hẹp: nền tảng hỗ trợ tới khi hai bên mở thông tin liên hệ và hẹn xem nhà, không hỗ trợ đặt cọc, ký hợp đồng hay thanh toán.
- **Thu hẹp hạ tầng dữ liệu.** Thay cho kiến trúc dữ liệu nhiều tầng và kho dữ liệu phân tích, đồ án xây dựng quy trình chuẩn bị dữ liệu phục vụ học máy, và chỉ từ một bộ dữ liệu công khai thay vì nhiều nguồn như mục tiêu 1 nêu. Mục tiêu 1 vì vậy chỉ đạt một phần.
- **Đặc trưng không gian của mô hình định giá ở mức địa danh.** Vị trí vào mô hình qua tên tỉnh, quận, phường, không có toạ độ hay khoảng cách vì bộ dữ liệu không có các trường này.
- **Nâng cao độ tin cậy bằng quy tắc và quy trình.** Đồ án dùng kiểm duyệt, báo vi phạm, công khai chi phí và cảnh báo giá lệch; chưa có thành phần học máy phát hiện tin bất thường, trùng lặp và chưa có chỉ báo tin cậy tổng hợp. Mục tiêu 3b cũng chỉ đạt một phần.
- **Không dùng hai kỹ thuật dự kiến** là biểu diễn vector và học sâu đa phương thức.
- **Bổ sung các chức năng phục vụ tìm kiếm và kết nối:** trợ lý AI nhận câu gõ hoặc giọng nói, ghép đôi hai chiều giữa nhu cầu và tin đăng, mô hình toà nhà ba chiều và chỉ số giá theo khu vực.

Sản phẩm chỉ có giao diện web, đúng với đề cương; đồ án không xây dựng ứng dụng di động.

## 4. PHƯƠNG PHÁP THỰC HIỆN

Đồ án kết hợp bốn phương pháp đã nêu trong đề cương:

- **Nghiên cứu tài liệu:** tổng hợp tài liệu về kiến trúc phần mềm, dữ liệu không gian, học máy; khảo sát các nền tảng hiện có (mục 1.2).
- **Phân tích và thiết kế hướng đối tượng:** xác định tác nhân, yêu cầu, ca sử dụng, mô hình lớp và sơ đồ tương tác (Chương 2, Chương 3).
- **Phát triển lặp:** hiện thực và kiểm thử từng phần trước khi tích hợp; lỗi tìm thấy khi đánh giá được sửa kèm kiểm thử hồi quy (mục 5.3, 5.4).
- **Thực nghiệm có mốc so sánh:** vùng đi lại so với vòng tròn bán kính (mục 4.1), trợ lý AI trước và sau khi thêm quy tắc kiểm tra (mục 4.2), mô hình định giá so với ba mô hình nền (mục 4.4), chỉ số giá so với trung vị thô (mục 4.5).

## 5. Ý NGHĨA KHOA HỌC VÀ THỰC TIỄN

### Ý nghĩa khoa học

Đồ án cho số liệu so sánh tìm theo vùng đi lại với tìm theo bán kính; đánh giá mô hình định giá trên dữ liệu rao bán tại Việt Nam, kèm khoảng giá có kiểm tra độ phủ; và đo mức chính xác khi mô hình ngôn ngữ chỉ dịch câu tìm kiếm thành bộ lọc. Các kết quả gắn với dữ liệu và điều kiện đo nêu ở Chương 4, Chương 5.

### Ý nghĩa thực tiễn

Người tìm nhà có thể lọc theo thời gian đi lại và tổng chi phí cố định, tham khảo mốc giá rao và để người có nhà chủ động liên hệ mà chưa lộ danh tính. Người đăng tin biết nhu cầu nào khớp với tin của mình, còn quản trị viên có quy trình kiểm duyệt lưu vết.

## 6. BỐ CỤC CỦA ĐỒ ÁN

Ngoài phần Mở đầu, Kết luận và kiến nghị, Tài liệu tham khảo và Phụ lục, đồ án gồm năm chương:

- **Chương 1. Tổng quan bài toán và công nghệ sử dụng:** bài toán, khảo sát nền tảng hiện có, hướng tiếp cận, cơ sở chọn công nghệ.
- **Chương 2. Phân tích yêu cầu:** quy trình đề xuất, yêu cầu, quy tắc nghiệp vụ, ca sử dụng, mô hình lĩnh vực.
- **Chương 3. Thiết kế hệ thống:** kiến trúc, tương tác, lớp, cơ sở dữ liệu, giao diện lập trình, bảo mật, triển khai.
- **Chương 4. Hiện thực giải pháp và triển khai:** từng giải pháp cùng kết quả đo và hạn chế, sản phẩm đạt được, đóng gói, mã hạ tầng.
- **Chương 5. Kiểm thử và đánh giá:** kết quả kiểm thử, đánh giá yêu cầu phi chức năng, mức độ hoàn thành mục tiêu.
