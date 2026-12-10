# PHỤ LỤC

## Phụ lục A. Đặc tả các ca sử dụng còn lại

Phụ lục này đặc tả mười sáu ca sử dụng không được trình bày chi tiết trong mục 2.3.8, theo cùng khuôn: mã và tên, tác nhân, mô tả, tiền điều kiện, hậu điều kiện, luồng chính, luồng thay thế hoặc ngoại lệ, quy tắc và yêu cầu liên quan. Mã quy tắc (BR) và mã yêu cầu (FR) tham chiếu các bảng quy tắc nghiệp vụ và yêu cầu chức năng ở mục 2.2.

Ca UC04 được đặc tả ở Bảng A.1.

**Bảng A.1.** Đặc tả ca sử dụng UC04 Xem toà nhà 3D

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

Ca UC05 được đặc tả ở Bảng A.2.

**Bảng A.2.** Đặc tả ca sử dụng UC05 Đăng ký, đăng nhập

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

Ca UC06 được đặc tả ở Bảng A.3.

**Bảng A.3.** Đặc tả ca sử dụng UC06 Lưu tin, lưu bộ lọc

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

Ca UC08 được đặc tả ở Bảng A.4.

**Bảng A.4.** Đặc tả ca sử dụng UC08 Gửi yêu cầu xem nhà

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

Ca UC10 được đặc tả ở Bảng A.5.

**Bảng A.5.** Đặc tả ca sử dụng UC10 Báo vi phạm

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

Ca UC11 được đặc tả ở Bảng A.6.

**Bảng A.6.** Đặc tả ca sử dụng UC11 Quản lý hồ sơ cá nhân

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

Ca UC12 được đặc tả ở Bảng A.7.

**Bảng A.7.** Đặc tả ca sử dụng UC12 Xem thông báo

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

Ca UC14 được đặc tả ở Bảng A.8.

**Bảng A.8.** Đặc tả ca sử dụng UC14 Quản lý vòng đời tin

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

Ca UC15 được đặc tả ở Bảng A.9.

**Bảng A.9.** Đặc tả ca sử dụng UC15 Quản lý toà nhà, dựng 3D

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

Ca UC16 được đặc tả ở Bảng A.10.

**Bảng A.10.** Đặc tả ca sử dụng UC16 Xử lý yêu cầu xem nhà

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

Ca UC18 được đặc tả ở Bảng A.11.

**Bảng A.11.** Đặc tả ca sử dụng UC18 Xem hiệu quả tin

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

Ca UC19 được đặc tả ở Bảng A.12.

**Bảng A.12.** Đặc tả ca sử dụng UC19 Tác vụ định kỳ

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

Ca UC21 được đặc tả ở Bảng A.13.

**Bảng A.13.** Đặc tả ca sử dụng UC21 Duyệt nhu cầu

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

Ca UC22 được đặc tả ở Bảng A.14.

**Bảng A.14.** Đặc tả ca sử dụng UC22 Xử lý báo vi phạm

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

Ca UC23 được đặc tả ở Bảng A.15.

**Bảng A.15.** Đặc tả ca sử dụng UC23 Quản lý người dùng, tin

| Mục | Nội dung |
|---|---|
| Mã, tên | UC23 Quản lý người dùng, tin |
| Tác nhân | Quản trị viên |
| Mô tả | Khoá, mở khoá tài khoản; cấp, thu quyền quản trị; gỡ, khôi phục tin; ẩn, hiện mô hình 3D |
| Tiền điều kiện | Đăng nhập vai quản trị viên |
| Hậu điều kiện | Trạng thái tài khoản, quyền hoặc tin được cập nhật kèm lý do |
| Luồng chính | (1) Tìm người dùng hoặc tin. (2) Chọn thao tác và nhập lý do. (3) Hệ thống kiểm quy tắc và áp thao tác; khoá tài khoản thì gỡ các tin đang hiển thị của người đó |
| Luồng thay thế, ngoại lệ | (3a) Tự khoá mình, khoá quản trị viên, thu quyền quản trị viên cuối cùng, cấp quyền cho người còn tin chưa đóng: từ chối. (3b) Mở khoá: khôi phục các tin bị gỡ theo khoá; tin bị gỡ khi đang chờ duyệt về Chờ duyệt. (3c) Khôi phục tin không do quản trị gỡ: từ chối |
| Quy tắc liên quan | BR-12, BR-13 |
| Yêu cầu liên quan | FR-33 |

Ca UC24 được đặc tả ở Bảng A.16.

**Bảng A.16.** Đặc tả ca sử dụng UC24 Xem tổng quan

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

## Phụ lục B. Sơ đồ tuần tự và sơ đồ lớp thiết kế bổ sung

(bổ sung ở chương tương ứng)

## Phụ lục C. Từ điển dữ liệu

(bổ sung ở chương tương ứng)

## Phụ lục D. Bộ câu đánh giá trợ lý AI

(bổ sung ở chương tương ứng)

## Phụ lục E. Hướng dẫn cài đặt và triển khai

(bổ sung ở chương tương ứng)

## Phụ lục F. Truy vết quy tắc nghiệp vụ tới mã nguồn

Bảng F.1 ghi nơi hiện thực mỗi quy tắc nghiệp vụ đã xác định ở mục 2.2.5 trong mã nguồn phía máy chủ, dùng khi kiểm tra quy tắc ở Chương 6. Tên lớp giữ nguyên như trong mã nguồn.

**Bảng F.1.** Truy vết quy tắc nghiệp vụ tới mã nguồn

| Quy tắc | Nơi hiện thực |
|---|---|
| BR-01 | `ListingService.SubmitAsync` (cả bất động sản); `ListingService` khi tạo tin cho căn; chỉ mục `UX_Listings_OneLivePerSlot` (`ListingConfiguration`) |
| BR-02 | `ListingService.SubmitAsync` |
| BR-03 | `ListingService` (cập nhật tin) |
| BR-04 | `ListingService.ReopenAsync`, `DeleteDraftAsync`; `ListingClosing` |
| BR-05 | `ListingClosing.OwnerReasons` |
| BR-06 | `ListingExpiryJob` |
| BR-07 | `ListingService.BumpAsync` |
| BR-08 | `ListingService.MaxImagesPerListing` |
| BR-09 | `AdminListingsController` |
| BR-10 | `ReportOutcomes` |
| BR-11 | `ListingReportService` |
| BR-12 | `AdminRules.CanRestore`, `AdminRules.StatusAfterRestore`; `AdminManagementService` (gỡ tin, khoá, khôi phục) |
| BR-13 | `AdminRules.CannotLock`, `CannotChangeAdmin` |
| BR-14 | `SavedSearchService.MaxPerUser` |
| BR-15 | `DemandExpiry.HasArea` |
| BR-16 | `DemandExpiry` |
| BR-17 | `DemandScreening.Screen`, `Decide` |
| BR-18 | `DemandScreening.Decide`, `NeedsRescreen` |
| BR-19 | `DemandExpiry.OpenAt` |
| BR-20 | `ListingSearchFilter` |
| BR-21 | `NearMatch` |
| BR-22 | `MatchmakingService` |
| BR-23 | `InvitationOffer` |
| BR-24 | `MatchmakingService` |
| BR-25 | `MarketplaceEngagementService` |
| BR-26 | `SoftPreferences` |
