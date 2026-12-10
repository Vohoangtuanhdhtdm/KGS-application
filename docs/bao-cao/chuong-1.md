# CHƯƠNG 1. TỔNG QUAN BÀI TOÁN VÀ CÔNG NGHỆ SỬ DỤNG

Chương này nêu bài toán của đồ án, khảo sát các nền tảng hiện có để xác định khoảng trống, rồi trình bày hướng tiếp cận của BigFortune và cơ sở lựa chọn công nghệ.

## 1.1. BÀI TOÁN TÌM KIẾM VÀ KẾT NỐI BẤT ĐỘNG SẢN TRỰC TUYẾN

Người thuê hoặc mua nhà trên mạng phải trả lời ba câu hỏi: tổng chi phí bao nhiêu và có hợp lý không, đi lại có thuận tiện không, làm sao gặp được người có đúng chỗ ở đó. Mỗi câu gắn với một vấn đề.

**Thông tin về giá và chi phí thiếu minh bạch.** Luật Kinh doanh bất động sản năm 2023 lấy công khai, minh bạch làm nguyên tắc (Quốc hội, 2023, Điều 4), nhưng nghĩa vụ công khai thông tin trước khi kinh doanh đặt cho doanh nghiệp; với nhà ở có sẵn, thông tin phải công khai gồm giấy chứng nhận, các hạn chế về quyền và việc thế chấp, không nêu tiền thuê hay phí hàng tháng (Điều 6). Người bán không nhằm mục đích kinh doanh, người bán hoặc cho thuê dưới mức quy mô nhỏ không phải tuân thủ luật này (Điều 9). Đồ án dẫn luật đang có hiệu lực khi viết; luật sửa đổi được Quốc hội thông qua ngày 21/11/2026, có hiệu lực từ ngày 01/7/2027 (Minh Khôi, 2026). Vì vậy, thông tin trên tin cá nhân phụ thuộc nhiều vào người đăng và nền tảng. Với tin bán, giá rao tiềm ẩn sai lệch lựa chọn so với giá giao dịch (Trần Thị Thanh Thảo, 2026), nên người mua cần một mốc tham khảo ghi rõ tính từ loại giá nào.

**Tìm theo vị trí còn thô.** Với tin rao bán tại Thành phố Hồ Chí Minh, phường là đặc trưng quan trọng nhất của mô hình giá chỉ dùng dữ liệu có cấu trúc, ở cả ba phân khúc căn hộ chung cư, đất nền, nhà riêng (Trần Thị Thanh Thảo, 2026). Nhưng tên địa bàn chưa mô tả hết vị trí: chỉ trong Quận 4, một mô hình định giá đất ở năm 2025 chia ra các vùng giá trung bình từ khoảng 62 đến 383,44 triệu đồng/m², khác nhau theo khả năng tiếp cận (mặt tiền hay hẻm), khả năng kinh doanh, khu vực và công trình vị thế (Võ Quốc Khánh, Nguyễn Hữu Cường, Nguyễn Vân Anh, & Nguyễn Kim Huệ, 2026). <!-- nguon: TL_Q4_THAP, TL_Q4_CAO --> Người tìm nhà còn cần biết đi tới nơi làm việc hay trường học mất bao lâu, điều mà tên phường hay khoảng cách đường chim bay chỉ trả lời gián tiếp.

**Kết nối chủ yếu một chiều.** Trong mô hình tin rao, người có nhà đăng tin còn người tìm nhà tự lọc và liên hệ; nhu cầu của người tìm thường không đến được người có nhà phù hợp (mục 1.2). Muốn đảo chiều, nền tảng còn phải giữ kín danh tính người tìm và ngăn nội dung rác.

## 1.2. KHẢO SÁT CÁC NỀN TẢNG HIỆN CÓ

### 1.2.1. Phương pháp và giới hạn khảo sát

Đồ án khảo sát 5 nền tảng theo 8 tiêu chí rút từ ba vấn đề trên và các công cụ hỗ trợ quyết định: ba nền tảng trong nước (batdongsan.com.vn, nhatot.com, alonhadat.com.vn) và hai nền tảng nước ngoài làm tham chiếu (zillow.com, rightmove.co.uk). <!-- nguon: KS_SO_NEN_TANG, KS_SO_TIEU_CHI --> Khảo sát thực hiện ngày 03/12/2026 bằng cách mở trang công khai như người dùng chưa đăng nhập và ghi lại nhãn, nút, bộ lọc nhìn thấy. <!-- nguon: KS_NGAY --> Số trang xem được ít và không đều: batdongsan.com.vn 2, nhatot.com 1, alonhadat.com.vn 3, zillow.com 1 (không hiện tin nào), rightmove.co.uk 3. Trong đó batdongsan.com.vn, nhatot.com và zillow.com chặn lượt truy cập tự động đầu tiên, nên được xem lại cùng ngày bằng phiên trình duyệt thông thường.

"Không thấy" vì vậy chỉ có nghĩa là không quan sát được trên các trang đã xem, không có nghĩa là nền tảng không có tính năng. Tính năng mới thấy dấu hiệu, chưa dùng thử thì ghi "chưa mở" hoặc "chưa xác nhận". Địa chỉ các trang đã xem và bằng chứng từng ô ở mục A.8 Phụ lục A.

### 1.2.2. Kết quả và khoảng trống

Bảng 1.1 tổng hợp kết quả quan sát, trong đó AI (Artificial Intelligence) là trí tuệ nhân tạo và 3D là ba chiều.

**Bảng 1.1.** Tính năng quan sát được trên các nền tảng

| Tiêu chí | batdongsan.com.vn | nhatot.com | alonhadat.com.vn | zillow.com | rightmove.co.uk |
|---|---|---|---|---|---|
| 1. Lọc đa tiêu chí | Có | Có | Có | Có | Có |
| 2. Tìm trên bản đồ | Có | Không thấy | Không thấy | Có | Có |
| 3. Tìm theo vùng hoặc thời gian di chuyển | Không thấy | Không thấy | Không thấy | Có, chưa mở (a) | Không thấy |
| 4. Định giá tự động | Không thấy | Không thấy | Không thấy | Có, chưa xác nhận (b) | Có (c) |
| 5. Trợ lý AI, hội thoại | Không thấy | Không thấy | Không thấy | Không thấy | Có, chưa mở (d) |
| 6. Đăng nhu cầu để chủ nhà tiếp cận | Không thấy | Không thấy | Có, chưa xác nhận (e) | Không thấy | Không thấy |
| 7. Tổng chi phí thuê | Không thấy | Không thấy | Không thấy | Không thấy (f) | Không thấy |
| 8. Xem toà nhà 3D | Không thấy | Không thấy | Không thấy | Không thấy (f) | Không thấy (g) |

*(a) Nút "Draw" để vẽ vùng; không thấy lựa chọn thời gian di chuyển. (b) Liên kết "About Zestimates", trang giải thích không mở được. (c) Công cụ dành cho chủ nhà. (d) Thẻ "AI Search". (e) Loại tin "Cần mua", "Cần thuê"; chưa rõ cách chủ nhà tiếp cận. (f) Trang không hiện tin nào nên không quan sát được ở mức tin. (g) Có biểu tượng tham quan ảo, chưa xác định loại.*

*(Nguồn: Tác giả khảo sát, 2026)*

Lọc theo thuộc tính có ở cả năm nền tảng, tìm trên bản đồ thấy ở ba nền tảng. Từ các tiêu chí còn lại, trong giới hạn đã nêu, đồ án rút ra bốn khoảng trống:

1. **Vị trí theo thời gian đi lại.** Zillow có công cụ tự vẽ vùng, nhưng không thấy nền tảng nào cho lọc theo thời gian di chuyển.
2. **Chi phí và mốc giá.** Ở bốn nền tảng xem được tin cho thuê, danh sách tin hiện giá thuê mà không có tổng chi phí hàng tháng. Định giá tự động có ở Rightmove và có dấu hiệu ở Zillow, không thấy ở ba nền tảng trong nước.
3. **Nhu cầu của người tìm nhà.** Ngoài dấu hiệu ở alonhadat.com.vn, chỉ thấy công cụ lưu tìm kiếm hoặc nhận thông báo tin mới, vẫn theo chiều người tìm đi tìm tin.
4. **Công cụ diễn đạt và hình dung.** Trợ lý AI chỉ thấy nhãn ở Rightmove; mô hình 3D của toà nhà không thấy ở nền tảng nào, dù Zillow chưa quan sát được ở mức tin và Rightmove có biểu tượng tham quan ảo chưa rõ loại.

## 1.3. HƯỚNG TIẾP CẬN CỦA ĐỒ ÁN

BigFortune là nền tảng web có hai trụ cột, tìm kiếm và kết nối hai chiều, cùng nhóm công cụ hỗ trợ quyết định. Các giải pháp dưới đây đáp lại từng khoảng trống ở mục 1.2.2.

**Trụ cột tìm kiếm.** Với khoảng trống thứ nhất, đồ án cho phép tìm trong vùng đến được sau một số phút di chuyển theo mạng đường, kết hợp với mọi bộ lọc khác (mục 4.1). Với phần diễn đạt của khoảng trống thứ tư, người dùng gõ hoặc nói nhu cầu; mô hình ngôn ngữ lớn LLM (Large Language Model) chỉ dịch câu thành bộ lọc (mục 4.2).

**Trụ cột kết nối hai chiều.** Với khoảng trống thứ ba, người tìm nhà đăng nhu cầu ẩn danh, đã qua sàng lọc, để người đăng tin phù hợp gửi lời mời; danh tính chỉ mở khi lời mời được nhận (mục 4.3).

**Hỗ trợ quyết định.** Với khoảng trống thứ hai, tin cho thuê tách từng khoản phí cố định để lọc theo tổng chi phí (mục 4.1, 4.7); tin bán có giá tham khảo kèm khoảng giá (mục 4.4), và chỉ số giá cho biết diễn biến giá rao theo khu vực (mục 4.5). Với phần hình dung của khoảng trống thứ tư, toà nhà được dựng 3D từ dữ liệu chủ nhà khai (mục 4.6).

Mô hình định giá và chỉ số giá do đồ án huấn luyện trên dữ liệu giá rao bán công khai nên kết quả chỉ để tham khảo, còn mô hình ngôn ngữ và hội thoại giọng nói là dịch vụ của bên thứ ba mà đồ án tích hợp, ràng buộc và kiểm tra đầu ra.

## 1.4. CÔNG NGHỆ SỬ DỤNG VÀ CƠ SỞ LỰA CHỌN

### 1.4.1. Tổng hợp công nghệ

Bảng 1.2 liệt kê công nghệ chính, lý do chọn và đánh đổi; "đã so", "đã thử" chỉ ghi khi có trong tài liệu hay mã nguồn của dự án. Quyết định kiến trúc thuộc mục 3.1.

**Bảng 1.2.** Công nghệ sử dụng và cơ sở lựa chọn

| Thành phần | Công nghệ | Lý do chọn | Phương án khác, đánh đổi |
|---|---|---|---|
| Máy chủ cung cấp giao diện lập trình ứng dụng API (Application Programming Interface) | ASP.NET Core 8 (Microsoft, n.d.-a), Entity Framework Core (EF Core) 8.0 (Microsoft, n.d.-c) <!-- nguon: PB_ASPNET, PB_EFCORE --> | Có sẵn xác thực, phân quyền, giới hạn tần suất; EF Core ghép điều kiện thuộc tính và không gian vào một truy vấn | Học máy phải gọi sang dịch vụ khác |
| Cơ sở dữ liệu | PostgreSQL 16 (theo thiết kế triển khai), phần mở rộng PostGIS <!-- nguon: AWS_PG --> | Truy vấn bán kính, vùng đi lại và tìm từ khoá không dấu ngay nơi lưu tin | Không dùng Elasticsearch vì PostgreSQL đủ cho quy mô này và bớt một hệ thống phải vận hành |
| Ứng dụng web | React 19.2, TypeScript 5.9, TanStack Router và TanStack Query <!-- nguon: PB_REACT, PB_TS --> | Đồng bộ bản đồ, bộ lọc, danh sách với địa chỉ trang | Phụ thuộc mã chạy ở trình duyệt |
| Bản đồ | Mapbox GL JS 3.31, Isochrone API (Mapbox, n.d.-a, n.d.-b); Leaflet 1.9 dự phòng <!-- nguon: PB_MAPBOX, PB_LEAFLET --> | Cung cấp vùng đi lại theo mạng đường, khối 3D, nhãn tiếng Việt | Đã thử Leaflet với bản đồ dạng ảnh: nhãn vẫn lẫn tiếng Anh, nên chỉ làm dự phòng; phụ thuộc dịch vụ ngoài |
| Dịch vụ học máy | Python 3.12, FastAPI 0.115, LightGBM 4.5, scikit-learn 1.5 <!-- nguon: PB_PYTHON, PB_FASTAPI, PB_LGBM, PB_SKLEARN --> | Dùng cùng một ngôn ngữ và cùng mã tạo đặc trưng cho huấn luyện và phục vụ | LightGBM đã so với ba mô hình nền (mục 4.4.1); thêm một ngôn ngữ phải bảo trì |
| Hiểu câu tìm kiếm | Groq API (Groq, n.d.) | Trả đầu ra theo lược đồ khai báo trước | Đã so ba mô hình trên cùng bộ câu (mục 4.2); phụ thuộc hạn mức bên thứ ba |
| Trợ lý giọng nói | Gemini Live API (Google, n.d.) | Nghe – nói trực tiếp tiếng Việt, gọi được hàm, có token tạm cho trình duyệt, có gói miễn phí | Đã so ở bước thiết kế với nền tảng trọn gói (Vapi, ElevenLabs) và cách tự ghép Web Speech API với Groq; phụ thuộc bên thứ ba |
| Thời gian thực, tác vụ nền | SignalR 8.0 (Microsoft, n.d.-b), Hangfire 1.8 <!-- nguon: PB_SIGNALR, PB_HANGFIRE --> | Báo lời mời, hàng đợi duyệt tức thời; lịch tác vụ lưu luôn trong PostgreSQL | Tác vụ nền dùng chung tài nguyên với API |
| Đóng gói, tích hợp liên tục | Docker (Docker Inc., n.d.), GitHub Actions (GitHub, n.d.) | Ba thành phần được dựng, kiểm tra cùng một cách | Phải duy trì ảnh, quy trình riêng |
| Hạ tầng trong thiết kế triển khai | AWS (Amazon Web Services), Terraform từ 1.10 (HashiCorp, n.d.) <!-- nguon: PB_TERRAFORM --> | Hạ tầng viết thành mã, kiểm tra và dựng lại được | Gắn với một nhà cung cấp; đồ án trình bày thiết kế, mã và quy trình (mục 3.6.2, 4.9) |

*(Nguồn: Tác giả, 2026, phiên bản theo tệp khai báo phụ thuộc và cấu hình của dự án)*

### 1.4.2. Các lựa chọn then chốt

**PostgreSQL và PostGIS.** Câu hỏi đặc trưng của BigFortune trộn điều kiện thuộc tính với không gian, chẳng hạn căn dưới một mức chi phí, cho nuôi thú cưng và nằm trong vùng đến được sau 15 phút. Nhờ PostGIS (PostGIS Project Steering Committee & OSGeo, n.d.) và tìm kiếm toàn văn (full-text search) có sẵn trong PostgreSQL (PostgreSQL Global Development Group, n.d.), một truy vấn trả lời được cả câu, và việc ghép nhu cầu với tin dùng lại đúng truy vấn đó. Đổi lại, tìm từ khoá chỉ ở mức khớp từ.

**LightGBM.** Dữ liệu định giá có cột địa danh với rất nhiều giá trị và nhiều ô trống do người đăng không khai. LightGBM, thuật toán cây tăng cường độ dốc (gradient boosting) (Ke et al., 2017), nhận trực tiếp cột phân loại và ô trống nên không phải điền số liệu giả định. Trần Thị Thanh Thảo (2026) dùng XGBoost, một mô hình cùng họ, trên dữ liệu tương tự; đồ án chưa so sánh trực tiếp hai thư viện.

## 1.5. TIỂU KẾT

Từ ba vấn đề của bài toán và khảo sát có giới hạn trên năm nền tảng, Chương 1 rút ra bốn khoảng trống về vị trí, chi phí, nhu cầu của người tìm nhà và công cụ hỗ trợ. BigFortune đáp lại bằng hai trụ cột cùng nhóm công cụ hỗ trợ quyết định; Chương 2 chuyển hướng này thành yêu cầu cụ thể.
