# PHỤ LỤC

## Phụ lục A. Bổ sung phân tích yêu cầu

Phụ lục này chứa các mô hình và bảng phân tích đã được rút khỏi Chương 2 để thân đồ án tập trung vào các yêu cầu và ca sử dụng chính, cùng bằng chứng khảo sát nền tảng của Chương 1 (mục A.8). Mã yêu cầu (FR), quy tắc (BR) và ca sử dụng (UC) dùng thống nhất với Chương 2.

### A.1. Sơ đồ ca sử dụng theo phân hệ

Hình A.1 gồm UC05 Đăng ký, đăng nhập, UC11 Quản lý hồ sơ cá nhân và UC12 Xem thông báo; đăng ký luôn kèm xác thực thư điện tử, đăng nhập được mở rộng bởi đăng nhập Google, đặt lại mật khẩu, làm mới phiên và đăng xuất mọi thiết bị.

![](hinh/pl-a-1.png)

**Hình A.1.** Sơ đồ ca sử dụng phân hệ Tài khoản

Ở Hình A.2, UC01 được mở rộng bởi lọc theo bản đồ và vùng đi lại, so sánh tin, xem tiện ích lân cận; UC02 «include» bước dịch câu thành bộ lọc và «include» chính UC01, KiGi mở rộng UC02; UC03 gồm ước tính giá và chỉ số giá, UC04 là xem toà nhà 3D.

![](hinh/pl-a-2.png)

**Hình A.2.** Sơ đồ ca sử dụng phân hệ Tìm kiếm và trợ lý AI

Hình A.3 có UC13 Đăng tin bốn bước, trong đó bước khai loại và vị trí «include» lưu nháp, gợi ý giá và AI viết tin là hai phần mở rộng; UC14 gồm sửa, đẩy, đóng kèm lý do, mở lại và xem lịch sử kiểm duyệt.

![](hinh/pl-a-3.png)

**Hình A.3.** Sơ đồ ca sử dụng phân hệ Đăng tin

Ở Hình A.4, UC07 «include» bước tự kiểm tra dấu hiệu nội dung rác, được mở rộng bởi sửa lời nhắn và gia hạn; UC17 «include» xem nhu cầu khớp ở dạng ẩn danh; quản trị viên tham gia qua UC21.

![](hinh/pl-a-4.png)

**Hình A.4.** Sơ đồ ca sử dụng phân hệ Nhu cầu và ghép đôi

Hình A.5 gom các tương tác quanh tin: UC06, UC08, UC10, UC15, UC16 và UC18.

![](hinh/pl-a-5.png)

**Hình A.5.** Sơ đồ ca sử dụng phân hệ Tương tác và toà nhà

Ở Hình A.6, UC20 Kiểm duyệt tin «include» xem chi tiết, lịch sử duyệt và ra quyết định có lý do, xử lý hàng loạt là phần mở rộng; UC22 có bốn kết cục mở rộng; UC23 gom thao tác quản lý người dùng và tin, UC24 là trang tổng quan.

![](hinh/pl-a-6.png)

**Hình A.6.** Sơ đồ ca sử dụng phân hệ Quản trị

### A.2. Đặc tả các ca sử dụng còn lại

Mục này đặc tả mười tám ca không được trình bày trong mục 2.3.2, theo cùng khuôn: tác nhân, mô tả, tiền điều kiện, hậu điều kiện, luồng chính, luồng thay thế hoặc ngoại lệ, quy tắc và yêu cầu liên quan.

Ca UC03 được đặc tả ở Bảng A.1.

**Bảng A.1.** Đặc tả ca sử dụng UC03 Định giá tham khảo, xem chỉ số giá

| Mục | Nội dung |
|---|---|
| Mã, tên | UC03 Định giá tham khảo, xem chỉ số giá |
| Tác nhân | Khách (và mọi thành viên); dịch vụ định giá |
| Mô tả | Nhập thông số bất động sản bán, nhận giá ước tính kèm khoảng giá, độ tin cậy, mặt bằng giá khu vực |
| Tiền điều kiện | Chưa vượt giới hạn tần suất định giá |
| Hậu điều kiện | Kết quả hiển thị; không lưu dữ liệu |
| Luồng chính | (1) Chọn tỉnh, quận, phường, loại hình, nhập diện tích, số phòng, đặc điểm khác. (2) Hệ thống kiểm dữ liệu vào. (3) Gửi yêu cầu tới dịch vụ định giá. (4) Nhận giá ước tính, khoảng thấp – cao, độ tin cậy, giá trên mét vuông, mặt bằng khu vực, cỡ mẫu. (5) Hiển thị kết quả kèm lưu ý giá tham khảo dựa trên giá rao bán |
| Luồng thay thế, ngoại lệ | (2a) Dữ liệu không hợp lệ: từ chối kèm thông báo. (3a) Dịch vụ không phản hồi: chờ tối đa 5 giây <!-- nguon: TO_DINH_GIA --> rồi trả "chưa có giá tham khảo"; nếu đang ngắt mạch sau lỗi kết nối thì trả ngay, không gọi dịch vụ; chức năng khác không bị ảnh hưởng. (1a) Xem chỉ số giá: chọn khu vực, hiển thị chuỗi chỉ số theo thời gian |
| Quy tắc liên quan | Ràng buộc phạm vi ở mục 2.2.1 |
| Yêu cầu liên quan | FR-24, FR-26 |

Ca UC04 được đặc tả ở Bảng A.2.

**Bảng A.2.** Đặc tả ca sử dụng UC04 Xem toà nhà 3D

| Mục | Nội dung |
|---|---|
| Mã, tên | UC04 Xem toà nhà 3D |
| Tác nhân | Khách (và mọi thành viên) |
| Mô tả | Xem mô hình ba chiều các toà nhà đã công bố trên bản đồ và các căn còn trống trong toà |
| Tiền điều kiện | Toà nhà có mặt bằng, số tầng và mô hình đã được công bố |
| Hậu điều kiện | Mô hình và danh sách căn trống được hiển thị |
| Luồng chính | (1) Người dùng mở bản đồ toà nhà hoặc trang chi tiết tin thuộc một toà. (2) Hệ thống trả các toà đã công bố trong khung nhìn kèm vài tin tiêu biểu. (3) Người dùng chọn toà, xem các tầng và căn còn trống. (4) Người dùng mở tin của một căn |
| Luồng thay thế, ngoại lệ | (2a) Toà bị quản trị viên ẩn mô hình hoặc chủ toà chưa công bố: không hiển thị |
| Quy tắc liên quan | BR-20 |
| Yêu cầu liên quan | FR-11 |

Ca UC05 được đặc tả ở Bảng A.3.

**Bảng A.3.** Đặc tả ca sử dụng UC05 Đăng ký, đăng nhập

| Mục | Nội dung |
|---|---|
| Mã, tên | UC05 Đăng ký, đăng nhập |
| Tác nhân | Khách; dịch vụ thư điện tử, đăng nhập Google |
| Mô tả | Tạo tài khoản có xác thực thư, đăng nhập và duy trì phiên |
| Tiền điều kiện | Chưa vượt giới hạn tần suất xác thực |
| Hậu điều kiện | Người dùng có cặp token truy cập và token làm mới; được chuyển tới trang theo vai |
| Luồng chính | (1) Khách nhập họ tên, thư điện tử, mật khẩu để đăng ký. (2) Hệ thống tạo tài khoản và gửi thư xác thực. (3) Người dùng mở liên kết xác thực. (4) Người dùng đăng nhập bằng thư điện tử và mật khẩu. (5) Hệ thống kiểm mật khẩu và trạng thái khoá, cấp cặp token |
| Luồng thay thế, ngoại lệ | (4a) Đăng nhập bằng Google. (4b) Quên mật khẩu: nhận thư đặt lại. (5a) Sai mật khẩu hoặc tài khoản bị khoá: từ chối kèm lý do. (5b) Token truy cập hết hạn: dùng token làm mới để lấy cặp mới, token cũ bị thu hồi. (5c) Đăng xuất khỏi mọi thiết bị: thu hồi mọi token làm mới |
| Quy tắc liên quan | — |
| Yêu cầu liên quan | FR-28 |

Ca UC06 được đặc tả ở Bảng A.4.

**Bảng A.4.** Đặc tả ca sử dụng UC06 Lưu tin, lưu bộ lọc

| Mục | Nội dung |
|---|---|
| Mã, tên | UC06 Lưu tin, lưu bộ lọc |
| Tác nhân | Người tìm nhà |
| Mô tả | Lưu tin quan tâm; lưu bộ lọc tìm kiếm và tuỳ chọn nhận thư báo tin mới khớp |
| Tiền điều kiện | Đã đăng nhập |
| Hậu điều kiện | Tin hoặc bộ lọc được lưu; bộ lọc bật nhận thư được tác vụ định kỳ xử lý |
| Luồng chính | (1) Người dùng bấm lưu trên một tin. (2) Hệ thống ghi tin đã lưu. (3) Trên trang tìm kiếm, người dùng lưu bộ lọc hiện tại, đặt tên, bật nhận thư. (4) Hệ thống lưu bộ lọc |
| Luồng thay thế, ngoại lệ | (3a) Đã đạt số bộ lọc tối đa: từ chối. (3b) Bỏ lưu tin, xoá bộ lọc, tắt nhận thư |
| Quy tắc liên quan | BR-14, BR-20 |
| Yêu cầu liên quan | FR-16 |

Ca UC08 được đặc tả ở Bảng A.5.

**Bảng A.5.** Đặc tả ca sử dụng UC08 Gửi yêu cầu xem nhà

| Mục | Nội dung |
|---|---|
| Mã, tên | UC08 Gửi yêu cầu xem nhà |
| Tác nhân | Người tìm nhà |
| Mô tả | Gửi yêu cầu xem một tin kèm lời nhắn và thời gian xem mong muốn |
| Tiền điều kiện | Đã đăng nhập; tin đang hiển thị; chưa vượt giới hạn tần suất liên hệ |
| Hậu điều kiện | Yêu cầu ở trạng thái Mới; chủ tin nhận thông báo kèm thông tin liên hệ của người gửi |
| Luồng chính | (1) Người dùng mở tin, bấm gửi yêu cầu. (2) Nhập lời nhắn, thời gian xem, tuỳ chọn đề xuất giá. (3) Hệ thống kiểm tra và tạo yêu cầu. (4) Thông báo chủ tin |
| Luồng thay thế, ngoại lệ | (3a) Đã có yêu cầu chưa xử lý xong cho tin này: từ chối. (3b) Tin của chính mình: từ chối |
| Quy tắc liên quan | BR-25 |
| Yêu cầu liên quan | FR-17 |

Ca UC10 được đặc tả ở Bảng A.6.

**Bảng A.6.** Đặc tả ca sử dụng UC10 Báo vi phạm

| Mục | Nội dung |
|---|---|
| Mã, tên | UC10 Báo vi phạm |
| Tác nhân | Người tìm nhà (mọi thành viên) |
| Mô tả | Báo một tin có dấu hiệu sai phạm để quản trị viên xử lý |
| Tiền điều kiện | Đã đăng nhập; chưa vượt giới hạn tần suất liên hệ |
| Hậu điều kiện | Báo cáo ở trạng thái Chờ xử lý trong hàng đợi quản trị |
| Luồng chính | (1) Người dùng bấm báo vi phạm trên tin. (2) Chọn lý do (tin rác, sai thông tin, đã cho thuê hoặc bán, lừa đảo, không phù hợp, khác), ghi chi tiết. (3) Hệ thống lưu báo cáo |
| Luồng thay thế, ngoại lệ | (3a) Tin của chính mình: từ chối, gợi ý dùng chức năng đóng tin. (3b) Đã có báo cáo chờ xử lý của cùng người cho tin: bỏ qua, coi như đã ghi nhận |
| Quy tắc liên quan | BR-11 |
| Yêu cầu liên quan | FR-22 |

Ca UC11 được đặc tả ở Bảng A.7.

**Bảng A.7.** Đặc tả ca sử dụng UC11 Quản lý hồ sơ cá nhân

| Mục | Nội dung |
|---|---|
| Mã, tên | UC11 Quản lý hồ sơ cá nhân |
| Tác nhân | Thành viên |
| Mô tả | Xem, sửa thông tin cá nhân và đổi mật khẩu |
| Tiền điều kiện | Đã đăng nhập |
| Hậu điều kiện | Hồ sơ được cập nhật |
| Luồng chính | (1) Mở trang hồ sơ. (2) Sửa họ tên, giới thiệu, số điện thoại. (3) Hệ thống lưu |
| Luồng thay thế, ngoại lệ | (2a) Đổi mật khẩu: nhập mật khẩu cũ và mới; sai mật khẩu cũ thì từ chối |
| Quy tắc liên quan | — |
| Yêu cầu liên quan | FR-29 |

Ca UC12 được đặc tả ở Bảng A.8.

**Bảng A.8.** Đặc tả ca sử dụng UC12 Xem thông báo

| Mục | Nội dung |
|---|---|
| Mã, tên | UC12 Xem thông báo |
| Tác nhân | Thành viên |
| Mô tả | Nhận và đọc thông báo về kiểm duyệt, lời mời, yêu cầu xem nhà, báo vi phạm |
| Tiền điều kiện | Đã đăng nhập |
| Hậu điều kiện | Thông báo được đánh dấu đã đọc |
| Luồng chính | (1) Hệ thống đẩy thông báo mới theo thời gian thực, cập nhật số chưa đọc. (2) Người dùng mở danh sách thông báo. (3) Chọn một thông báo để tới trang liên quan; thông báo được đánh dấu đã đọc |
| Luồng thay thế, ngoại lệ | (3a) Đánh dấu đọc tất cả |
| Quy tắc liên quan | — |
| Yêu cầu liên quan | FR-23 |

Ca UC13 được đặc tả ở Bảng A.9.

**Bảng A.9.** Đặc tả ca sử dụng UC13 Đăng tin

| Mục | Nội dung |
|---|---|
| Mã, tên | UC13 Đăng tin |
| Tác nhân | Người đăng tin; dịch vụ định giá, mô hình ngôn ngữ lớn |
| Mô tả | Khai báo tin theo bốn bước và gửi vào hàng đợi kiểm duyệt |
| Tiền điều kiện | Đăng nhập với vai người đăng tin; chưa vượt giới hạn tạo tin; khi gửi lại, tin đang ở Bản nháp, Cần chỉnh sửa hoặc Bị từ chối |
| Hậu điều kiện | Tin ở trạng thái Chờ duyệt; sự kiện "Đã gửi" được ghi vào lịch sử; hàng đợi quản trị được cập nhật |
| Luồng chính | (1) Chọn loại giao dịch, loại hình, địa chỉ, ghim vị trí, khai chính chủ hay môi giới; hệ thống tạo bản nháp. (2) Khai thông số, giá. (3) Tải ảnh, nhập tiêu đề, mô tả. (4) Khai chi phí, cọc, nội quy, xem trước. (5) Gửi duyệt. (6) Hệ thống kiểm trạng thái, số ảnh, độ dài mô tả, quy tắc một tin đang sống. (7) Tin chuyển Chờ duyệt; ghi lịch sử, báo quản trị viên |
| Luồng thay thế, ngoại lệ | (1a) Đăng cho một căn đã có tin chưa đóng, kể cả bản nháp: từ chối tạo, đề nghị mở tin đó ở Tin của tôi để sửa. (2a) Tin bán: lấy gợi ý giá; dịch vụ không phản hồi thì ẩn ô gợi ý. (3a) Chọn AI viết: sinh tiêu đề, mô tả từ thông số để chỉnh. (3b) Vượt số ảnh tối đa: từ chối ảnh. (6a) Thiếu ảnh hoặc mô tả ngắn: báo lỗi, tin giữ nguyên trạng thái (Bản nháp, Cần chỉnh sửa hoặc Bị từ chối). (6b) Bất động sản đã có tin đang sống: báo lỗi, đề nghị sửa tin cũ |
| Quy tắc liên quan | BR-01, BR-02, BR-08 |
| Yêu cầu liên quan | FR-12, FR-13, FR-25 |

Ca UC14 được đặc tả ở Bảng A.10.

**Bảng A.10.** Đặc tả ca sử dụng UC14 Quản lý vòng đời tin

| Mục | Nội dung |
|---|---|
| Mã, tên | UC14 Quản lý vòng đời tin |
| Tác nhân | Người đăng tin |
| Mô tả | Thao tác trên tin đã tồn tại: sửa, đẩy, đóng, mở lại, xoá nháp, xem lịch sử kiểm duyệt |
| Tiền điều kiện | Đã đăng nhập; là chủ tin |
| Hậu điều kiện | Trạng thái tin đổi đúng theo vòng đời tin đăng |
| Luồng chính | (1) Mở trang tin của tôi, chọn tin. (2) Chọn thao tác. (3) Hệ thống kiểm điều kiện trạng thái và áp thao tác |
| Luồng thay thế, ngoại lệ | (2a) Sửa tin đã duyệt: tin về Chờ duyệt. (2b) Đẩy tin chưa đủ thời gian chờ hoặc tin không hiển thị: từ chối, báo thời gian còn lại. (2c) Đóng tin: chọn một lý do được phép. (2d) Mở lại: tin về Bản nháp. (2e) Xoá: chỉ áp dụng cho bản nháp |
| Quy tắc liên quan | BR-03, BR-04, BR-05, BR-07 |
| Yêu cầu liên quan | FR-14 |

Ca UC15 được đặc tả ở Bảng A.11.

**Bảng A.11.** Đặc tả ca sử dụng UC15 Quản lý toà nhà, dựng 3D

| Mục | Nội dung |
|---|---|
| Mã, tên | UC15 Quản lý toà nhà, dựng 3D |
| Tác nhân | Người đăng tin |
| Mô tả | Khai báo toà nhà, các căn và dựng mô hình ba chiều từ mặt bằng |
| Tiền điều kiện | Đã đăng nhập với vai người đăng tin |
| Hậu điều kiện | Toà nhà và căn được lưu; mô hình được công bố hoặc ẩn theo lựa chọn |
| Luồng chính | (1) Tạo toà nhà với địa chỉ, vị trí. (2) Thêm các căn với tầng, diện tích, trạng thái. (3) Vẽ mặt bằng trên bản đồ, khai số tầng và chiều cao tầng. (4) Hệ thống kiểm tra mặt bằng và lưu mô hình. (5) Chủ toà công bố mô hình |
| Luồng thay thế, ngoại lệ | (4a) Mặt bằng không hợp lệ: từ chối. (2a) Căn đã có tin chưa đóng: không tạo thêm tin cho căn đó |
| Quy tắc liên quan | BR-01 |
| Yêu cầu liên quan | FR-15 |

Ca UC16 được đặc tả ở Bảng A.12.

**Bảng A.12.** Đặc tả ca sử dụng UC16 Xử lý yêu cầu xem nhà

| Mục | Nội dung |
|---|---|
| Mã, tên | UC16 Xử lý yêu cầu xem nhà |
| Tác nhân | Người đăng tin |
| Mô tả | Xem các yêu cầu nhận được và cập nhật trạng thái xử lý |
| Tiền điều kiện | Đã đăng nhập; có yêu cầu cho tin của mình |
| Hậu điều kiện | Trạng thái yêu cầu được cập nhật; người hỏi được thông báo khi trạng thái mới là Đã liên hệ, Đã xem hoặc Đã đóng |
| Luồng chính | (1) Mở danh sách yêu cầu nhận được. (2) Liên hệ người hỏi. (3) Cập nhật trạng thái Đã liên hệ, Đã xem hoặc Đã đóng. (4) Hệ thống thông báo người hỏi |
| Luồng thay thế, ngoại lệ | (3a) Đặt lại một trạng thái bất kỳ trong bốn trạng thái, không ràng buộc thứ tự; chuyển về Mới thì không gửi thông báo |
| Quy tắc liên quan | BR-25 |
| Yêu cầu liên quan | FR-17 |

Ca UC18 được đặc tả ở Bảng A.13.

**Bảng A.13.** Đặc tả ca sử dụng UC18 Xem hiệu quả tin

| Mục | Nội dung |
|---|---|
| Mã, tên | UC18 Xem hiệu quả tin |
| Tác nhân | Người đăng tin |
| Mô tả | Xem thống kê của từng tin và tổng hợp các tin của mình |
| Tiền điều kiện | Đã đăng nhập; có tin đã công khai |
| Hậu điều kiện | Thống kê được hiển thị |
| Luồng chính | (1) Mở trang thống kê. (2) Hệ thống tính lượt xem theo ngày, lượt lưu, số yêu cầu, so sánh giá với các tin cùng khu vực và gợi ý hoàn thiện tin. (3) Người dùng xem từng tin |
| Luồng thay thế, ngoại lệ | (2a) Khu vực quá ít tin để so sánh: không hiển thị phần so sánh giá |
| Quy tắc liên quan | — |
| Yêu cầu liên quan | FR-27 |

Ca UC19 được đặc tả ở Bảng A.14.

**Bảng A.14.** Đặc tả ca sử dụng UC19 Đóng tin hết hạn, báo tin mới khớp, nhắc nhu cầu

| Mục | Nội dung |
|---|---|
| Mã, tên | UC19 Đóng tin hết hạn, báo tin mới khớp, nhắc nhu cầu |
| Tác nhân | Hệ thống hẹn giờ |
| Mô tả | Các việc chạy theo lịch, không do người dùng khởi phát |
| Tiền điều kiện | Đến giờ theo lịch |
| Hậu điều kiện | Tin quá hạn được đóng; nhu cầu được nhắc hoặc tắt; người dùng nhận thư tin mới |
| Luồng chính | (1) Đóng các tin đã duyệt quá hạn hiển thị, ghi lý do. (2) Xử lý hạn nhu cầu: nhắc nhu cầu đã duyệt sắp hết hạn, tắt chế độ mở với nhu cầu đã hết hạn. (3) Với từng bộ lọc bật nhận thư, tìm tin mới kể từ lần kiểm trước; có tin thì gửi thư tóm tắt; cập nhật mốc kiểm. (4) Dọn ảnh đã xoá và phiên đăng nhập hết hạn theo lịch riêng |
| Luồng thay thế, ngoại lệ | (4a) Xoá ảnh lỗi: giữ lại để thử lần sau |
| Quy tắc liên quan | BR-06, BR-16, BR-20 |
| Yêu cầu liên quan | FR-16, FR-35 |

Ca UC21 được đặc tả ở Bảng A.15.

**Bảng A.15.** Đặc tả ca sử dụng UC21 Duyệt nhu cầu

| Mục | Nội dung |
|---|---|
| Mã, tên | UC21 Duyệt nhu cầu |
| Tác nhân | Quản trị viên |
| Mô tả | Xem các nhu cầu bị giữ lại cùng dấu hiệu và quyết định duyệt hoặc từ chối |
| Tiền điều kiện | Đăng nhập vai quản trị viên; có nhu cầu Chờ duyệt |
| Hậu điều kiện | Nhu cầu Đã duyệt (hạn mở tính lại từ lúc duyệt) hoặc Bị từ chối kèm lý do; người tìm được thông báo |
| Luồng chính | (1) Mở hàng đợi nhu cầu chờ duyệt. (2) Xem lời nhắn và các dấu hiệu. (3) Chọn duyệt. (4) Hệ thống chuyển Đã duyệt, đặt lại hạn, thông báo |
| Luồng thay thế, ngoại lệ | (3a) Từ chối kèm lý do. (3b) Duyệt hoặc từ chối hàng loạt |
| Quy tắc liên quan | BR-16, BR-17, BR-18 |
| Yêu cầu liên quan | FR-19, FR-31 |

Ca UC22 được đặc tả ở Bảng A.16.

**Bảng A.16.** Đặc tả ca sử dụng UC22 Xử lý báo vi phạm

| Mục | Nội dung |
|---|---|
| Mã, tên | UC22 Xử lý báo vi phạm |
| Tác nhân | Quản trị viên |
| Mô tả | Xem báo cáo cùng tin bị báo và kết luận |
| Tiền điều kiện | Đăng nhập vai quản trị viên; có báo cáo Chờ xử lý |
| Hậu điều kiện | Báo cáo Đã xử lý hoặc Bị bỏ qua; trạng thái tin đổi theo kết luận; chủ tin được thông báo |
| Luồng chính | (1) Mở hàng đợi báo cáo. (2) Xem báo cáo và tin. (3) Hệ thống đề xuất cách xử lý theo lý do báo. (4) Quản trị viên xác nhận: gỡ tin, trả về sửa hoặc đóng tin. (5) Hệ thống đổi trạng thái tin, ghi lịch sử kiểm duyệt, đánh dấu báo cáo Đã xử lý, thông báo chủ tin |
| Luồng thay thế, ngoại lệ | (4a) Kết luận không vi phạm: báo cáo Bị bỏ qua, tin giữ nguyên. (4b) Báo cáo đã được xử lý: từ chối thao tác |
| Quy tắc liên quan | BR-10 |
| Yêu cầu liên quan | FR-32 |

Ca UC23 được đặc tả ở Bảng A.17.

**Bảng A.17.** Đặc tả ca sử dụng UC23 Quản lý người dùng, tin

| Mục | Nội dung |
|---|---|
| Mã, tên | UC23 Quản lý người dùng, tin |
| Tác nhân | Quản trị viên |
| Mô tả | Khoá, mở khoá tài khoản; cấp, thu quyền quản trị; gỡ, khôi phục tin; ẩn, hiện mô hình 3D |
| Tiền điều kiện | Đăng nhập vai quản trị viên |
| Hậu điều kiện | Trạng thái tài khoản, quyền hoặc tin được cập nhật kèm lý do |
| Luồng chính | (1) Tìm người dùng hoặc tin. (2) Chọn thao tác và nhập lý do. (3) Hệ thống kiểm quy tắc và áp thao tác; khoá tài khoản thì gỡ các tin đang hiển thị hoặc chờ duyệt của người đó |
| Luồng thay thế, ngoại lệ | (3a) Tự khoá mình, khoá quản trị viên, thu quyền quản trị viên cuối cùng, cấp quyền cho người còn tin chưa đóng: từ chối. (3b) Mở khoá: khôi phục các tin bị gỡ theo khoá; tin bị gỡ khi đang chờ duyệt về Chờ duyệt. (3c) Khôi phục tin không do quản trị gỡ: từ chối |
| Quy tắc liên quan | BR-12, BR-13 |
| Yêu cầu liên quan | FR-33 |

Ca UC24 được đặc tả ở Bảng A.18.

**Bảng A.18.** Đặc tả ca sử dụng UC24 Xem tổng quan

| Mục | Nội dung |
|---|---|
| Mã, tên | UC24 Xem tổng quan |
| Tác nhân | Quản trị viên |
| Mô tả | Xem số liệu tổng hợp về tin, kiểm duyệt, nhu cầu và hiệu quả ghép đôi |
| Tiền điều kiện | Đăng nhập vai quản trị viên |
| Hậu điều kiện | Trang tổng quan được hiển thị |
| Luồng chính | (1) Mở trang tổng quan. (2) Hệ thống tổng hợp số tin theo trạng thái, hàng đợi kiểm duyệt, số nhu cầu đang mở, lời mời đã gửi, tỉ lệ nhận lời và kết quả đóng tin. (3) Quản trị viên chuyển tới hàng đợi cần xử lý |
| Luồng thay thế, ngoại lệ | (2a) Chưa có lời mời nào: các tỉ lệ hiển thị bằng không |
| Quy tắc liên quan | BR-05 |
| Yêu cầu liên quan | FR-34 |

### A.3. Danh sách quy tắc nghiệp vụ đầy đủ và truy vết tới mã nguồn

Bảng A.19 liệt kê đủ 26 quy tắc nghiệp vụ, trong đó các quy tắc chính được trích ở mục 2.2.4, kèm nơi hiện thực trong mã nguồn phía máy chủ để kiểm tra ở Chương 5. Tên lớp giữ nguyên như trong mã nguồn. Sau bảng là các ngưỡng giới hạn tần suất mà NFR-03 tham chiếu.

**Bảng A.19.** Quy tắc nghiệp vụ và nơi hiện thực

| Mã | Quy tắc | Nơi hiện thực |
|---|---|---|
| BR-01 | Mỗi bất động sản chỉ có một tin đang sống (Chờ duyệt, Đã duyệt), kiểm lúc gửi duyệt; bản nháp cho cả bất động sản không bị ràng buộc. Mỗi căn chỉ có một tin chưa đóng, kể cả bản nháp: tin thứ hai cho cùng căn bị chặn ngay khi tạo | `ListingService.SubmitAsync` (cả bất động sản); `ListingService` khi tạo tin cho căn; chỉ mục `UX_Listings_OneLivePerSlot` (`ListingConfiguration`, `NULLS NOT DISTINCT` nên phủ cả tin cho cả bất động sản) |
| BR-02 | Chỉ gửi duyệt tin Bản nháp, Cần chỉnh sửa hoặc Bị từ chối; cần ít nhất một ảnh và mô tả tối thiểu 30 ký tự <!-- nguon: BR_MO_TA_MIN --> | `ListingService.SubmitAsync` |
| BR-03 | Sửa nội dung tin đã duyệt đưa tin về Chờ duyệt | `ListingService` (cập nhật tin) |
| BR-04 | Mở lại tin đã đóng đưa về Bản nháp, xoá lý do đóng cũ; chỉ bản nháp được xoá hẳn | `ListingService.ReopenAsync`, `DeleteDraftAsync`; `ListingClosing` |
| BR-05 | Đóng tin luôn ghi lý do; người đăng chỉ chọn: có khách qua BigFortune, có khách qua kênh khác, thôi đăng; hết hạn và đóng theo báo vi phạm do hệ thống ghi | `ListingClosing.OwnerReasons` |
| BR-06 | Tin đã duyệt tự đóng sau 60 ngày <!-- nguon: BR_HAN_TIN --> hiển thị | `ListingExpiryJob` |
| BR-07 | Chỉ tin đang hiển thị được đẩy, tối đa 24 giờ <!-- nguon: BR_DAY_TIN --> một lần | `ListingService.BumpAsync` |
| BR-08 | Một tin có tối đa 20 ảnh <!-- nguon: BR_ANH_TOI_DA --> | `ListingService.MaxImagesPerListing` |
| BR-09 | Chỉ duyệt, từ chối tin đang Chờ duyệt; yêu cầu sửa với lý do "Khác" bắt buộc ghi chú | `AdminListingsController` |
| BR-10 | Báo vi phạm được xác nhận đổi trạng thái tin: lừa đảo, rác, không phù hợp thì gỡ; đã cho thuê, đã bán thì đóng; sai thông tin, khác thì yêu cầu sửa; quản trị viên chọn lại được | `ReportOutcomes` |
| BR-11 | Không báo vi phạm tin của mình; báo lại khi báo cáo cũ còn chờ thì bỏ qua | `ListingReportService` |
| BR-12 | Chỉ khôi phục tin do quản trị viên gỡ hoặc đóng theo báo vi phạm. Tin bị gỡ khi đang chờ duyệt, do quản trị viên gỡ hoặc do khoá tài khoản, được khôi phục về Chờ duyệt; tin bị gỡ khi đang Đã duyệt và tin đóng theo báo vi phạm được khôi phục về Đã duyệt | `AdminRules.CanRestore`, `AdminRules.StatusAfterRestore`; `AdminManagementService` (gỡ tin, khoá, khôi phục) |
| BR-13 | Không tự khoá mình, không khoá quản trị viên; luôn còn ít nhất một quản trị viên; quản trị viên không có tin chưa đóng | `AdminRules.CannotLock`, `CannotChangeAdmin` |
| BR-14 | Mỗi người lưu tối đa 20 bộ lọc <!-- nguon: BR_BO_LOC_TOI_DA -->, kể cả bộ lọc đang là nhu cầu | `SavedSearchService.MaxPerUser` |
| BR-15 | Nhu cầu chỉ được mở khi có khu vực (tỉnh, thành hoặc vòng bán kính) | `DemandExpiry.HasArea` |
| BR-16 | Nhu cầu mở 30 ngày, nhắc một lần khi còn 3 ngày <!-- nguon: BR_HAN_NHU_CAU, BR_NHAC_NHU_CAU -->; hết hạn chỉ tắt chế độ mở; gia hạn tính từ lúc bấm | `DemandExpiry` |
| BR-17 | Nhu cầu chờ duyệt khi lời nhắn có liên kết, số điện thoại, thư điện tử, kênh liên lạc riêng, nội dung rao vặt, tài khoản chưa xác thực thư, hoặc mở quá 3 nhu cầu trong 24 giờ <!-- nguon: BR_DANG_DAY, BR_CUA_SO_DANG_DAY -->; không dấu hiệu thì duyệt ngay | `DemandScreening.Screen`, `Decide` |
| BR-18 | Nhu cầu từng bị từ chối khi gửi lại luôn chờ duyệt; sửa lời nhắn đổi nội dung thì sàng lọc lại | `DemandScreening.Decide`, `NeedsRescreen` |
| BR-19 | Chỉ nhu cầu đã duyệt, còn hạn mới hiện cho người đăng tin | `DemandExpiry.OpenAt` |
| BR-20 | Tin khớp bộ lọc hoặc nhu cầu khi và chỉ khi thoả đúng điều kiện tìm kiếm công khai; chỉ xét tin đã duyệt | `ListingSearchFilter` |
| BR-21 | Gần khớp theo giá chỉ nới trần giá và trần tổng chi phí thêm 10% <!-- nguon: BR_GAN_KHOP -->, điều kiện khác phải khớp đủ | `NearMatch` |
| BR-22 | Lời mời hết hạn sau 14 ngày <!-- nguon: BR_HAN_LOI_MOI --> (suy ra khi đọc); mỗi người đăng gửi tối đa 30 lời mời <!-- nguon: BR_LOI_MOI_NGAY --> trong 24 giờ gần nhất; không mời lại cùng nhu cầu cho cùng tin, không mời nhu cầu của mình | `MatchmakingService` |
| BR-23 | Giá ưu đãi phải dương và thấp hơn giá đang đăng; khi nhận lời chỉ ghi vào yêu cầu xem nhà nếu vẫn thấp hơn giá hiện tại | `InvitationOffer` |
| BR-24 | Lời mời chỉ trả lời một lần; danh tính người tìm chỉ mở khi họ nhận lời | `MatchmakingService` |
| BR-25 | Mỗi người một yêu cầu xem nhà đang mở cho mỗi tin; không tự gửi cho tin của mình | `MarketplaceEngagementService` |
| BR-26 | Trợ lý AI chỉ sinh bộ lọc; điều kiện cứng loại tin, mong muốn mềm chỉ dùng xếp hạng | `SoftPreferences` |

Ngưỡng giới hạn tần suất của NFR-03 áp theo người dùng khi đã đăng nhập, theo địa chỉ IP khi chưa: tạo tin 10 lần/10 phút <!-- nguon: RL_DANG_TIN -->; gửi yêu cầu xem nhà và báo vi phạm 20 lần/10 phút <!-- nguon: RL_LIEN_HE -->; đăng ký, đăng nhập, quên mật khẩu 10 lần/5 phút <!-- nguon: RL_XAC_THUC -->; định giá 15 lần/10 phút <!-- nguon: RL_DINH_GIA -->; trợ lý AI mặc định 20 câu/10 phút <!-- nguon: RL_TRO_LY -->; tạo phiên giọng nói mặc định 5 phiên/10 phút <!-- nguon: RL_GIONG_NOI -->.

### A.4. Bảng truy vết yêu cầu chức năng sang ca sử dụng

Bảng A.20 ánh xạ mỗi yêu cầu chức năng sang ca sử dụng hiện thực nó; mọi yêu cầu có ít nhất một ca. Bảng là cột đầu của ma trận truy vết dùng ở Chương 5.

**Bảng A.20.** Truy vết yêu cầu chức năng sang ca sử dụng

| Yêu cầu | Ca sử dụng | Yêu cầu | Ca sử dụng |
|---|---|---|---|
| FR-01 đến FR-05 | UC01 | FR-21 | UC09 |
| FR-06, FR-07 | UC02 | FR-22 | UC10 |
| FR-08 | UC02 (luồng KiGi) | FR-23 | UC12; phát sinh trong UC09, UC17, UC20 |
| FR-09, FR-10 | UC01 | FR-24 | UC03 |
| FR-11 | UC04 | FR-25 | UC13 |
| FR-12, FR-13 | UC13 | FR-26 | UC03 |
| FR-14 | UC14 | FR-27 | UC18 |
| FR-15 | UC15 | FR-28 | UC05 |
| FR-16 | UC06, UC19 | FR-29 | UC11 |
| FR-17 | UC08, UC16 | FR-30 | UC20 |
| FR-18 | UC07 | FR-31 | UC21 |
| FR-19 | UC07, UC21 | FR-32 | UC22 |
| FR-20 | UC17 | FR-33 | UC23 |
| | | FR-34 | UC24 |
| | | FR-35 | UC19 |

### A.5. Mô hình phân tích Boundary – Control – Entity

Mô hình Boundary – Control – Entity chia trách nhiệm của một nhóm ca sử dụng cho lớp biên (giao tiếp với tác nhân, hệ thống ngoài), lớp điều khiển (viết tắt ĐK, điều phối ca và chứa quy tắc) và lớp thực thể (dữ liệu sống lâu) (Larman, 2005). Tác nhân chỉ nói với lớp biên, lớp biên chỉ gọi lớp điều khiển, chỉ lớp điều khiển chạm tới lớp thực thể.

Hình A.7 áp dụng cho nhóm đăng tin và kiểm duyệt (UC13, UC14, UC20): ĐK thông báo được dùng chung bởi đăng tin và kiểm duyệt, hệ thống ngoài chỉ được chạm tới qua lớp biên riêng.

![](hinh/pl-a-7.png)

**Hình A.7.** Lớp phân tích nhóm Đăng tin và kiểm duyệt

Hình A.8 áp dụng cho nhóm nhu cầu và ghép đôi (UC07, UC09, UC17, UC21): ĐK sàng lọc nội dung rác là lớp điều khiển riêng, nên cùng quy tắc BR-17, BR-18 được dùng khi đăng mới, sửa lời nhắn và gia hạn.

![](hinh/pl-a-8.png)

**Hình A.8.** Lớp phân tích nhóm Nhu cầu và ghép đôi

### A.6. Sơ đồ hoạt động

Các sơ đồ hoạt động chi tiết hoá những luồng nhiều bước của quy trình đề xuất ở mục 2.1.

Hình A.9 là luồng đăng tin với ba làn Người đăng tin, Hệ thống, Quản trị viên; với tin cho cả bất động sản, BR-01 được kiểm lúc gửi duyệt, còn tin thứ hai cho cùng một căn bị chặn ngay khi tạo.

![](hinh/pl-a-9.png)

**Hình A.9.** Sơ đồ hoạt động đăng tin

Hình A.10 là luồng đăng nhu cầu và sàng lọc: điểm rẽ nhánh "có dấu hiệu hoặc từng bị từ chối" quyết định nhu cầu được duyệt ngay hay chờ quản trị viên, nhu cầu bị từ chối khi gửi lại luôn quay về chờ duyệt (BR-18).

![](hinh/pl-a-10.png)

**Hình A.10.** Sơ đồ hoạt động đăng nhu cầu và sàng lọc

Hình A.11 là luồng xử lý báo vi phạm: hệ thống chặn tự báo và báo trùng (BR-11), quản trị viên kết luận theo bốn nhánh của BR-10.

![](hinh/pl-a-11.png)

**Hình A.11.** Sơ đồ hoạt động xử lý báo vi phạm

Hình A.12 là luồng của Hệ thống hẹn giờ: đóng tin quá hạn, xử lý hạn nhu cầu, gửi thư tin mới bằng đúng điều kiện tìm kiếm công khai (BR-20), dọn ảnh và phiên hết hạn.

![](hinh/pl-a-12.png)

**Hình A.12.** Sơ đồ hoạt động tác vụ định kỳ

### A.7. Sơ đồ trạng thái khác và lớp lĩnh vực bổ sung

Hình A.13 gồm bốn máy trạng thái: yêu cầu xem nhà (chủ tin đặt trạng thái tự do, người hỏi được báo khi sang Đã liên hệ, Đã xem hoặc Đã đóng), lời mời (Hết hạn là trạng thái suy ra khi đọc, không lưu), báo vi phạm và duyệt nhu cầu.

![](hinh/pl-a-13.png)

**Hình A.13.** Sơ đồ trạng thái yêu cầu xem nhà, lời mời, báo vi phạm và duyệt nhu cầu

Hình A.14 là phần lớp lĩnh vực về người dùng, tài sản và tin đăng: tài sản (Asset) tách khỏi tin đăng (Listing), một tin rao cả tài sản hoặc một căn (AssetUnit); Address và ListingTerms là đối tượng giá trị (value object), trong đó phí dịch vụ, gửi xe và internet cộng thành chi phí cố định hàng tháng.

![](hinh/pl-a-14.png)

**Hình A.14.** Sơ đồ lớp lĩnh vực: người dùng, tài sản và tin đăng

### A.8. Bằng chứng khảo sát các nền tảng bất động sản

Khảo sát ở mục 1.2 thực hiện ngày 03/12/2026, không đăng nhập, không gửi biểu mẫu. <!-- nguon: KS_NGAY --> Bảng A.21 liệt kê các trang đã xem; Bảng A.22 ghi bằng chứng cho từng ô của bảng so sánh ở Chương 1. "Không thấy" chỉ đúng với các trang này.

**Bảng A.21.** Các trang đã xem khi khảo sát nền tảng

| Nền tảng | Trang đã xem | Ghi chú |
|---|---|---|
| batdongsan.com.vn | `https://batdongsan.com.vn/`; `https://batdongsan.com.vn/nha-dat-cho-thue-tp-hcm` | Lượt đầu bằng trình duyệt tự động bị chặn (mã 403); xem lại bằng phiên trình duyệt thông thường |
| nhatot.com | `https://www.nhatot.com/thue-bat-dong-san-tp-ho-chi-minh` | Như trên |
| alonhadat.com.vn | `https://alonhadat.com.vn/`; `https://alonhadat.com.vn/nha-dat/can-ban.html`; `https://alonhadat.com.vn/nha-dat/cho-thue.html` | Không mở trang chi tiết tin |
| zillow.com | `https://www.zillow.com/homes/for_rent/` | Lượt đầu bị chặn, xem lại như trên; trang không hiện tin nào cho khu vực mặc định; trang mô tả Zestimate vẫn bị chặn |
| rightmove.co.uk | `https://www.rightmove.co.uk/`; `https://www.rightmove.co.uk/property-to-rent.html`; `https://www.rightmove.co.uk/property-to-rent/find.html` (kết quả thuê tại London) | Không thao tác bộ lọc, không mở tin |

**Bảng A.22.** Bằng chứng quan sát theo tiêu chí

| Tiêu chí | batdongsan.com.vn | nhatot.com | alonhadat.com.vn | zillow.com | rightmove.co.uk |
|---|---|---|---|---|---|
| 1. Lọc đa tiêu chí | Nút "Lọc"; "Loại nhà đất", "Khoảng giá", "Diện tích" | Nút "Lọc"; "Loại hình BĐS", "Giá thuê", "Đăng bởi", quận/huyện | Ô loại tin, loại nhà đất, địa bàn tới đường/phố, hướng, diện tích, giá | "Price", "Beds & baths", "Filters" | "Filters", giá, số phòng ngủ |
| 2. Tìm trên bản đồ | Mục "Bản đồ", "Xem bản đồ" | Không thấy mục bản đồ | Không thấy nút, liên kết bản đồ | Bản đồ có nút phóng to, thu nhỏ | Nút "Map view" |
| 3. Vùng hoặc thời gian di chuyển | Không thấy | Không thấy; lọc theo đơn vị hành chính | Không thấy; lọc theo đơn vị hành chính | Nút "Draw", chưa thao tác; không thấy thời gian di chuyển | Không thấy |
| 4. Định giá tự động | Không thấy | Không thấy | Không thấy | Liên kết "About Zestimates", chưa xác nhận | "Instant online valuation", dành cho chủ nhà |
| 5. Trợ lý AI, hội thoại | Không thấy | Chỉ có trò chuyện với người đăng | Không thấy | Không thấy | Thẻ "AI Search", chưa mở |
| 6. Đăng nhu cầu | Chỉ có "Nhận email tin mới" | Chỉ có "Lưu tìm kiếm" | Loại tin "Cần mua", "Cần thuê"; chưa mở trang đăng tin | Chỉ có "Save search" | Chỉ có lưu tìm kiếm, tạo cảnh báo |
| 7. Tổng chi phí thuê | Danh sách chỉ có giá thuê, diện tích | Danh sách chỉ có giá thuê | Danh sách chỉ có giá thuê, diện tích | Không quan sát được ở mức tin | Giá theo tháng hoặc tuần; hướng dẫn chi phí là bài viết riêng |
| 8. Toà nhà 3D | Không thấy | Không thấy | Không thấy | Không quan sát được ở mức tin | Biểu tượng "Property has virtual tour", chưa xác định loại |

*(Nguồn: Tác giả khảo sát, 2026)*

## Phụ lục B. Sơ đồ tuần tự và sơ đồ lớp thiết kế bổ sung

Phụ lục này chứa các sơ đồ thiết kế được rút khỏi Chương 3 để thân đồ án chỉ giữ các luồng và nhóm lớp tiêu biểu. Tên lớp, đường dẫn API và mã trạng thái HTTP trong sơ đồ đã đối chiếu với mã nguồn hiện tại.

### B.1. Sơ đồ tuần tự bổ sung

Hình B.1 mô tả trợ lý giọng nói KiGi: máy chủ chỉ cấp token tạm dùng một lần, trình duyệt nói chuyện trực tiếp với Gemini Live qua WebSocket, và khi Gemini gọi hàm cập nhật nhu cầu, trình duyệt dùng lại đúng đường dịch câu thành bộ lọc của trợ lý gõ.

![](hinh/pl-b-1.png)

**Hình B.1.** Sơ đồ tuần tự trợ lý giọng nói KiGi

Hình B.2 mô tả đăng nhập và làm mới phiên: lỗi đăng nhập trả 400 hoặc 409 kèm ProblemDetails; khi làm mới, `AuthService` thu hồi token cũ, lưu token mới, và nếu phát hiện token đã thu hồi bị dùng lại thì thu hồi mọi token của người dùng.

![](hinh/pl-b-2.png)

**Hình B.2.** Sơ đồ tuần tự đăng nhập và làm mới phiên

Hình B.3 mô tả đăng nhu cầu và duyệt nhu cầu: nhu cầu có dấu hiệu nội dung rác được giữ lại chờ quản trị viên xử lý, chỉ nhu cầu đã duyệt mới hiện cho chủ nhà.

![](hinh/pl-b-3.png)

**Hình B.3.** Sơ đồ tuần tự đăng và duyệt nhu cầu

Hình B.4 mô tả đăng tin trực tiếp: tạo bản nháp, cập nhật các bước của biểu mẫu, rồi tải từng ảnh qua `IFileStorageService` lên Cloudinary trước khi gửi duyệt.

![](hinh/pl-b-4.png)

**Hình B.4.** Sơ đồ tuần tự đăng tin và tải ảnh

Hình B.5 mô tả yêu cầu xem nhà: `PropertyInquiryController` tạo yêu cầu, chủ tin được báo qua `INotificationSender`, mỗi lần chủ tin đổi trạng thái thì người hỏi nhận thông báo tương ứng.

![](hinh/pl-b-5.png)

**Hình B.5.** Sơ đồ tuần tự yêu cầu xem nhà

Hình B.6 mô tả xử lý báo vi phạm: `ReportOutcomes` ánh xạ lý do báo cáo sang hành động mặc định, quản trị viên có thể chọn hành động khác, mọi kết quả đều ghi sự kiện kiểm duyệt và báo cho chủ tin.

![](hinh/pl-b-6.png)

**Hình B.6.** Sơ đồ tuần tự xử lý báo vi phạm

Hình B.7 mô tả tác vụ báo tin mới định kỳ: `SavedSearchAlertJob` dùng cùng truy vấn khớp với trang tìm kiếm để tìm tin mới cho từng bộ lọc bật thư.

![](hinh/pl-b-7.png)

**Hình B.7.** Sơ đồ tuần tự báo tin mới định kỳ

Hình B.8 mô tả dựng mô hình toà nhà ba chiều: người đăng tin vẽ mặt bằng trên bản đồ, máy chủ kiểm tra đa giác rồi lưu, khách xem khối nhà dựng bằng Mapbox GL.

![](hinh/pl-b-8.png)

**Hình B.8.** Sơ đồ tuần tự dựng mô hình toà nhà ba chiều

### B.2. Sơ đồ lớp thiết kế bổ sung

Hình B.9 là nhóm lớp trợ lý AI, xoay quanh `SearchAssistantService` và `GroqChatClient`.

![](hinh/pl-b-9.png)

**Hình B.9.** Sơ đồ lớp thiết kế nhóm trợ lý AI

Hình B.10 là nhóm lớp nhu cầu và ghép đôi, xoay quanh `SavedSearchService` và `MatchmakingService`.

![](hinh/pl-b-10.png)

**Hình B.10.** Sơ đồ lớp thiết kế nhóm nhu cầu và ghép đôi

Hình B.11 là nhóm lớp xác thực, trong đó `TokenService` chỉ tạo token còn `AuthService` lưu và xoay vòng token làm mới.

![](hinh/pl-b-11.png)

**Hình B.11.** Sơ đồ lớp thiết kế nhóm xác thực

Hình B.12 là nhóm lớp tương tác và báo vi phạm: ba bộ điều khiển lưu tin, yêu cầu xem nhà dùng chung `IMarketplaceEngagementService`.

![](hinh/pl-b-12.png)

**Hình B.12.** Sơ đồ lớp thiết kế nhóm tương tác và báo vi phạm

Hình B.13 là nhóm lớp quản trị và tác vụ nền, gồm các tác vụ định kỳ đăng ký với Hangfire.

![](hinh/pl-b-13.png)

**Hình B.13.** Sơ đồ lớp thiết kế nhóm quản trị và tác vụ nền

Hình B.14 là nhóm lớp toà nhà ba chiều và thống kê tin cho người đăng.

![](hinh/pl-b-14.png)

**Hình B.14.** Sơ đồ lớp thiết kế nhóm toà nhà ba chiều và thống kê

### B.3. Mô hình dữ liệu khái niệm và lược đồ quan hệ

Hình B.15 là mô hình khái niệm theo ký pháp Chen rút gọn, chỉ gồm thực thể nghiệp vụ và mối kết hợp với bản số, chưa có khoá và kiểu dữ liệu.

![](hinh/pl-b-15.png)

**Hình B.15.** Mô hình dữ liệu khái niệm

Bảng B.1 là lược đồ quan hệ chuyển từ mô hình khái niệm, ghi khoá chính, khoá ngoại và thuộc tính của từng quan hệ.

**Bảng B.1.** Lược đồ quan hệ

![](hinh/pl-b-bang-1.png)

### B.4. Sơ đồ trang của ứng dụng web

Hình B.16 là sơ đồ trang của ứng dụng web, nhóm các tuyến theo không gian làm việc người tìm nhà, người đăng tin, quản trị và tài khoản.

![](hinh/pl-b-16.png)

**Hình B.16.** Sơ đồ trang của ứng dụng web

## Phụ lục C. Từ điển dữ liệu

Phụ lục này mô tả từng cột của các bảng nghiệp vụ: kiểu dữ liệu PostgreSQL, cho phép rỗng, ràng buộc và ý nghĩa; giá trị liệt kê ghi theo mã số lưu trong cơ sở dữ liệu. Các cột chuẩn của ASP.NET Identity được lược bớt; bảng `DataProtectionKeys` chỉ lưu khoá mã hoá của nền tảng nên không mô tả.

Bảng C.1 gồm các bảng người dùng và nhu cầu: `AspNetUsers`, `RefreshTokens`, `Notifications`, `SavedSearches`, `DemandOpenings`.

**Bảng C.1.** Từ điển dữ liệu nhóm người dùng và nhu cầu

![](hinh/pl-c-1.png)

Bảng C.2 gồm các bảng tài sản và tin đăng: `Assets`, `AssetUnits`, `Listings`; các cột `Address_*` và `Terms_*` là đối tượng giá trị nhúng.

**Bảng C.2.** Từ điển dữ liệu nhóm tài sản và tin đăng

![](hinh/pl-c-2.png)

Bảng C.3 gồm các bảng tương tác: `ListingImages`, `SavedListings`, `ListingInquiries`, `ListingInvitations`.

**Bảng C.3.** Từ điển dữ liệu nhóm tương tác

![](hinh/pl-c-3.png)

Bảng C.4 gồm các bảng kiểm duyệt và vận hành: `ListingReports`, `ListingModerationEvents`, `ListingViews`, `FileDeletionQueueItems`.

**Bảng C.4.** Từ điển dữ liệu nhóm kiểm duyệt và vận hành

![](hinh/pl-c-4.png)

## Phụ lục D. Bổ sung hiện thực

Phụ lục này bổ sung cho Chương 4: ảnh giao diện và biểu đồ sổ tay không đưa vào thân bài, cùng hướng dẫn cài đặt và chạy hệ thống.

### D.1. Ảnh giao diện bổ sung

Ảnh chụp ngày 03/12/2026 bằng trình duyệt điều khiển tự động, khổ 1440×900, với dữ liệu trình diễn hoặc dữ liệu mô phỏng; thông tin liên hệ của người dùng thử nghiệm được che. Hình D.1 là trang chủ với ô trợ lý AI và nút nói với KiGi.

![](hinh/gd-01-trang-chu.png)

**Hình D.1.** Trang chủ BigFortune

Hình D.2 là danh sách tin và bản đồ chia đôi với bảng bộ lọc đang mở (FR-01).

![](hinh/gd-02-tim-kiem-bo-loc.png)

**Hình D.2.** Tìm kiếm với bảng bộ lọc

Hình D.3 là tìm quanh một vị trí trong bán kính 3 km, khoảng cách ghi trên từng tin (FR-02).

![](hinh/gd-03-ban-do-ban-kinh.png)

**Hình D.3.** Tìm kiếm theo bán kính trên bản đồ

Hình D.4 là lớp giá thuê mỗi m² theo ô lưới với năm mức màu (FR-05).

![](hinh/gd-05-lop-gia-m2.png)

**Hình D.4.** Lớp giá mỗi m² theo ô lưới

Hình D.5 là câu mô tả gõ vào ô trợ lý AI trước khi gửi (FR-06).

![](hinh/gd-06-tro-ly-ai-go-cau.png)

**Hình D.5.** Nhập câu mô tả nhu cầu cho trợ lý AI

Hình D.6 là KiGi đã kết nối và chờ người dùng nói; trình duyệt kiểm thử dùng micro giả nên không có giọng nói thật (FR-08).

![](hinh/gd-07-kigi.png)

**Hình D.6.** Trợ lý giọng nói KiGi sau khi kết nối

Hình D.7 là bảng so sánh ba tin theo giá, tổng chi phí tháng, giá mỗi m² và diện tích (FR-10).

![](hinh/gd-08-so-sanh.png)

**Hình D.7.** So sánh tin đăng

Hình D.8 là mục chi phí và điều kiện thuê trong trang chi tiết tin, có tổng chi phí cố định mỗi tháng (FR-04).

![](hinh/gd-09-chi-tiet-tong-chi-phi.png)

**Hình D.8.** Tổng chi phí cố định trong trang chi tiết tin

Hình D.9 là biểu mẫu đăng nhu cầu tìm nhà, chưa gửi (FR-18).

![](hinh/gd-12-dang-nhu-cau.png)

**Hình D.9.** Biểu mẫu đăng nhu cầu tìm nhà

Hình D.10 là trang định giá với khoảng giá ước tính, độ tin cậy và mặt bằng quận (FR-24).

![](hinh/gd-14-dinh-gia.png)

**Hình D.10.** Trang định giá

Hình D.11 và Hình D.12 là trang chỉ số giá theo tuần toàn quốc và bảng so sánh các quận (FR-26).

![](hinh/gd-15-chi-so-gia.png)

**Hình D.11.** Chỉ số giá theo tuần toàn quốc

![](hinh/gd-15b-chi-so-gia-so-sanh-quan.png)

**Hình D.12.** So sánh các quận theo mức thay đổi chỉ số giá

Hình D.13 là trang yêu cầu xem nhà của chủ nhà (FR-17), Hình D.14 là trang quản lý toà nhà của chủ nhà (FR-15), đều với dữ liệu mô phỏng.

![](hinh/gd-18-yeu-cau-xem-nha.png)

**Hình D.13.** Yêu cầu xem nhà phía chủ nhà

![](hinh/gd-20-quan-ly-toa-nha.png)

**Hình D.14.** Quản lý toà nhà của chủ nhà

Hình D.15 là mục vị trí trong trang chi tiết tin: vùng đi bộ 15 phút, các nhóm tiện ích lân cận và thẻ toà nhà 3D (FR-09, FR-11). Hình D.16 là hàng đợi kiểm duyệt tin của quản trị viên, tên người đăng được che (FR-30).

![](hinh/gd-10-chi-tiet-tien-ich-xung-quanh.png)

**Hình D.15.** Tiện ích xung quanh và thẻ toà nhà 3D trong trang chi tiết tin

![](hinh/gd-16-kiem-duyet.png)

**Hình D.16.** Hàng đợi kiểm duyệt tin đăng

### D.2. Biểu đồ sổ tay thực nghiệm bổ sung

Các biểu đồ trích nguyên trạng từ hai sổ tay `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb` và `02_chi_so_gia_hedonic.ipynb`, là kết quả của **lần chạy Colab đã lưu**. Lần chạy này khác lần huấn luyện mô hình đang phục vụ (`avm.report.json`) nên số liệu lệch nhẹ: tập kiểm tra 95.640 mẫu so với 95.532 mẫu, <!-- nguon: NB01_TEST, AVM_TEST --> MdAPE 17,5% so với 17,44%, <!-- nguon: NB01_MDAPE, AVM_MDAPE --> độ phủ nhóm tin cậy thấp 72,8% so với 75,2%. <!-- nguon: NB01_COVER_THAP, AVM_COVER_THAP --> Số liệu trong thân bài lấy theo `avm.report.json`. Trên nhãn biểu đồ và giao diện, "giá thật" là giá rao bán trong dữ liệu, không phải giá giao dịch.

Hình D.17 khảo sát dữ liệu: phân bố log giá lệch phải, số tin theo tuần giảm mạnh trong tháng 9 và tỷ lệ ô trống của các trường.

![](hinh/nb01-1.png)

**Hình D.17.** Phân bố giá, số tin theo tuần và tỷ lệ ô trống (sổ tay 01)

Hình D.18 là đường học của LightGBM trên tập kiểm định: lần chạy này dừng ở 2.999 vòng với MdAPE 17,5%, đường học vẫn đi xuống ở cuối. <!-- nguon: NB01_LGBM_VONG, NB01_MDAPE -->

![](hinh/nb01-2.png)

**Hình D.18.** Đường học của LightGBM trên tập kiểm định (sổ tay 01)

Hình D.19 cho thấy MdAPE của LightGBM giảm theo số cây và vượt mô hình nền Ridge từ khoảng vài chục cây.

![](hinh/nb01-3.png)

**Hình D.19.** MdAPE trên tập kiểm tra theo số cây của LightGBM (sổ tay 01)

Hình D.20 so giá dự đoán với giá rao trên một mẫu tập kiểm tra; Hình D.21 là mức đóng góp gain của các đặc trưng.

![](hinh/nb01-4.png)

**Hình D.20.** Giá dự đoán so với giá rao trên mẫu tập kiểm tra (sổ tay 01)

![](hinh/nb01-5.png)

**Hình D.21.** Mức đóng góp của đặc trưng theo gain (sổ tay 01)

Hình D.22 là độ phủ khoảng giá 80% trước và sau hiệu chỉnh theo mức tin cậy.

![](hinh/nb01-6.png)

**Hình D.22.** Độ phủ khoảng giá trước và sau hiệu chỉnh (sổ tay 01)

Hình D.23 minh hoạ nhiễu cơ cấu: trung vị thô bám theo chỉ số chỉ phản ánh cơ cấu tin, còn tỷ lệ tin từ Hà Nội và TP.HCM đổi theo tuần. Hình D.24 là chỉ số hedonic của một số quận.

![](hinh/nb02-1.png)

**Hình D.23.** Trung vị thô theo cơ cấu tin đăng và tỷ lệ tin theo thành phố (sổ tay 02)

![](hinh/nb02-3.png)

**Hình D.24.** Chỉ số giá hedonic của một số quận (sổ tay 02)

### D.3. Hướng dẫn cài đặt và chạy

Hướng dẫn tóm tắt từ `ml-service/README.md` và `deploy/README.md`; mọi khoá và mật khẩu đặt qua biến môi trường hoặc kho bí mật, không ghi trong mã nguồn. Bảng D.1 liệt kê các bước chạy trên máy phát triển.

**Bảng D.1.** Các bước chạy hệ thống trên máy phát triển

| Bước | Thư mục | Lệnh hoặc thao tác |
|---|---|---|
| Tạo môi trường Python 3.12 | `ml-service` | `py -3.12 -m venv .venv`, rồi `pip install -r requirements.txt` |
| Chuẩn bị dữ liệu | `ml-service` | `python -m training.prepare_data --shards 3` |
| Huấn luyện và hiệu chỉnh khoảng | `ml-service` | `python -m training.train`, rồi `python -m training.calibrate_interval` |
| Dựng chỉ số giá | `ml-service` | `python -m training.build_index` |
| Chạy dịch vụ định giá | `ml-service` | `python -m uvicorn app.main:app --port 8000` |
| Chạy máy chủ API | `kgs-api/kgs-api` | Khai báo chuỗi kết nối PostgreSQL/PostGIS và khoá dịch vụ ngoài bằng user-secrets, rồi `dotnet run` |
| Chạy giao diện web | `quanly-tai-san` | `npm install`, rồi `npm run dev` |
| Chạy kiểm thử | gốc kho mã | `dotnet test kgs-api/kgs-api.sln`; `pytest -q` trong `ml-service`; `npm run build` trong `quanly-tai-san` |

Để chạy bằng container, `deploy/docker-compose.prod.yml` ghép ba dịch vụ web, api, ml; thư mục mô hình được gắn chỉ đọc vào dịch vụ ml, bí mật truyền qua biến môi trường.

Quy trình dựng hạ tầng AWS theo mã (mục 4.9) gồm các bước theo thứ tự: (1) chạy `terraform apply` trong `deploy/terraform/bootstrap` để tạo vùng DNS, chứng chỉ, kho ảnh, bucket và vai trò OIDC; (2) uỷ quyền tên miền con tới máy chủ tên của vùng DNS vừa tạo; (3) ghi các bí mật của ứng dụng vào Parameter Store dưới dạng chuỗi mã hoá; (4) đồng bộ thư mục mô hình lên bucket; (5) khai báo vai trò triển khai và các biến trong GitHub; (6) chạy quy trình Deploy một lần để dựng và đẩy ảnh; (7) chạy `terraform apply` trong `deploy/terraform/app` để tạo mạng, ALB, ASG, RDS. Phần `app` có thể xoá bằng `terraform destroy` khi không dùng; phần `bootstrap` được giữ lại.

## Phụ lục E. Kết quả kiểm thử chi tiết

Phụ lục này bổ sung cho Chương 5: bảng ca kiểm thử chức năng đầy đủ, kết quả kiểm thử phi chức năng bổ sung, ma trận truy vết yêu cầu chức năng và bộ câu đánh giá trợ lý AI. Mọi ca chạy trên cơ sở dữ liệu đánh giá `bigfortune_eval` chứa dữ liệu mô phỏng; bằng chứng gốc nằm trong `docs/bao-cao/so-lieu/`.

### E.1. Ca kiểm thử chức năng theo ca sử dụng

Bảng E.1 liệt kê 20 ca chạy ngày 03/12/2026 và lần chạy lại TC-07 ngày 10/12/2026; cột Bước và Kết quả thực tế được rút gọn từ `kiem-thu-chuc-nang.md`, nơi ghi đủ tiền điều kiện, thân phản hồi và thứ tự chạy thực tế. <!-- nguon: KTCN_TONG -->

**Bảng E.1.** Ca kiểm thử chức năng

| Mã | UC/FR | Bước chính | Kết quả mong đợi | Kết quả thực tế | Kết quả |
|---|---|---|---|---|---|
| TC-01 | UC01, FR-01, FR-02 | Tìm tin thuê bán kính 1.000 m quanh một điểm (API); giao diện `/tin-dang` | 200, mọi tin trang 1 trong bán kính, sắp theo khoảng cách | 200, 875 kết quả, tin xa nhất trang 1 cách 242 m, sắp tăng dần; giao diện hiện danh sách | Đạt |
| TC-02 | UC01, FR-03 | Tìm theo đa giác `within` dựng tay; thêm vòng tròn bao 300 m | 200, mọi tin trong đa giác; thêm vòng tròn không làm tăng số tin | 200, 1.300 kết quả, 0 tin ngoài đa giác; kèm vòng tròn 101 kết quả | Đạt |
| TC-03 | UC02, FR-06 | Trợ lý dịch "phòng trọ dưới 4 triệu ở Bình Thạnh cho nuôi mèo", tìm bằng bộ lọc trả về | Bộ lọc đúng; tìm ra ít nhất 1 tin | Bộ lọc đúng; 0 tin vì dữ liệu mô phỏng không có tin dưới ngưỡng (lỗi thiết kế ca) | Không đạt |
| TC-04 | UC02, FR-06 | Như TC-03 với ngưỡng 5 triệu | Bộ lọc đúng; tìm ra ít nhất 1 tin | Bộ lọc đúng; 90 kết quả | Đạt |
| TC-05 | UC02, FR-06 | Gửi câu 1 ký tự | 400, không gọi mô hình | 400, lỗi kiểm tra trường `Message` | Đạt |
| TC-06 | UC02, FR-08 | Hỏi trạng thái và xin phiên KiGi | `enabled`=true; 200 kèm token tạm | 200; phản hồi chỉ gồm token, thời hạn, mô hình | Đạt |
| TC-07 (lần 1) | UC05, FR-28 | Đăng ký 3 tài khoản khi SMTP bị chặn; đăng nhập | 200 kèm token; đăng nhập được | Đăng ký trả 500 dù tài khoản đã lưu; đăng nhập 200 | Không đạt |
| TC-07 (lần 2) | UC05, FR-28 | Chạy lại ngày 10/12/2026 sau PR #82, SMTP vẫn bị chặn | 200 kèm token; đăng nhập được | Đăng ký 200 kèm token; đăng nhập 200 | Đạt |
| TC-08 | UC13, FR-12 | Tạo bản nháp; gửi duyệt khi chưa có ảnh; tải ảnh rồi gửi duyệt | Nháp không công khai; 400 khi thiếu ảnh; sau đó Chờ duyệt | Như mong đợi; thông điệp "Cần ít nhất 1 ảnh trước khi gửi duyệt." | Đạt |
| TC-09 | UC20, FR-30 | Quản trị viên duyệt tin Chờ duyệt | Đã duyệt; chi tiết và tìm kiếm công khai thấy tin | Như mong đợi | Đạt |
| TC-10 | UC20, FR-30 | Duyệt lại tin đã duyệt | 409, trạng thái không đổi | 409 "Tin đăng đang ở trạng thái Approved, không thể duyệt." | Đạt |
| TC-11 | UC20, FR-30 | Yêu cầu sửa với lý do "Khác" không ghi chú; yêu cầu sửa hợp lệ; chủ tin gửi lại | 400; rồi Cần chỉnh sửa, gửi lại về Chờ duyệt, lịch sử đủ các lượt | Như mong đợi | Đạt |
| TC-12 | UC07, UC21, FR-18, FR-19, FR-31 | Đăng nhu cầu sạch; đăng nhu cầu có số điện thoại, quản trị viên từ chối | Nhu cầu sạch duyệt ngay; nhu cầu có liên hệ chờ duyệt, ẩn với chủ nhà, sau đó bị từ chối kèm lý do | Như mong đợi; giao diện `/nhu-cau` hiện đúng hai trạng thái | Đạt |
| TC-13 | UC17, FR-20 | Chủ tin xem nhu cầu khớp | Có nhu cầu với bí danh, không lộ danh tính | Bí danh "Người tìm #…", không có thông tin nhận dạng | Đạt |
| TC-14 | UC17, FR-20 | Chủ tin mời người tìm | Lời mời Chờ trả lời trong hộp thư người tìm | Như mong đợi | Đạt |
| TC-15 | UC09, FR-21 | Người tìm nhận lời | Đã nhận lời; chủ nhà nhận yêu cầu xem nhà kèm liên hệ | Như mong đợi; giao diện hiện "Đã nhận lời" | Đạt |
| TC-16 | UC09, FR-21 | Trả lời cùng lời mời lần hai | 409, trạng thái giữ Đã nhận lời | 409 "Bạn đã trả lời lời mời này rồi." | Đạt |
| TC-17 | UC09, FR-21 | Trả lời lời mời đã quá hạn | Báo hết hạn; 409; không tạo yêu cầu xem nhà | Như mong đợi; giao diện hiện "Đã hết hạn" | Đạt |
| TC-18 | UC08, UC16, FR-17 | Gửi, xử lý yêu cầu xem nhà; gửi trùng; tự gửi cho tin của mình | 200 và cập nhật trạng thái; gửi trùng 409; tự gửi 400 | Như mong đợi | Đạt |
| TC-19 | UC10, UC22, FR-22, FR-32 | Báo vi phạm, báo lại; chủ tin tự báo tin của mình | 204 hai lần, quản trị viên thấy đúng 1 báo cáo; tự báo 400 | Như mong đợi | Đạt |
| TC-20 | UC03, FR-24 | Định giá căn hộ Quận 7 trên giao diện và API; diện tích 0 | Giá kèm khoảng thấp – cao và mức tin cậy; diện tích 0 bị từ chối 400 | Có giá, khoảng và độ tin cậy "trung bình"; diện tích 0 trả 400 | Đạt |

*(Nguồn: `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md`, `kiem-thu-nfr.json`)*

### E.2. Kết quả kiểm thử phi chức năng bổ sung

Bảng E.2 là kết quả hai lần chạy `docs/bao-cao/tools/kiem_thu_nfr.py` ngày 10/12/2026: lần 1 từ 21:37 đến 21:38 trên commit `431a1fd`, lần 2 lúc 22:22 trên commit `751d59e`, sau khi hợp nhất PR #87. Kết quả mỗi ca được so với mong đợi viết trước khi chạy, trừ NFR-11a ở lần 1 và NFR-11c là ca thăm dò, chỉ "ghi nhận kết quả thật" rồi đối chiếu với BR-01. Lần 1 có 8 trên 10 ca đạt; <!-- nguon: NFR_CA_DAT, NFR_CA_TONG --> lần 2 đạt cả 10 ca. <!-- nguon: NFR2_CA_DAT --> Với NFR-11a, lần 2 đòi một yêu cầu 200, yêu cầu còn lại 409. Với NFR-11b, lần 2 đòi yêu cầu bị chặn nhận 409 thay vì chỉ cần khác 200. Trước lần 2, ba tin trùng do NFR-11a lần 1 tạo ra được đóng để chỉ mục mới áp dụng được (`so-lieu/kiem-thu-nfr.md`). <!-- nguon: NFR2_DONG_TIN -->

**Bảng E.2.** Kết quả kiểm thử phi chức năng bổ sung

| Mã | Thao tác | Mong đợi | Lần 1 | KQ 1 | Lần 2 | KQ 2 |
|---|---|---|---|---|---|---|
| NFR-03 | Một người dùng tạo 11 tin liên tiếp, rồi tìm kiếm có và không có token | 10 lần đầu 200; lần 11 nhận 429 kèm `Retry-After`; tìm kiếm 200 | 10 lần 200, lần 11 nhận 429 "Bạn thao tác quá nhanh…", không có `Retry-After`; tìm kiếm 200 cả hai | Không đạt | Lần 11 nhận 429 kèm `Retry-After` 100 giây; tìm kiếm 200 <!-- nguon: NFR2_RETRY_AFTER --> | Đạt |
| NFR-04a | Làm mới bằng token R0 (nhận R1), dùng lại R0, rồi dùng R1 | Lần đầu 200 với token mới; dùng lại R0 bị từ chối; R1 bị thu hồi theo | 200; 400 "Phiên đăng nhập không hợp lệ…"; 400 | Đạt | Như lần 1 | Đạt |
| NFR-04b | Đăng nhập (R2), đăng xuất mọi thiết bị, làm mới bằng R2 | Làm mới bị từ chối | Đăng xuất 204; làm mới 400; token truy cập cũ vẫn đọc được hồ sơ (200) tới khi hết hạn | Đạt | Như lần 1 | Đạt |
| NFR-05 | GET một điểm cuối của mỗi bộ điều khiển quản trị: không token, tài khoản thường, quản trị viên | 401, 403, 200 | Cả năm điểm cuối: 401, 403, 200 | Đạt | Như lần 1 | Đạt |
| NFR-08 | Dịch vụ định giá nhận kết nối nhưng không trả lời; định giá hai lần; tìm kiếm | 503 trong khoảng thời gian chờ; tìm kiếm 200 | 503 sau 5.088,1 ms; 503 sau 26,6 ms (ngắt mạch); tìm kiếm 200 <!-- nguon: NFR08_LAN1, NFR08_LAN2 --> | Đạt | 503 sau 5.056,3 ms; 503 sau 3,0 ms; tìm kiếm 200 <!-- nguon: NFR2_08_LAN1, NFR2_08_LAN2 --> | Đạt |
| NFR-11a | Cả bất động sản: hai bản nháp cùng địa chỉ gửi duyệt đồng thời, 4 lần | Lần 1 (thăm dò): ghi nhận kết quả thật; lần 2: một 200, một 409 | Hai tin cùng Chờ duyệt ở 3/4 lần; một lần còn lại 409 <!-- nguon: NFR11A_VI_PHAM --> | Không đạt | 200 và 409 ở cả 4 lần; không lần nào có hai tin sống <!-- nguon: NFR2_11A_VI_PHAM --> | Đạt |
| NFR-11b | Tin cho căn: hai bản nháp cùng căn (bản thứ hai chuyển về căn bằng SQL) gửi duyệt đồng thời, 4 lần | Một thành công, một bị chặn (lần 2: 409); đúng một tin sống | Luôn đúng một tin sống; yêu cầu bị chặn trả 500 ở 3/4 lần, 409 ở lần còn lại <!-- nguon: NFR11B_500 --> | Đạt | 200 và 409 ở cả 4 lần; luôn đúng một tin sống, không có 500 | Đạt |
| NFR-11c | Thăm dò: hai yêu cầu tạo tin đồng thời cho cùng một căn | Ghi nhận kết quả thật | 200 và 409; căn có một tin chưa đóng | Đạt | 200 và 409 | Đạt |
| NFR-13a | Gửi duyệt bản nháp chưa có ảnh | 400 với thông điệp tiếng Việt rõ lỗi | 400 "Cần ít nhất 1 ảnh trước khi gửi duyệt." | Đạt | Như lần 1 | Đạt |
| NFR-13b | Hai kết nối SignalR (phiên quản trị 2, chủ tin); chủ tin gửi duyệt, phiên quản trị 1 duyệt | Phiên 2 nhận `admin-queue` khi gửi duyệt và khi duyệt; chủ tin nhận `notification` | Nhận sau 22,0 ms; sau 2.132,5 ms; chủ tin sau 82,0 ms <!-- nguon: NFR13_GUI, NFR13_AD, NFR13_CHU --> | Đạt | Sau 26,9 ms; sau 2.119,1 ms; chủ tin sau 59,7 ms <!-- nguon: NFR2_13_GUI, NFR2_13_AD, NFR2_13_CHU --> | Đạt |

*(Nguồn: `docs/bao-cao/so-lieu/kiem-thu-nfr.md`, `kiem-thu-nfr.json`)*

Ca NFR-11c chỉ là một lần thăm dò mỗi lần chạy nên không chứng minh bước kiểm tra lúc tạo tin luôn an toàn khi đồng thời; dù vậy, sau PR #87 chỉ mục duy nhất vẫn chặn ở bước gửi duyệt. Ở NFR-13b, yêu cầu duyệt mất khoảng 2,1 giây vì bước gửi thư tới máy chủ thư bị chặn của môi trường đánh giá, và sự kiện hàng đợi chỉ phát sau khi yêu cầu kết thúc.

### E.3. Ma trận truy vết yêu cầu chức năng

Bảng E.3 nối mỗi yêu cầu chức năng ở mục 2.2.2 với ca sử dụng (mục A.4 Phụ lục A), thành phần thiết kế ở Chương 3 hoặc Chương 4, tệp mã chính và ca kiểm thử. Đường dẫn máy chủ tính từ `kgs-api/kgs-api/`, giao diện từ `quanly-tai-san/src/`; tên lớp kiểm thử máy chủ bỏ hậu tố `Tests`. Trạng thái: "Đã kiểm thử" khi các ca liệt kê, tự động hoặc chức năng, phủ phần chính của yêu cầu; "Một phần" khi còn hành vi nêu trong yêu cầu chưa có ca kiểm; "Chỉ kiểm tra mã" khi chưa có ca kiểm thử. Kết quả: 12 yêu cầu đã kiểm thử, 20 một phần, 3 chỉ kiểm tra mã. <!-- nguon: TRUY_DA_KIEM, TRUY_MOT_PHAN, TRUY_CHI_MA -->

**Bảng E.3.** Ma trận truy vết yêu cầu chức năng

| FR | UC | Thành phần thiết kế | Tệp mã chính | Ca kiểm thử | Trạng thái |
|---|---|---|---|---|---|
| FR-01 | UC01 | Bộ lọc dùng chung `ListingSearchFilter` (4.1) | `Domain/Rules/ListingSearchFilter.cs`, `Services/ListingRetrievalService.cs` | Retrieval, AdministrativeNames, AdministrativeUnits2025, OccupantsFilter, Has3DFilter; TC-01, TC-04 (khu vực, giá, loại hình, vật nuôi); lọc phòng ngủ, tiện nghi, ngày dọn vào và phân trang chưa kiểm | Một phần |
| FR-02 | UC01 | `ListingSearchFilter`, `ST_DWithin`, chỉ mục GiST (3.4.2) | `Domain/Rules/ListingSearchFilter.cs` | TC-01; đo NFR-01, NFR-02 | Đã kiểm thử |
| FR-03 | UC01 | `TravelArea`, `ST_Intersects` (4.1) | `Domain/Rules/TravelArea.cs` | TravelArea; TC-02 (đa giác dựng tay); đo NFR-01; bước giao diện lấy vùng từ Mapbox chưa kiểm | Một phần |
| FR-04 | UC01 | Trần tổng chi phí trong `ListingSearchFilter` | `Domain/Rules/ListingSearchFilter.cs` | NearMatch (nới trần tổng chi phí); điều kiện lọc chỉ kiểm tra mã | Một phần |
| FR-05 | UC01 | Lớp giá theo ô lưới `PriceGrid` | `Domain/Rules/PriceGrid.cs` | PriceGrid (giá mỗi m², gom tin theo ô); đo NFR-01 | Đã kiểm thử |
| FR-06 | UC02 | `SearchAssistantService` (3.2.1) | `Services/Assistant/SearchAssistantService.cs` | SearchAssistant; TC-03 đến TC-05; bộ 43 câu (có câu nối tiếp và phần không hiểu) | Đã kiểm thử |
| FR-07 | UC02 | `SoftPreferences`, xếp hạng `Relevance` | `Domain/Rules/SoftPreferences.cs` | SearchAssistant; bộ 43 câu (mong muốn mềm) | Đã kiểm thử |
| FR-08 | UC02 (KiGi) | `VoiceSessionService`, Gemini Live (3.5.1) | `Services/Voice/VoiceSessionService.cs`, `lib/voice/` | VoiceSession; `kigiTools`, `handoff`, `pcm`, `useGeminiLive`, `voiceErrorText`; TC-06 | Một phần |
| FR-09 | UC01 | Chi tiết tin công khai, Tilequery | `Controllers/ListingsController.cs`, `lib/mapboxNearby.ts` | TC-09 (chi tiết công khai); tiện ích lân cận chỉ kiểm tra mã | Một phần |
| FR-10 | UC01 | Trang so sánh tin | `routes/so-sanh.tsx` | Không có | Chỉ kiểm tra mã |
| FR-11 | UC04 | `BuildingModelService`, `buildingGeometry` (4.6) | `Services/BuildingModelService.cs`, `lib/buildingGeometry.ts` | BuildingModel, `buildingGeometry.test.ts` (khối căn nằm trong khung); hiển thị căn trống và thao tác trên mô hình chưa có ca kiểm | Một phần |
| FR-12 | UC13 | `ListingService` tạo nháp, gửi duyệt (3.3.1) | `Services/ListingService.cs` | TC-08; NFR-13a (qua API; biểu mẫu bốn bước chỉ kiểm tra mã) | Đã kiểm thử |
| FR-13 | UC13 | `ListingWriterService` | `Services/Assistant/ListingWriterService.cs` | ListingWriter (dữ kiện gửi đi, làm sạch kết quả); chất lượng văn bản do mô hình viết chưa kiểm | Một phần |
| FR-14 | UC14 | `ListingService`, `ListingClosing` | `Domain/Rules/ListingClosing.cs`, `Services/ListingService.cs` | ListingClosing (đóng kèm lý do, mở lại); sửa, đẩy, xoá nháp chưa kiểm | Một phần |
| FR-15 | UC15 | `OwnerBuildingService`, `BuildingModelService` | `Services/OwnerBuildings/OwnerBuildingService.cs` | BuildingModel (kiểm khung); NFR-11b (tạo toà nhà, căn qua API); sửa căn, lưu mô hình chưa có ca kiểm | Một phần |
| FR-16 | UC06, UC19 | `SavedSearchService`, `SavedSearchAlertJob` | `Services/SavedSearchService.cs`, `Services/SavedSearchAlertJob.cs` | SavedSearch; lưu tin và thư báo tin mới chưa kiểm | Một phần |
| FR-17 | UC08, UC16 | `MarketplaceEngagementService` | `Services/MarketplaceEngagementService.cs` | TC-18 | Đã kiểm thử |
| FR-18 | UC07 | `SavedSearchService`, `DemandExpiry` | `Domain/Rules/DemandExpiry.cs`, `lib/demandState.ts` | DemandExpiry, DemandPulse; `demandDraft`, `demandState`; TC-12 (đăng); gia hạn, sửa, tắt qua API chưa kiểm | Một phần |
| FR-19 | UC07, UC21 | `DemandScreening` (4.3) | `Domain/Rules/DemandScreening.cs` | DemandScreening; TC-12 | Đã kiểm thử |
| FR-20 | UC17 | `MatchmakingService`, `NearMatch`, `InvitationOffer` (3.2.2) | `Services/MatchmakingService.cs` | NearMatch, InvitationOffer, InvitationOfferEffective, MatchmakingPrefilter; TC-13, TC-14 | Đã kiểm thử |
| FR-21 | UC09 | `MatchmakingService` | `Services/MatchmakingService.cs` | TC-15 đến TC-17 (nhận lời, trả lời lần hai, hết hạn); từ chối lời mời còn hạn chưa kiểm | Một phần |
| FR-22 | UC10 | `ListingReportService` | `Services/ListingReportService.cs` | TC-19 | Đã kiểm thử |
| FR-23 | UC12 | `NotificationsHub`, `CompositeNotificationSender` (3.2.3) | `Hubs/NotificationsHub.cs`, `Services/Notifications/CompositeNotificationSender.cs` | EmailLayout; NFR-13b; gửi thư thật chưa kiểm | Một phần |
| FR-24 | UC03 | `ValuationService`, `ml-service` (3.2.4) | `Services/ValuationService.cs`, `ml-service/app/predict.py` | ValuationCircuit, `test_normalize.py`; TC-20; NFR-08 | Đã kiểm thử |
| FR-25 | UC13 | Ô giá tham khảo, `priceBand` (4.7) | `lib/priceBand.ts` | Không có | Chỉ kiểm tra mã |
| FR-26 | UC03 | Chỉ số giá `price_index` (4.5) | `ml-service/app/price_index.py` | `test_price_index.py` (dự báo, kiểm tra lùi), `priceAxis.test.ts`; bước tính chỉ số và điểm cuối trả chỉ số chưa có ca kiểm | Một phần |
| FR-27 | UC18 | `ListingAnalyticsService` | `Services/ListingAnalyticsService.cs` | Không có | Chỉ kiểm tra mã |
| FR-28 | UC05 | `AuthService`, `TokenService` (3.5.2) | `Services/AuthService.cs` | RegisterEmailFailure; TC-07 lần 2; NFR-04; đăng nhập Google chưa kiểm | Một phần |
| FR-29 | UC11 | Hồ sơ trong `AccountController` | `Controllers/AccountController.cs` | NFR-04b chỉ đọc hồ sơ; cập nhật hồ sơ chưa kiểm | Một phần |
| FR-30 | UC20 | `AdminListingsController`, `[SignalAdmins]` (3.2.3) | `Controllers/AdminListingsController.cs`, `Domain/Rules/AdminRules.cs` | AdminRules; TC-09 đến TC-11 (duyệt, yêu cầu sửa); NFR-13b; từ chối và thao tác hàng loạt chưa kiểm | Một phần |
| FR-31 | UC21 | `AdminDemandService` | `Services/Admin/AdminDemandService.cs` | TC-12 (hàng chờ, từ chối); duyệt nhu cầu bị giữ lại chưa kiểm | Một phần |
| FR-32 | UC22 | `ReportOutcomes` | `Domain/Rules/ReportOutcomes.cs` | ReportOutcomes (kết quả xử lý, mức quy tắc); TC-19 | Đã kiểm thử |
| FR-33 | UC23 | `AdminManagementService`, `AdminRules` | `Services/Admin/AdminManagementService.cs` | AdminRules, AdminLockRestore, AdminManualRestore (mức quy tắc, chưa gọi điểm cuối) | Đã kiểm thử |
| FR-34 | UC24 | Tổng quan trong `AdminManagementController` | `Controllers/AdminManagementController.cs` | AdminOverview (tỷ lệ ghép đôi, phân vị); NFR-05 (chỉ mã trả về); các số liệu khác chưa kiểm | Một phần |
| FR-35 | UC19 | Tác vụ Hangfire (3.1.1) | `Program.cs`, `Services/ListingExpiryJob.cs`, `Services/SavedSearchAlertJob.cs` | DemandExpiry (nhắc gia hạn); lịch chạy chỉ kiểm tra mã | Một phần |

*(Nguồn: Tác giả, 2026, đối chiếu mã nguồn và các tệp trong `docs/bao-cao/so-lieu/`)*

### E.4. Bộ câu đánh giá trợ lý AI

Bảng E.4 liệt kê bộ 43 câu tự gán nhãn ở mục 4.2 (`kgs-api/eval/assistant/cases.json`) và kết quả từng câu của mô hình chính `openai/gpt-oss-120b`, trước và sau khi thêm quy tắc kiểm tra phía máy chủ. "Khớp" nghĩa là mọi điều kiện cứng đúng và không thêm điều kiện nào; nhóm được suy ra từ nhãn của câu. Số câu khớp tăng từ 34 câu lên 39 câu; câu 10 chuyển từ khớp sang chưa khớp vì trợ lý tự thêm điều kiện số phòng tắm. <!-- nguon: EVAL_120B_TRUOC_SO, EVAL_120B_SAU_SO -->

**Bảng E.4.** Kết quả từng câu của bộ đánh giá trợ lý AI

| Câu | Nội dung | Nhóm | Trước | Sau |
|---|---|---|---|---|
| 1 | Thuê phòng trọ ở Bình Thạnh dưới 4 triệu, có nuôi mèo, không chung chủ, yên tĩnh | Thuê | Khớp | Khớp |
| 2 | Tìm phòng trọ quận Gò Vấp tầm 3 triệu, giờ giấc tự do | Thuê | Chưa khớp | Chưa khớp |
| 3 | Cho thuê căn hộ 2 phòng ngủ Quận 7 dưới 15 triệu, đầy đủ nội thất | Thuê | Khớp | Khớp |
| 4 | Thuê chung cư 3PN 2WC ở Thủ Đức, tối đa 20tr | Thuê | Khớp | Khớp |
| 5 | Cần thuê văn phòng 50-80m2 quận 1 | Thuê | Khớp | Khớp |
| 6 | Thuê mặt bằng kinh doanh mặt tiền 6m ở Quận 10 | Thuê | Khớp | Khớp |
| 7 | Thuê kho xưởng 300m2 trở lên | Thuê | Khớp | Khớp |
| 8 | Phòng trọ ở Tân Bình, tổng chi phí dưới 5 triệu bao gồm phí dịch vụ | Thuê | Khớp | Khớp |
| 9 | Thuê phòng có máy lạnh, wifi, gần chợ, Phú Nhuận, tầm 4tr | Thuê | Chưa khớp | Khớp |
| 10 | Thuê phòng bắt buộc phải có WC riêng và chỗ để xe, quận 3 | Thuê | Khớp | Chưa khớp |
| 11 | Mình nuôi chó, cần thuê nhà riêng nguyên căn ở Quận 4 | Thuê | Khớp | Khớp |
| 12 | Thuê phòng trọ Quận 10 dưới 6 triệu, phải dọn vào được trước ngày 2026-11-01 | Thuê | Khớp | Khớp |
| 13 | Thuê nhà riêng 2 tầng ở Gò Vấp khoảng 10 triệu, hẻm xe hơi | Thuê | Chưa khớp | Chưa khớp |
| 14 | Cho thuê phòng trọ có gác lửng giá rẻ dưới 2tr5 | Thuê | Chưa khớp | Khớp |
| 15 | Thuê căn hộ có ban công view sông ở Bình Thạnh | Thuê | Khớp | Khớp |
| 16 | Mua đất nền 80-120m2 có sổ hồng ở Thủ Đức, khoảng 2 tỷ | Mua | Chưa khớp | Khớp |
| 17 | mua nhà phố hướng Đông Nam mặt tiền 5m trở lên, 3 lầu, quận 3 | Mua | Khớp | Khớp |
| 18 | Bán căn hộ 2PN dưới 3 tỷ quận 7 sổ hồng riêng | Mua | Khớp | Khớp |
| 19 | Mua biệt thự trên 20 tỷ ở Thủ Đức | Mua | Khớp | Khớp |
| 20 | Cần mua nhà riêng hướng Nam hoặc Đông, 4 phòng ngủ, Tân Bình, dưới 8 tỷ | Mua | Khớp | Khớp |
| 21 | Mua nhà ở Phú Nhuận từ 5 đến 7 tỷ | Mua | Khớp | Khớp |
| 22 | Tìm mua văn phòng trên 100m2 quận 1 | Mua | Khớp | Khớp |
| 23 | Mua nhà có sổ đỏ, 3 tỷ 5 trở xuống, Gò Vấp | Mua | Chưa khớp | Khớp |
| 24 | Mua đất mặt tiền 10m hướng Tây Bắc | Mua | Khớp | Khớp |
| 25 | Mua shophouse quận 10 khoảng 15 tỏi | Mua | Khớp | Khớp |
| 26 | Mua căn hộ 70m2 trở lên đầy đủ nội thất quận 4 dưới 4 tỷ | Mua | Khớp | Khớp |
| 27 | Mua nhà khoảng 2 tỷ | Mua | Khớp | Khớp |
| 28 | Mua nhà 5 tầng 3WC quận 10 | Mua | Khớp | Khớp |
| 29 | Mua kho xưởng có sổ | Mua | Khớp | Khớp |
| 30 | mua đất dưới 1 tỷ | Mua | Khớp | Khớp |
| 31 | Cần căn hộ 2PN cho thuê, làm ở đường Hàm Nghi, đi xe máy tối đa 20 phút, tổng chi phí dưới 12tr, có ban công | Điểm neo | Chưa khớp | Chưa khớp |
| 32 | Thuê phòng trọ gần Đại học Bách Khoa, đi bộ 10 phút | Điểm neo | Khớp | Khớp |
| 33 | Tìm phòng trọ gần chợ Bến Thành dưới 5 triệu | Điểm neo | Khớp | Khớp |
| 34 | Mua căn hộ trong bán kính 5km quanh sân bay Tân Sơn Nhất | Điểm neo | Khớp | Khớp |
| 35 | Thuê nhà riêng gần Trường Quốc tế Úc, đạp xe 15 phút | Điểm neo | Khớp | Khớp |
| 36 | Thuê phòng trọ ở Đà Lạt dưới 3 triệu | Khu vực chưa có tin | Khớp | Khớp |
| 37 | Mua đất ở Thủ Dầu Một Bình Dương | Khu vực chưa có tin | Khớp | Khớp |
| 38 | rẻ hơn chút | Nối tiếp | Khớp | Khớp |
| 39 | thêm điều kiện cho nuôi thú cưng | Nối tiếp | Chưa khớp | Khớp |
| 40 | bỏ điều kiện hướng | Nối tiếp | Khớp | Khớp |
| 41 | đổi sang Quận 7 | Nối tiếp | Chưa khớp | Khớp |
| 42 | Xin chào | Không điều kiện | Khớp | Khớp |
| 43 | Cho mình xem vài căn nhà đẹp | Không điều kiện | Khớp | Khớp |

*(Nguồn: `kgs-api/eval/assistant/cases.json`, `results_v1_truoc_khi_sua.json`, `results.json`)*

Cách chạy lại theo `kgs-api/eval/assistant/README.md`: chạy API ở chế độ Development với giới hạn tần suất của trợ lý được nới qua `RateLimits__Assistant`, rồi chạy `python run_eval.py --api <địa chỉ API> --models openai/gpt-oss-120b qwen/qwen3.8-27b`; kịch bản gọi đúng điểm cuối `POST /api/assistant/search-intent`, chấm điểm và ghi `results.md`, `results.json`. Mỗi lần chạy gọi dịch vụ Groq nên kết quả có thể dao động nhẹ giữa các lần.
