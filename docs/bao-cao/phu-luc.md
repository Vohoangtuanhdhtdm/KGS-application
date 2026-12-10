# PHỤ LỤC

## Phụ lục A. Bổ sung phân tích yêu cầu

Phụ lục này chứa các mô hình và bảng phân tích đã được rút khỏi Chương 2 để thân đồ án tập trung vào các yêu cầu và ca sử dụng chính. Mã yêu cầu (FR), quy tắc (BR) và ca sử dụng (UC) dùng thống nhất với Chương 2.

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
| BR-01 | Mỗi bất động sản chỉ có một tin đang sống (Chờ duyệt, Đã duyệt), kiểm lúc gửi duyệt; bản nháp cho cả bất động sản không bị ràng buộc. Mỗi căn chỉ có một tin chưa đóng, kể cả bản nháp: tin thứ hai cho cùng căn bị chặn ngay khi tạo | `ListingService.SubmitAsync` (cả bất động sản); `ListingService` khi tạo tin cho căn; chỉ mục `UX_Listings_OneLivePerSlot` (`ListingConfiguration`) |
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

## Phụ lục E. Bổ sung kiểm thử và đánh giá

(dành cho Chương 5: danh sách ca kiểm thử đầy đủ, ma trận truy vết yêu cầu – ca kiểm thử, bộ 43 câu đánh giá trợ lý AI)
