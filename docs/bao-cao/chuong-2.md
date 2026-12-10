# CHƯƠNG 2. PHÂN TÍCH YÊU CẦU

Chương này chuyển bài toán ở Chương 1 thành các yêu cầu có mã định danh và mô hình phân tích hướng đối tượng (Larman, 2005), dùng ký pháp ngôn ngữ mô hình hoá thống nhất UML (Unified Modeling Language) phiên bản 2.5.1 (Object Management Group, 2017). Thiết kế thuộc Chương 3; các mô hình phụ trợ ở Phụ lục A, trong đó có bảng truy vết yêu cầu (mục A.4), lớp phân tích (mục A.5) và sơ đồ hoạt động (mục A.6).

## 2.1. NGHIỆP VỤ VÀ QUY TRÌNH ĐỀ XUẤT

BigFortune phục vụ người tìm nhà (thuê hoặc mua) và người đăng tin (chủ nhà, môi giới). Hiện nay (as-is), người tìm nhà lọc tin rao vặt theo tỉnh, quận, khoảng giá, tự ước lượng chi phí và đường đi rồi gọi người đăng; người đăng chờ được liên hệ. Đối chiếu khảo sát ở mục 1.2, quy trình có ba điểm nghẽn: tìm theo vị trí chủ yếu dựa vào đơn vị hành chính hoặc bản đồ, không thấy lựa chọn theo thời gian đi lại; danh sách tin cho thuê chỉ hiện giá thuê, không có tổng chi phí nên khó so sánh, và không thấy mốc giá tham khảo cho người mua ở các nền tảng trong nước; kết nối chủ yếu một chiều, nhu cầu của người tìm nhà thường không đến được người có nhà.

Quy trình đề xuất (to-be) ở Hình 2.1 gồm hai trụ cột và hoạt động kiểm duyệt, với bốn làn: Người tìm nhà, Người đăng tin, Hệ thống BigFortune, Quản trị viên.

![](hinh/so-do-2-1.png)

**Hình 2.1.** Quy trình nghiệp vụ đề xuất của BigFortune

Ở trụ cột tìm kiếm, bộ lọc có cấu trúc (khu vực, giá, chi phí cố định, bán kính hoặc vùng đi lại) và câu mô tả bằng lời hội tụ tại một bước truy vấn tin đã duyệt, vì câu mô tả được dịch thành chính bộ lọc đó; kết quả hiện trên bản đồ kèm so sánh, giá tham khảo và mô hình toà nhà 3D. Ở trụ cột kết nối hai chiều, người tìm nhà đăng nhu cầu ẩn danh; người đăng tin gửi lời mời, và chỉ khi người tìm nhận lời hệ thống mới tạo yêu cầu xem nhà, mở tên và số điện thoại. Tin được kiểm duyệt trước khi công khai. Tìm kiếm và ghép đôi dùng một định nghĩa "khớp" duy nhất: tin khớp nhu cầu khi và chỉ khi tin xuất hiện trong kết quả tìm kiếm với đúng bộ lọc đã lưu của nhu cầu; riêng vùng đi lại được lưu dưới dạng vòng tròn bao ngoài (mục 4.1).

## 2.2. YÊU CẦU

### 2.2.1. Phạm vi và tác nhân

Hệ thống gồm tìm kiếm, đăng tin, nhu cầu và ghép đôi, hỗ trợ quyết định, tài khoản và quản trị. Dịch vụ bên thứ ba chỉ được mô hình hoá qua giao diện trao đổi; thanh toán, đặt cọc, ký hợp đồng nằm ngoài nền tảng. Định giá chỉ cho tin bán, không có định giá thuê, vì dữ liệu là giá rao bán công khai, không phải giá giao dịch. Địa chỉ hỗ trợ cả đơn vị hành chính cũ và mới sau sắp xếp năm 2025.

Có năm vai người dùng: Khách (chưa đăng nhập: tìm kiếm, trợ lý, định giá, xem toà nhà 3D, đăng ký); Thành viên, vai trừu tượng của người đã đăng nhập, với hai chuyên biệt Người tìm nhà và Người đăng tin; Quản trị viên. Tác nhân Hệ thống hẹn giờ mang khuôn mẫu «hệ thống» khởi phát việc chạy theo lịch; các dịch vụ ngoài (bản đồ, mô hình ngôn ngữ, giọng nói, thư, định giá) là tác nhân «hệ thống» phụ.

### 2.2.2. Yêu cầu chức năng

Bảng 2.1 liệt kê các yêu cầu chức năng (functional requirement, FR) theo hai trụ cột rồi tới hỗ trợ quyết định và nền tảng.

**Bảng 2.1.** Yêu cầu chức năng

| Mã | Yêu cầu |
|---|---|
| FR-01 | Tìm tin đã duyệt theo bộ lọc (giao dịch, khu vực cũ và mới, giá, phòng ngủ, loại hình, tiện nghi, nội quy, ngày dọn vào); sắp xếp, phân trang |
| FR-02, FR-03 | Tìm trong bán kính quanh một điểm; tìm theo vùng đi lại được trong một khoảng thời gian (isochrone) |
| FR-04, FR-05 | Lọc theo trần chi phí cố định hàng tháng; lớp giá trên mét vuông, gom cụm tin trên bản đồ |
| FR-06, FR-07 | Tìm bằng câu tự nhiên: dịch thành bộ lọc, báo phần không hiểu, hiểu câu nối tiếp; mong muốn mềm chỉ dùng xếp hạng |
| FR-08 | Trò chuyện giọng nói với trợ lý KiGi: hỏi bù điều kiện, đọc số tin khớp, chuyển sang kết quả |
| FR-09 đến FR-11 | Xem chi tiết tin, tiện ích lân cận; so sánh tin; xem mô hình 3D toà nhà và căn trống |
| FR-12, FR-13 | Đăng tin bốn bước, lưu nháp, gửi duyệt; AI viết tiêu đề, mô tả |
| FR-14, FR-15 | Vòng đời tin (sửa, đẩy, đóng kèm lý do, mở lại, xoá nháp); quản lý toà nhà, căn, dựng 3D |
| FR-16, FR-17 | Lưu tin, lưu bộ lọc nhận thư tin mới; gửi và xử lý yêu cầu xem nhà |
| FR-18, FR-19 | Đăng nhu cầu kèm lời nhắn, có hạn, gia hạn, sửa, tắt; tự sàng lọc dấu hiệu lạm dụng |
| FR-20, FR-21 | Xem ẩn danh nhu cầu khớp tin (khớp đủ, gần khớp theo giá), mời kèm giá ưu đãi; nhận hoặc từ chối lời mời |
| FR-22, FR-23 | Báo vi phạm với lý do có cấu trúc; thông báo thời gian thực và qua thư |
| FR-24 đến FR-26 | Định giá tham khảo tin bán (giá, khoảng giá, độ tin cậy); gợi ý giá khi đăng; chỉ số giá khu vực |
| FR-27 | Thống kê hiệu quả tin: lượt xem, lượt lưu, số yêu cầu, so giá khu vực |
| FR-28, FR-29 | Đăng ký có xác thực thư, đăng nhập mật khẩu hoặc Google, làm mới phiên, đăng xuất mọi thiết bị; quản lý hồ sơ |
| FR-30, FR-31 | Kiểm duyệt tin (duyệt, yêu cầu sửa, từ chối có lý do, hàng loạt, hàng đợi thời gian thực); duyệt nhu cầu bị giữ lại |
| FR-32, FR-33 | Xử lý báo vi phạm; khoá, mở khoá tài khoản, cấp, thu quyền quản trị, gỡ, khôi phục tin |
| FR-34, FR-35 | Tổng quan quản trị; tác vụ định kỳ: đóng tin quá hạn, nhắc nhu cầu, thư tin mới, dọn dữ liệu |

### 2.2.3. Yêu cầu phi chức năng

Mỗi yêu cầu phi chức năng (non-functional requirement, NFR) trong Bảng 2.2 có tiêu chí kiểm chứng được: đo, kiểm tra mã hoặc cấu hình, hoặc một kiểm thử chạy ở Chương 5.

**Bảng 2.2.** Yêu cầu phi chức năng và tiêu chí đo

| Mã | Thuộc tính | Yêu cầu | Tiêu chí đo |
|---|---|---|---|
| NFR-01 | Hiệu năng | Tìm theo bán kính, vùng đi lại, lớp giá đủ nhanh khi kéo bản đồ | Độ trễ HTTP (giao thức truyền siêu văn bản) phân vị 95 dưới 1 giây, mỗi loại truy vấn đo ít nhất 50 lần |
| NFR-02 | Hiệu năng | Truy vấn vị trí không quét toàn bộ tin | Kế hoạch thực thi truy vấn bán kính, vùng đi lại dùng chỉ mục không gian |
| NFR-03 | Chống lạm dụng | Giới hạn tần suất thao tác tạo nội dung hoặc tốn tài nguyên; không giới hạn tìm, xem | Cấu hình `RateLimitingExtensions.cs` đủ các nhóm ở mục A.3 Phụ lục A; kiểm thử: vượt ngưỡng tạo tin nhận mã 429, tìm kiếm vẫn trả 200 |
| NFR-04 | Bảo mật | Token truy cập ngắn hạn; token làm mới xoay vòng, thu hồi được | `appsettings.json` (mục Jwt): truy cập 60 phút <!-- nguon: TOKEN_TRUY_CAP -->, làm mới 7 ngày <!-- nguon: TOKEN_LAM_MOI -->; kiểm thử: token làm mới đã xoay vòng bị từ chối |
| NFR-05 | Bảo mật | Phân quyền theo vai cho điểm cuối quản trị và người đăng tin | Kiểm tra mã: năm bộ điều khiển quản trị gắn ràng buộc vai; kiểm thử: chưa đăng nhập nhận 401, tài khoản thường nhận 403 |
| NFR-06 | Bảo mật | Khoá dịch vụ ngoài không xuống trình duyệt; giọng nói dùng token tạm | Phản hồi tạo phiên chỉ có token tạm; phiên tối đa 3 phút <!-- nguon: PHIEN_GIONG_NOI --> |
| NFR-07 | Riêng tư | Danh tính người tìm ẩn tới khi nhận lời; không lưu địa chỉ IP (Internet Protocol) thô | Danh sách nhu cầu khớp không chứa tên, thư, số điện thoại, mã người dùng; đọc mã lớp ghi lượt xem (ListingViewTracker) thấy chỉ lưu giá trị băm SHA-256, không có cột IP thô |
| NFR-08 | Chịu lỗi | Dịch vụ định giá ngừng không ảnh hưởng chức năng khác | Chờ tối đa 5 giây <!-- nguon: TO_DINH_GIA -->, ngắt mạch 30 giây <!-- nguon: CB_DINH_GIA --> sau lỗi kết nối, trả "chưa có giá tham khảo" |
| NFR-09 | Chịu lỗi | Trợ lý AI lỗi không làm treo giao diện | Chờ tối đa 20 giây <!-- nguon: TO_TRO_LY -->; khi lỗi đề nghị dùng bộ lọc thường |
| NFR-10 | Đúng đắn | Trợ lý AI không đưa ra tin do mô hình tự sinh | Kiểm tra mã: mô hình chỉ trả bộ lọc; đối chiếu bộ đánh giá 43 câu <!-- nguon: EVAL_TRO_LY_SO_CAU --> ở mục 4.2 |
| NFR-11 | Toàn vẹn | Quy tắc nghiệp vụ BR (business rule) mã BR-01 đúng khi hai yêu cầu gửi duyệt đồng thời | Chỉ mục duy nhất có lọc trên cặp tài sản và căn, phủ cả tin cho cả bất động sản (`ListingConfiguration.cs`); yêu cầu bị chặn nhận 409; kiểm thử gửi duyệt đồng thời |
| NFR-12 | Kiểm thử được | Quy tắc tách khỏi hạ tầng; kiểm thử tự động khi tích hợp | 100% ca kiểm thử tự động phía máy chủ, giao diện, dịch vụ định giá đạt |
| NFR-13 | Khả dụng | Lỗi có thông điệp tiếng Việt cụ thể; hàng đợi, thông báo cập nhật không tải lại | Kiểm thử: gửi duyệt tin thiếu ảnh thấy thông điệp rõ lỗi; duyệt ở một phiên quản trị thì phiên khác cập nhật ngay |

### 2.2.4. Quy tắc nghiệp vụ chính

Đồ án xác định 26 quy tắc nghiệp vụ. Bảng 2.3 trích các quy tắc chính; danh sách đầy đủ kèm truy vết mã nguồn ở mục A.3 Phụ lục A.

**Bảng 2.3.** Các quy tắc nghiệp vụ chính

| Mã | Quy tắc |
|---|---|
| BR-01 | Mỗi bất động sản chỉ một tin đang sống (Chờ duyệt, Đã duyệt), kiểm lúc gửi duyệt; mỗi căn chỉ một tin chưa đóng, kể cả bản nháp, chặn khi tạo |
| BR-03 | Sửa nội dung tin đã duyệt đưa tin về Chờ duyệt |
| BR-06 | Tin đã duyệt tự đóng sau 60 ngày <!-- nguon: BR_HAN_TIN --> hiển thị |
| BR-10 | Báo vi phạm được xác nhận: lừa đảo, rác, không phù hợp thì gỡ; đã cho thuê, bán thì đóng; sai thông tin thì yêu cầu sửa |
| BR-12 | Chỉ khôi phục tin do quản trị viên gỡ hoặc đóng theo báo vi phạm; tin bị gỡ khi đang chờ duyệt về Chờ duyệt, còn lại về Đã duyệt |
| BR-17 | Nhu cầu chờ duyệt khi lời nhắn có liên kết, liên lạc riêng, rao vặt, tài khoản chưa xác thực thư hoặc mở quá 3 nhu cầu trong 24 giờ <!-- nguon: BR_DANG_DAY, BR_CUA_SO_DANG_DAY -->; còn lại duyệt ngay |
| BR-20 | Tin khớp bộ lọc hoặc nhu cầu khi và chỉ khi thoả đúng điều kiện tìm kiếm công khai; chỉ xét tin đã duyệt |
| BR-24 | Lời mời chỉ trả lời một lần; danh tính người tìm chỉ mở khi họ nhận lời |
| BR-26 | Trợ lý AI chỉ sinh bộ lọc; điều kiện cứng loại tin, mong muốn mềm chỉ xếp hạng |

## 2.3. CA SỬ DỤNG

### 2.3.1. Sơ đồ ca sử dụng tổng quát

Hình 2.2 gồm 24 ca sử dụng (use case, UC) UC01 đến UC24 trong ranh giới hệ thống. Nhờ tổng quát hoá, các ca của Khách cũng là ca của mọi thành viên. Sơ đồ theo phân hệ, với «include» và «extend», ở mục A.1 Phụ lục A.

![](hinh/so-do-2-2.png)

**Hình 2.2.** Sơ đồ ca sử dụng tổng quát của BigFortune

### 2.3.2. Đặc tả các ca sử dụng trọng tâm

Bảng 2.4 (UC01), Bảng 2.5 (UC02, gồm luồng KiGi), Bảng 2.6 (UC07, UC17, UC09) và Bảng 2.7 (UC20) đặc tả bốn ca trọng tâm của hai trụ cột và kiểm duyệt; mười tám ca còn lại ở mục A.2 Phụ lục A.

**Bảng 2.4.** Đặc tả ca sử dụng UC01 Tìm kiếm trên bản đồ và theo vùng đi lại

| Mục | Nội dung |
|---|---|
| Tác nhân | Khách (và mọi thành viên); dịch vụ bản đồ |
| Tiền, hậu điều kiện | Không cần đăng nhập / Hiển thị đúng các tin đã duyệt thoả bộ lọc; bộ lọc phản ánh trong địa chỉ trang |
| Luồng chính | (1) Chọn giao dịch, khu vực, giá, điều kiện khác. (2) Chọn điểm và bán kính, hoặc phương tiện và số phút để lấy vùng đi lại từ dịch vụ bản đồ. (3) Hệ thống truy vấn tin đã duyệt thoả điều kiện trong bán kính hoặc vùng. (4) Trả danh sách phân trang, sắp theo khoảng cách. (5) Xem trên bản đồ, bật lớp giá, mở chi tiết, so sánh |
| Luồng thay thế | (2a) Dịch vụ bản đồ không trả vùng: tìm theo bán kính, khu vực. (3a) Vùng không hợp lệ: báo lỗi. (4a) Không có kết quả: gợi ý nới điều kiện |
| Truy vết | BR-20, BR-26; FR-01 đến FR-05, FR-09, FR-10 |

**Bảng 2.5.** Đặc tả ca sử dụng UC02 Tìm bằng ngôn ngữ tự nhiên

| Mục | Nội dung |
|---|---|
| Tác nhân | Khách (và mọi thành viên); LLM; dịch vụ giọng nói (luồng KiGi) |
| Tiền, hậu điều kiện | Chưa vượt giới hạn tần suất / Bộ lọc được áp lên trang tìm kiếm, kèm điều kiện đã hiểu và phần không hiểu |
| Luồng chính | (1) Gõ câu, ví dụ "phòng trọ dưới 5 triệu ở Bình Thạnh cho nuôi mèo". (2) Hệ thống gửi câu, danh sách khu vực hợp lệ và bộ lọc lần trước tới mô hình. (3) Kiểm tra, chuẩn hoá từng trường, bỏ điều kiện không hợp lệ. (4) Trả bộ lọc cứng, mong muốn mềm, điểm mốc, phần không hiểu. (5) Thực hiện UC01; mong muốn mềm chỉ xếp hạng. (6) Người dùng sửa từng điều kiện |
| Luồng thay thế | (1a) Câu quá ngắn: không gọi mô hình. (1b) KiGi: bấm micro, hệ thống mở phiên giọng nói có thời hạn; mỗi lượt nói chạy bước 2 đến 4 và đếm tin khớp, KiGi đọc số tin, hỏi bù điều kiện; người dùng chọn xem thì sang bước 5. (1c) Giọng nói tắt, vượt giới hạn hoặc hết phiên: dùng trợ lý gõ hoặc mở phiên mới. (2a) Mô hình lỗi, quá thời gian chờ: đề nghị bộ lọc thường |
| Truy vết | BR-20, BR-26; FR-06 đến FR-08 |

**Bảng 2.6.** Đặc tả ca sử dụng UC07, UC17 và UC09 Đăng nhu cầu, mời và phản hồi lời mời

| Mục | Nội dung |
|---|---|
| Tác nhân | Người tìm nhà (UC07, UC09), Người đăng tin (UC17) |
| Tiền, hậu điều kiện | Người tìm đã đăng nhập; tin đang hiển thị / Lời mời Đã nhận lời kèm yêu cầu xem nhà và danh tính được mở, hoặc Đã từ chối |
| Luồng chính | (1) Người tìm chọn điều kiện có khu vực, bật "Mở cho chủ nhà mời", viết lời nhắn. (2) Hệ thống sàng lọc lời nhắn, xác thực thư, số lần mở; không có dấu hiệu thì duyệt ngay, đặt hạn mở. (3) Người đăng tin mở nhu cầu khớp một tin; hệ thống kiểm từng nhu cầu bằng chính điều kiện tìm kiếm của nó, trả danh sách ẩn danh (khớp đủ, gần khớp theo giá). (4) Người đăng gửi lời mời, tuỳ chọn giá ưu đãi; hệ thống kiểm hạn mức, tạo lời mời Chờ trả lời, báo người tìm. (5) Người tìm nhận lời. (6) Hệ thống tạo yêu cầu xem nhà, ghi giá ưu đãi còn hiệu lực, báo chủ tin; chủ tin thấy tên, số điện thoại người tìm |
| Luồng thay thế | (1a) Không có khu vực: yêu cầu chọn. (2a) Có dấu hiệu hoặc từng bị từ chối: Chờ duyệt, tiếp tục ở UC21. (2b) Sửa lời nhắn: sàng lọc lại; gia hạn: hạn tính từ lúc bấm. (4a) Vượt hạn mức, mời trùng, tin không còn khớp, giá ưu đãi không thấp hơn giá đăng: từ chối. (5a) Từ chối: danh tính không mở. (5b) Lời mời quá hạn hoặc đã trả lời: từ chối thao tác |
| Truy vết | BR-14 đến BR-24; FR-18 đến FR-21 |

**Bảng 2.7.** Đặc tả ca sử dụng UC20 Kiểm duyệt tin

| Mục | Nội dung |
|---|---|
| Tác nhân | Quản trị viên |
| Tiền, hậu điều kiện | Có tin Chờ duyệt / Tin chuyển Đã duyệt, Cần chỉnh sửa hoặc Bị từ chối; sự kiện được ghi kèm vòng duyệt; người đăng được báo; hàng đợi mọi quản trị viên cập nhật |
| Luồng chính | (1) Mở hàng đợi. (2) Xem chi tiết tin và lịch sử các vòng trước. (3) Chọn duyệt. (4) Hệ thống kiểm tin vẫn Chờ duyệt, chuyển Đã duyệt, ghi sự kiện. (5) Báo người đăng kèm số nhu cầu đang khớp, cập nhật hàng đợi của quản trị viên khác |
| Luồng thay thế | (3a) Yêu cầu sửa hoặc từ chối: chọn lý do, lý do "Khác" bắt buộc ghi chú; người đăng sửa, gửi lại theo UC14. (3b) Xử lý hàng loạt. (4a) Tin đã được người khác xử lý: báo xung đột |
| Truy vết | BR-03, BR-09; FR-23, FR-30 |

## 2.4. MÔ HÌNH LỚP LĨNH VỰC

Hình 2.3 biểu diễn các khái niệm nghiệp vụ quanh tin đăng, chưa quan tâm tới cách hiện thực (Larman, 2005); phần người dùng, tài sản và căn ở mục A.7 Phụ lục A.

![](hinh/so-do-2-3.png)

**Hình 2.3.** Sơ đồ lớp lĩnh vực: tương tác quanh tin đăng

SavedSearch đóng hai vai: bộ lọc đã lưu khi bật nhận thư và nhu cầu khi mở cho chủ nhà; đây là cơ sở của định nghĩa "khớp" duy nhất. ListingInvitation khi được nhận lời tạo đúng một ListingInquiry, nối hai lối vào của quy trình xem nhà. DemandOpening ghi mỗi lần mở nhu cầu, phục vụ BR-17; ListingView ghi lượt xem bằng giá trị băm thay cho địa chỉ IP (NFR-07). Bất động sản (Asset) tách khỏi lần rao (Listing), nên BR-01 được phát biểu trên bất động sản và căn chứ không trên tin.

## 2.5. VÒNG ĐỜI TIN ĐĂNG

Hình 2.4 mô tả sáu trạng thái của tin đăng và sự kiện kích hoạt mỗi chuyển trạng thái.

![](hinh/so-do-2-4.png)

**Hình 2.4.** Sơ đồ trạng thái tin đăng

Sửa tin đã duyệt đưa về Chờ duyệt (BR-03) để không thể qua duyệt rồi thay nội dung; mở lại tin đã đóng về Bản nháp vì giá và ngày trống có thể đã cũ. Quản trị viên gỡ tin, hoặc khoá tài khoản, đưa tin Đã duyệt hay Chờ duyệt về Bị từ chối; khôi phục đưa tin về trạng thái trước lúc bị gỡ, nên tin đang chờ duyệt không lên trang công khai khi chưa ai duyệt (BR-12). Đẩy tin bị giới hạn 24 giờ <!-- nguon: BR_DAY_TIN --> một lần.

## 2.6. TIỂU KẾT

Chương 2 đã xác định ba điểm nghẽn, quy trình đề xuất theo hai trụ cột, 35 yêu cầu chức năng, 13 yêu cầu phi chức năng có tiêu chí kiểm chứng, 26 quy tắc nghiệp vụ, 24 ca sử dụng với bốn đặc tả trọng tâm, mô hình lớp lĩnh vực và vòng đời tin đăng. Nguyên tắc xuyên suốt là một định nghĩa "khớp" duy nhất dùng chung cho tìm kiếm, trợ lý AI, thư báo tin mới và ghép đôi; Chương 3 chuyển các mô hình này thành thiết kế.
