# CHƯƠNG 1. TỔNG QUAN BÀI TOÁN VÀ CÔNG NGHỆ SỬ DỤNG

Chương này nêu bài toán của đồ án, khảo sát các nền tảng hiện có để xác định khoảng trống, rồi trình bày hướng tiếp cận của BigFortune và cơ sở lựa chọn công nghệ.

## 1.1. BÀI TOÁN TÌM KIẾM VÀ KẾT NỐI BẤT ĐỘNG SẢN TRỰC TUYẾN

Người thuê hoặc mua nhà trên mạng phải trả lời ba câu hỏi: chỗ ở có thuận tiện cho việc đi lại không, tổng chi phí là bao nhiêu và có hợp lý không, và làm thế nào gặp được người đang có đúng chỗ ở đó. Mỗi câu hỏi gắn với một vấn đề.

**Thông tin về giá và chi phí thiếu minh bạch.** Công khai, minh bạch là nguyên tắc đầu tiên của kinh doanh bất động sản theo Luật Kinh doanh bất động sản năm 2023 (Quốc hội, 2023, Điều 4). Tuy nhiên, nghĩa vụ công khai thông tin trước khi đưa bất động sản vào kinh doanh được đặt cho doanh nghiệp kinh doanh bất động sản; với nhà ở có sẵn, luật liệt kê giấy chứng nhận và các hạn chế về quyền, không nêu tiền thuê hay các khoản phí hàng tháng (Quốc hội, 2023, Điều 6). Cá nhân cho thuê nhà dưới mức quy mô nhỏ lại không thuộc diện phải tuân thủ luật này (Quốc hội, 2023, Điều 9). Vì vậy, với tin do cá nhân tự đăng, thông tin đầy đủ đến đâu phụ thuộc nhiều vào người đăng và yêu cầu của nền tảng. Với tin bán, giá trên tin là giá người bán đưa ra; một nghiên cứu trên tin rao bán tại Thành phố Hồ Chí Minh lưu ý giá rao có thể sai lệch so với giá của các giao dịch đã hoàn tất (Trần Thị Thanh Thảo, 2026). Người mua do đó cần một mốc tham khảo và cần biết mốc đó tính từ loại giá nào.

**Tìm theo vị trí còn thô.** Vị trí gắn chặt với giá trị bất động sản: trong cùng nghiên cứu trên, phường là đặc trưng quan trọng nhất của mô hình chỉ dùng dữ liệu có cấu trúc ở cả ba phân khúc (Trần Thị Thanh Thảo, 2026). Nhưng tên đơn vị hành chính không mô tả hết vị trí. Chỉ trong Quận 4, một mô hình định giá đất ở năm 2025 chia được các vùng có giá trung bình từ khoảng 62 đến 383,44 triệu đồng/m², khác nhau theo khả năng tiếp cận (mặt tiền hay hẻm), mật độ kinh doanh và khu vực (Võ Quốc Khánh, Nguyễn Hữu Cường, Nguyễn Vân Anh, & Nguyễn Kim Huệ, 2026). <!-- nguon: TL_Q4_THAP, TL_Q4_CAO --> Với người tìm nhà, điều cần biết thường là đi từ nhà tới nơi làm việc hay trường học mất bao lâu; bộ lọc theo quận, phường hay bán kính đường chim bay chỉ trả lời gián tiếp.

**Kết nối chủ yếu một chiều.** Trong mô hình tin rao, người có nhà đăng tin còn người tìm nhà tự lọc và liên hệ. Nhu cầu của người tìm, dù đã được diễn đạt thành bộ lọc, không đến được người có nhà phù hợp. Muốn đảo chiều, nền tảng còn phải giữ kín danh tính người tìm và ngăn nhu cầu giả, nội dung quảng cáo.

## 1.2. KHẢO SÁT CÁC NỀN TẢNG HIỆN CÓ

### 1.2.1. Phương pháp và giới hạn khảo sát

Đồ án khảo sát 5 nền tảng theo 8 tiêu chí rút từ ba vấn đề trên và các công cụ hỗ trợ quyết định: ba nền tảng trong nước (batdongsan.com.vn, nhatot.com, alonhadat.com.vn) và hai nền tảng nước ngoài làm tham chiếu (zillow.com, rightmove.co.uk). <!-- nguon: KS_SO_NEN_TANG, KS_SO_TIEU_CHI --> Khảo sát thực hiện ngày 03/12/2026 bằng cách mở một số trang công khai của mỗi nền tảng như người dùng chưa đăng nhập và ghi lại nhãn, nút, bộ lọc nhìn thấy. <!-- nguon: KS_NGAY -->

Kết quả chỉ phản ánh các trang đã xem trong ngày khảo sát: "Không thấy" nghĩa là không quan sát được tính năng trên các trang đó, không có nghĩa là nền tảng không có tính năng. Tính năng chỉ thấy nhãn, chưa dùng thử thì ghi "chưa mở" hoặc "chưa xác nhận". Các trang đã xem và bằng chứng từng ô lưu ở `so-lieu/khao-sat-nen-tang.md`.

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

*(a) Có nút "Draw" để vẽ vùng trên bản đồ, chưa thao tác; không thấy lựa chọn thời gian di chuyển. (b) Có liên kết "About Zestimates", trang giải thích không truy cập được. (c) Công cụ dành cho chủ nhà. (d) Có thẻ "AI Search", chưa dùng thử. (e) Ô loại tin có "Cần mua", "Cần thuê"; chưa xác nhận cách chủ nhà tiếp cận. (f) Trang đã mở không hiển thị tin nào nên không quan sát được ở mức tin. (g) Có biểu tượng tham quan ảo, chưa xác định loại nội dung.*

*(Nguồn: Tác giả khảo sát, 2026)*

Lọc theo thuộc tính có ở cả năm nền tảng, tìm trên bản đồ thấy ở ba nền tảng. Từ các tiêu chí còn lại, đồ án rút ra bốn khoảng trống, hiểu trong giới hạn khảo sát đã nêu:

1. **Vị trí theo thời gian đi lại.** Zillow có công cụ tự vẽ vùng, nhưng không thấy nền tảng nào cho lọc theo thời gian di chuyển.
2. **Chi phí và mốc giá.** Ở bốn nền tảng xem được tin cho thuê, danh sách tin hiện giá thuê mà không có tổng chi phí hàng tháng. Định giá tự động có ở Rightmove và có dấu hiệu ở Zillow, không thấy ở ba nền tảng trong nước.
3. **Nhu cầu của người tìm nhà.** Ngoài dấu hiệu ở alonhadat.com.vn, các công cụ thấy được là lưu tìm kiếm hoặc nhận thông báo tin mới, tức vẫn phục vụ chiều người tìm đi tìm tin.
4. **Công cụ diễn đạt và hình dung.** Trợ lý AI chỉ thấy nhãn ở Rightmove; mô hình 3D của toà nhà không thấy ở nền tảng nào.

## 1.3. HƯỚNG TIẾP CẬN CỦA ĐỒ ÁN

BigFortune là nền tảng web có hai trụ cột, tìm kiếm và kết nối hai chiều, cùng nhóm công cụ hỗ trợ quyết định. Mỗi khoảng trống ở mục 1.2.2 dẫn tới giải pháp trong Chương 4.

**Trụ cột tìm kiếm.** Với khoảng trống thứ nhất, đồ án cho phép tìm trong vùng đến được sau một số phút di chuyển theo mạng đường, kết hợp với mọi điều kiện lọc khác trong một truy vấn, và đo chênh lệch so với tìm theo bán kính (mục 4.1). Với phần diễn đạt của khoảng trống thứ tư, người dùng gõ hoặc nói nhu cầu; mô hình ngôn ngữ lớn LLM (Large Language Model) chỉ dịch câu thành bộ lọc, còn tin trả về luôn lấy từ cơ sở dữ liệu (mục 4.2).

**Trụ cột kết nối hai chiều.** Với khoảng trống thứ ba, người tìm nhà đăng nhu cầu ẩn danh, người đăng tin xem nhu cầu khớp với tin của mình và gửi lời mời; danh tính chỉ mở khi lời mời được nhận. Nhu cầu được sàng lọc bằng luật trước khi mở (mục 4.3).

**Hỗ trợ quyết định.** Với khoảng trống thứ hai, tin cho thuê có trường riêng cho từng khoản phí cố định để lọc theo tổng chi phí (mục 4.1, 4.7); tin bán có giá tham khảo kèm khoảng giá từ một mô hình định giá (mục 4.4), và chỉ số giá cho biết diễn biến giá rao theo khu vực (mục 4.5). Phần hình dung của khoảng trống thứ tư được giải quyết bằng mô hình toà nhà 3D dựng từ dữ liệu chủ nhà khai (mục 4.6).

Trong các thành phần trên, mô hình định giá và mô hình chỉ số giá do đồ án huấn luyện trên dữ liệu công khai; đó là giá rao bán nên kết quả chỉ có ý nghĩa tham khảo. Mô hình ngôn ngữ và hội thoại giọng nói là dịch vụ của bên thứ ba; phần việc của đồ án là ràng buộc, kiểm tra đầu ra và đánh giá.

## 1.4. CÔNG NGHỆ SỬ DỤNG VÀ CƠ SỞ LỰA CHỌN

### 1.4.1. Tổng hợp công nghệ

Bảng 1.2 liệt kê công nghệ chính, lý do chọn gắn với bài toán và đánh đổi phải chấp nhận. Cột cuối chỉ ghi "đã so" hoặc "đã thử" khi việc đó có trong tài liệu hay mã nguồn của dự án. Cách ghép các thành phần thành kiến trúc thuộc mục 3.1.

**Bảng 1.2.** Công nghệ sử dụng và cơ sở lựa chọn

| Thành phần | Công nghệ | Lý do chọn | Phương án khác, đánh đổi |
|---|---|---|---|
| Máy chủ cung cấp giao diện lập trình ứng dụng API (Application Programming Interface) | ASP.NET Core 8 (Microsoft, n.d.-a), Entity Framework Core (EF Core) 8.0 (Microsoft, n.d.-c) <!-- nguon: PB_ASPNET, PB_EFCORE --> | Có sẵn xác thực, phân quyền, giới hạn tần suất; EF Core ghép điều kiện thuộc tính và không gian vào một truy vấn | Học máy phải gọi sang dịch vụ khác |
| Cơ sở dữ liệu | PostgreSQL 16 (theo thiết kế triển khai), phần mở rộng PostGIS <!-- nguon: AWS_PG --> | Truy vấn bán kính, vùng đi lại và tìm từ khoá không dấu ngay nơi lưu tin | Không dùng Elasticsearch vì PostgreSQL đủ cho quy mô này và bớt một hệ thống phải vận hành |
| Ứng dụng web | React 19.2, TypeScript 5.9, TanStack Router và TanStack Query <!-- nguon: PB_REACT, PB_TS --> | Giao diện nhiều trạng thái: bản đồ, bộ lọc, danh sách đồng bộ với địa chỉ trang | Hiển thị phụ thuộc mã chạy ở trình duyệt |
| Bản đồ | Mapbox GL JS 3.31, Isochrone API (Mapbox, n.d.-a, n.d.-b); Leaflet 1.9 dự phòng <!-- nguon: PB_MAPBOX, PB_LEAFLET --> | Cung cấp vùng đi lại theo mạng đường, khối 3D, nhãn tiếng Việt | Đã thử Leaflet với bản đồ dạng ảnh: nhãn vẫn lẫn tiếng Anh, nên chỉ làm dự phòng; phụ thuộc dịch vụ ngoài |
| Dịch vụ học máy | Python 3.12, FastAPI 0.115, LightGBM 4.5, scikit-learn 1.5 <!-- nguon: PB_PYTHON, PB_FASTAPI, PB_LGBM, PB_SKLEARN --> | Dùng cùng một ngôn ngữ và cùng mã tạo đặc trưng cho huấn luyện và phục vụ | LightGBM đã so với ba mô hình nền (mục 4.4.1); thêm một ngôn ngữ phải bảo trì |
| Hiểu câu tìm kiếm | Groq API (Groq, n.d.) | Trả đầu ra theo lược đồ khai báo trước | Đã so ba mô hình trên cùng bộ câu (mục 4.2); phụ thuộc hạn mức bên thứ ba |
| Trợ lý giọng nói | Gemini Live API (Google, n.d.) | Nghe – nói trực tiếp tiếng Việt, gọi được hàm, có token tạm cho trình duyệt | Đã so với nền tảng trọn gói (Vapi, ElevenLabs) và cách tự ghép Web Speech API với Groq; phụ thuộc bên thứ ba |
| Thời gian thực, tác vụ nền | SignalR 8.0 (Microsoft, n.d.-b), Hangfire 1.8 <!-- nguon: PB_SIGNALR, PB_HANGFIRE --> | Báo lời mời, hàng đợi duyệt tức thời; lịch tác vụ lưu luôn trong PostgreSQL | Tác vụ nền dùng chung tài nguyên với API |
| Đóng gói, tích hợp liên tục | Docker (Docker Inc., n.d.), GitHub Actions (GitHub, n.d.) | Ba thành phần khác ngôn ngữ được dựng, kiểm tra theo cùng một cách | Phải duy trì ảnh và quy trình cho từng thành phần |
| Hạ tầng trong thiết kế triển khai | AWS (Amazon Web Services), Terraform từ 1.10 (HashiCorp, n.d.) <!-- nguon: PB_TERRAFORM --> | Hạ tầng viết thành mã, kiểm tra và dựng lại được | Gắn với một nhà cung cấp; đồ án trình bày thiết kế, mã và quy trình (mục 3.6.2, 4.9) |

*(Nguồn: Tác giả, 2026, phiên bản theo tệp khai báo phụ thuộc và cấu hình của dự án)*

### 1.4.2. Các lựa chọn then chốt

**PostgreSQL và PostGIS.** Câu hỏi đặc trưng của BigFortune luôn trộn hai loại điều kiện, chẳng hạn căn dưới một mức chi phí, cho nuôi thú cưng và nằm trong vùng đến được sau 15 phút. Nếu phần tìm kiếm nằm ở một hệ thống khác, ứng dụng phải giữ hai nơi đồng bộ mỗi khi tin đổi trạng thái. PostGIS bổ sung kiểu dữ liệu, phép toán và chỉ mục không gian ngay trong PostgreSQL (PostGIS Project Steering Committee & OSGeo, n.d.), còn PostgreSQL có sẵn tìm kiếm toàn văn (full-text search) (PostgreSQL Global Development Group, n.d.), nên một truy vấn trả lời được cả câu, và việc ghép nhu cầu với tin dùng lại được đúng truy vấn đó. Đổi lại, tìm từ khoá chỉ ở mức khớp từ và tải tìm kiếm dồn vào cơ sở dữ liệu chính.

**LightGBM và dịch vụ học máy bằng Python.** Dữ liệu định giá là dạng bảng, gồm hàng trăm nghìn tin, có cột địa danh với rất nhiều giá trị và nhiều ô trống do người đăng không khai. LightGBM là thuật toán cây tăng cường độ dốc (gradient boosting) được thiết kế cho dữ liệu lớn (Ke et al., 2017), nhận trực tiếp cột phân loại và ô trống nên không phải điền số liệu giả định. Nghiên cứu của Trần Thị Thanh Thảo (2026) trên tin rao bán tại Thành phố Hồ Chí Minh dùng XGBoost, một mô hình cùng họ; đồ án chưa so sánh trực tiếp hai thư viện này. Vì các thư viện trên thuộc hệ sinh thái Python, phần học máy được viết bằng Python và cung cấp qua FastAPI thay vì chuyển đổi mô hình để nhúng vào máy chủ .NET; hệ quả về kiến trúc của lựa chọn này ở mục 3.1.1.

## 1.5. TIỂU KẾT

Chương 1 đã xác định ba vấn đề của bài toán và, trong giới hạn các trang công khai đã xem của năm nền tảng, rút ra bốn khoảng trống về vị trí theo thời gian đi lại, chi phí và mốc giá, nhu cầu của người tìm nhà, công cụ diễn đạt và hình dung. BigFortune đáp lại bằng hai trụ cột cùng nhóm công cụ hỗ trợ quyết định; công nghệ được chọn theo yêu cầu truy vấn không gian và học máy trên dữ liệu bảng. Chương 2 chuyển hướng tiếp cận này thành yêu cầu cụ thể.
