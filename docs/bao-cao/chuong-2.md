# CHƯƠNG 2. PHÂN TÍCH YÊU CẦU HỆ THỐNG

Chương này chuyển bài toán đã nêu ở Chương 1 thành một tập yêu cầu có mã định danh và một bộ mô hình phân tích, theo trình tự của phân tích hướng đối tượng [2]: khảo sát nghiệp vụ, xác định yêu cầu, mô hình hoá ca sử dụng, mô hình lớp lĩnh vực, mô hình Boundary – Control – Entity, luồng hoạt động và vòng đời đối tượng. Các sơ đồ dùng ký pháp ngôn ngữ mô hình hoá thống nhất UML (Unified Modeling Language) phiên bản 2.5.1 [3]; trợ lý trí tuệ nhân tạo (AI) dùng mô hình ngôn ngữ lớn của bên thứ ba. Chương chỉ trả lời câu hỏi hệ thống phải làm gì và theo quy tắc nào; quyết định công nghệ và thiết kế chi tiết thuộc Chương 3.

## 2.1. Khảo sát và phân tích nghiệp vụ

### 2.1.1. Các bên liên quan và tác nhân

BigFortune phục vụ hai nhóm có lợi ích đối xứng: người tìm nhà (thuê hoặc mua) cần tìm bất động sản hợp vị trí, ngân sách, điều kiện sống và đủ thông tin để so sánh; người đăng tin (chủ nhà, môi giới) cần đưa tin tới đúng người đang có nhu cầu. Quản trị viên kiểm soát chất lượng thông tin trước khi công khai; khách chưa có tài khoản chỉ xem và tìm kiếm.

Các việc phải xảy ra theo thời gian mà không ai khởi phát (đóng tin quá hạn, nhắc gia hạn nhu cầu, thư báo tin mới) được gán cho tác nhân Hệ thống hẹn giờ, mang khuôn mẫu «hệ thống». Các dịch vụ bên ngoài (bản đồ, mô hình ngôn ngữ lớn, hội thoại giọng nói, thư điện tử, đăng nhập Google, dịch vụ định giá) cũng là tác nhân «hệ thống», đóng vai tác nhân phụ trong các ca dùng đến chúng.

### 2.1.2. Quy trình hiện tại và điểm nghẽn

Quy trình hiện nay (as-is): người tìm nhà lọc tin trên trang rao vặt theo tỉnh, quận, khoảng giá, tự ước lượng chi phí, tự tra đường đi rồi gọi người đăng; không thấy tin phù hợp thì hôm sau lặp lại. Người đăng tin soạn tin rồi chờ được liên hệ. Đối chiếu với khảo sát ở mục 1.2, quy trình này có ba điểm nghẽn.

Thứ nhất, tìm theo vị trí chỉ dừng ở đơn vị hành chính hoặc bán kính đường chim bay; hai căn cùng khoảng cách tới nơi làm việc có thể chênh nhau nhiều về thời gian đi lại vì sông, cầu, đường một chiều, nên bộ lọc vừa bỏ sót vừa đưa vào tin không phù hợp. Thứ hai, thông tin thiếu minh bạch: giá niêm yết thường chưa gồm phí dịch vụ, gửi xe, điện nước, cọc và nội quy, nên không so sánh được tổng chi phí; người mua cũng thiếu một mốc giá tham khảo. Thứ ba, kết nối chỉ đi một chiều: nhu cầu của người tìm nhà không được ghi nhận ở đâu để người đăng tin chủ động đáp ứng.

### 2.1.3. Quy trình nghiệp vụ đề xuất

Quy trình đề xuất (to-be) ở Hình 2.1 tổ chức hoạt động thành hai trụ cột cùng hoạt động kiểm duyệt, với bốn làn bơi: Người tìm nhà, Người đăng tin, Hệ thống BigFortune và Quản trị viên.

![](hinh/so-do-2-1.png)

**Hình 2.1.** Quy trình nghiệp vụ đề xuất của BigFortune

Ở trụ cột tìm kiếm, người tìm nhà chọn bộ lọc có cấu trúc (khu vực, giá, tổng chi phí, bán kính hoặc vùng đi lại) hoặc mô tả bằng lời; câu mô tả được dịch thành chính bộ lọc đó. Hai nhánh hội tụ tại một bước: truy vấn các tin đã duyệt khớp bộ lọc. Người tìm nhà xem kết quả trên bản đồ, so sánh, xem tổng chi phí, giá tham khảo và mô hình toà nhà ba chiều (3D).

Ở trụ cột kết nối hai chiều, khi chưa tìm được tin phù hợp, người tìm nhà đăng nhu cầu: mở bộ lọc cho chủ nhà có tin phù hợp nhìn thấy ở dạng ẩn danh. Nhu cầu không có dấu hiệu bất thường hiển thị ngay, nhu cầu có dấu hiệu lạm dụng chờ quản trị viên. Người đăng tin gửi lời mời, có thể kèm giá ưu đãi; khi người tìm nhận lời, hệ thống tạo yêu cầu xem nhà và mới mở tên, số điện thoại của họ. Tự gửi yêu cầu và nhận lời mời hội tụ tại cùng một yêu cầu xem nhà; cuối cùng người đăng đóng tin kèm lý do, trong đó lý do "đã có khách qua BigFortune" là căn cứ đo hiệu quả kết nối.

Kiểm duyệt bao quanh hai trụ cột: tin được kiểm quy tắc một tin đang sống cho mỗi bất động sản rồi vào hàng đợi quản trị; tin bị yêu cầu sửa hoặc từ chối quay về người đăng kèm lý do. Tin đã duyệt là dữ liệu chung của tìm kiếm và ghép đôi, với một định nghĩa "khớp" duy nhất: tin khớp nhu cầu khi và chỉ khi tin xuất hiện trong kết quả tìm kiếm với đúng bộ lọc của nhu cầu.

## 2.2. Xác định yêu cầu

### 2.2.1. Phạm vi và ranh giới hệ thống

Hệ thống gồm tìm kiếm, đăng và quản lý tin, nhu cầu và ghép đôi, hỗ trợ quyết định, tài khoản và quản trị. Nằm ngoài ranh giới là: các dịch vụ bên thứ ba được tích hợp, chỉ được mô hình hoá qua giao diện trao đổi; thanh toán, đặt cọc và ký hợp đồng, vốn diễn ra ngoài nền tảng sau bước xem nhà; các phân hệ Đối tác và Giao dịch, Tài chính, Vận hành của đề cương ban đầu, đã điều chỉnh khỏi phạm vi như giải trình ở phần Mở đầu. Định giá chỉ áp dụng cho tin bán, không có định giá thuê, vì dữ liệu huấn luyện chỉ gồm tin rao bán. Độ tin cậy tin đăng được bảo đảm bằng kiểm duyệt và quy tắc nghiệp vụ, chưa dùng học máy.

### 2.2.2. Tác nhân

Bảng 2.1 liệt kê các tác nhân chính: năm vai người dùng, trong đó Thành viên là vai trừu tượng, và tác nhân «hệ thống» Hệ thống hẹn giờ; các dịch vụ bên ngoài là tác nhân «hệ thống» phụ nên không liệt kê riêng. Thành viên là Khách đã đăng nhập; Người tìm nhà và Người đăng tin là hai chuyên biệt của Thành viên, thừa hưởng mọi ca sử dụng của tác nhân cha.

**Bảng 2.1.** Các tác nhân của hệ thống

| Tác nhân | Mô tả | Ca sử dụng chính |
|---|---|---|
| Khách | Người truy cập chưa đăng nhập | Tìm kiếm, xem tin; trợ lý AI, giọng nói; định giá, chỉ số giá; xem toà nhà 3D; đăng ký, đăng nhập |
| Thành viên | Người đã đăng nhập (vai trừu tượng) | Quản lý hồ sơ; xem thông báo |
| Người tìm nhà | Thành viên cần thuê hoặc mua | Lưu tin, bộ lọc; đăng nhu cầu; gửi yêu cầu xem nhà; trả lời lời mời; báo vi phạm |
| Người đăng tin | Chủ nhà hoặc môi giới | Đăng tin; quản lý vòng đời tin; quản lý toà nhà, dựng 3D; xử lý yêu cầu xem nhà; gửi lời mời; xem hiệu quả tin |
| Quản trị viên | Người kiểm soát chất lượng thông tin | Kiểm duyệt tin; duyệt nhu cầu; xử lý báo vi phạm; quản lý người dùng, tin; xem tổng quan |
| Hệ thống hẹn giờ «hệ thống» | Bộ hẹn giờ tác vụ định kỳ | Đóng tin hết hạn; nhắc, đóng nhu cầu hết hạn; báo tin mới khớp bộ lọc |

### 2.2.3. Yêu cầu chức năng

Yêu cầu chức năng (functional requirement, FR) được đánh mã FR-01 đến FR-35, nhóm theo hai trụ cột Tìm kiếm, Kết nối và hai nhóm Hỗ trợ quyết định, Nền tảng. Bảng 2.2 liệt kê các yêu cầu; ánh xạ sang ca sử dụng ở mục 2.3.9.

**Bảng 2.2.** Yêu cầu chức năng

| Mã | Yêu cầu |
|---|---|
| | *Tìm kiếm* |
| FR-01 | Tìm tin đã duyệt theo bộ lọc: loại giao dịch, khu vực (địa giới cũ và địa giới sau sắp xếp năm 2025), giá, số phòng ngủ, loại hình, tiện nghi, nội quy, ngày dọn vào; sắp xếp, phân trang |
| FR-02 | Tìm các tin trong bán kính quanh một điểm, sắp xếp theo khoảng cách |
| FR-03 | Tìm theo vùng đi lại được trong một khoảng thời gian (isochrone), trả đúng mọi tin trong vùng |
| FR-04 | Lọc theo trần tổng chi phí cố định hàng tháng |
| FR-05 | Hiển thị lớp giá trên mét vuông và gom cụm tin trên bản đồ |
| FR-06 | Tìm bằng câu tự nhiên: dịch thành bộ lọc, chuẩn hoá giá trị, báo phần không hiểu, hiểu câu nối tiếp |
| FR-07 | Xếp hạng theo mong muốn mềm mà không loại tin không nhắc tới mong muốn đó |
| FR-08 | Trò chuyện giọng nói với trợ lý KiGi: hỏi bù điều kiện, đọc số tin khớp, chuyển sang trang kết quả |
| FR-09 | Xem chi tiết tin: ảnh, thông số, điều khoản chi phí, tin liên quan, tiện ích lân cận |
| FR-10 | So sánh nhiều tin cạnh nhau |
| FR-11 | Xem mô hình 3D toà nhà và các căn còn trống |
| | *Kết nối* |
| FR-12 | Đăng tin theo bốn bước, tự lưu nháp, xem trước, gửi duyệt |
| FR-13 | AI viết tiêu đề, mô tả từ thông số; người đăng chỉnh lại |
| FR-14 | Vòng đời tin: sửa, đẩy, đóng kèm lý do, mở lại, xoá nháp, xem lịch sử kiểm duyệt |
| FR-15 | Quản lý toà nhà và căn; vẽ mặt bằng, khai số tầng để dựng 3D; công bố hoặc ẩn mô hình |
| FR-16 | Lưu tin; lưu bộ lọc và nhận thư báo tin mới khớp |
| FR-17 | Gửi yêu cầu xem nhà; người đăng tin xem và cập nhật trạng thái yêu cầu |
| FR-18 | Đăng nhu cầu: mở bộ lọc cho chủ nhà phù hợp mời, kèm lời nhắn; có hạn, gia hạn, sửa, tắt, xoá |
| FR-19 | Tự động sàng lọc dấu hiệu lạm dụng trong nhu cầu |
| FR-20 | Xem ẩn danh nhu cầu khớp tin (khớp đủ, gần khớp theo giá) và gửi lời mời, có thể kèm giá ưu đãi |
| FR-21 | Nhận hoặc từ chối lời mời; nhận lời tạo yêu cầu xem nhà và mở thông tin liên hệ |
| FR-22 | Báo vi phạm tin với lý do có cấu trúc |
| FR-23 | Thông báo trong ứng dụng theo thời gian thực và qua thư; đánh dấu đã đọc |
| | *Hỗ trợ quyết định* |
| FR-24 | Định giá tham khảo tin bán: giá ước tính, khoảng giá, độ tin cậy, mặt bằng giá khu vực |
| FR-25 | Gợi ý giá trong biểu mẫu đăng tin bán |
| FR-26 | Xem chỉ số giá theo khu vực theo thời gian |
| FR-27 | Thống kê hiệu quả tin: lượt xem theo ngày, lượt lưu, số yêu cầu, so giá khu vực, gợi ý hoàn thiện |
| | *Nền tảng* |
| FR-28 | Đăng ký có xác thực thư; đăng nhập mật khẩu hoặc Google; đặt lại mật khẩu; làm mới phiên; đăng xuất mọi thiết bị |
| FR-29 | Quản lý hồ sơ, đổi mật khẩu |
| FR-30 | Kiểm duyệt tin: duyệt, yêu cầu sửa, từ chối có lý do; xử lý hàng loạt; hàng đợi thời gian thực |
| FR-31 | Duyệt hoặc từ chối nhu cầu bị giữ lại, kèm lý do |
| FR-32 | Xử lý báo vi phạm: gỡ tin, trả về sửa, đóng tin, bỏ qua |
| FR-33 | Khoá, mở khoá tài khoản có lý do; cấp, thu quyền quản trị; gỡ, khôi phục tin; ẩn, hiện mô hình 3D |
| FR-34 | Tổng quan quản trị: số liệu kiểm duyệt, nhu cầu, ghép đôi |
| FR-35 | Tác vụ định kỳ: đóng tin quá hạn, nhắc và đóng nhu cầu hết hạn, thư báo tin mới, dọn ảnh và phiên hết hạn |

### 2.2.4. Yêu cầu phi chức năng

Mỗi yêu cầu phi chức năng (non-functional requirement, NFR) có một tiêu chí kiểm chứng được: đo, kiểm tra mã hoặc cấu hình ở tệp được nêu, hoặc một kiểm thử cụ thể chạy ở Chương 6. Bảng 2.3 trình bày các yêu cầu; ngưỡng giới hạn tần suất của NFR-03 được nêu ngay sau bảng.

**Bảng 2.3.** Yêu cầu phi chức năng và tiêu chí đo

| Mã | Thuộc tính | Yêu cầu | Tiêu chí đo |
|---|---|---|---|
| NFR-01 | Hiệu năng | Tìm theo bán kính, vùng đi lại và lớp giá phản hồi đủ nhanh cho thao tác kéo bản đồ | Độ trễ phản hồi HTTP (giao thức truyền siêu văn bản) phân vị 95 dưới 1 giây, mỗi loại truy vấn đo ít nhất 50 lần |
| NFR-02 | Hiệu năng | Truy vấn theo vị trí không quét toàn bộ tin đăng | Kế hoạch thực thi truy vấn bán kính, và vùng đi lại có vòng bao ngoài, dùng chỉ mục không gian |
| NFR-03 | Chống lạm dụng | Giới hạn tần suất thao tác tạo nội dung cho người khác đọc hoặc tốn tài nguyên; không giới hạn tìm và xem tin | Kiểm tra cấu hình giới hạn tần suất (`RateLimitingExtensions.cs`) có đủ các nhóm thao tác nêu dưới bảng; kiểm thử ở Chương 6: gửi vượt ngưỡng tạo tin nhận mã 429 kèm thời gian chờ, tìm kiếm cùng lúc vẫn trả 200 |
| NFR-04 | Bảo mật | Token truy cập ngắn hạn, token làm mới có xoay vòng và thu hồi được | Kiểm tra cấu hình (`appsettings.json`, mục Jwt): token truy cập 60 phút <!-- nguon: TOKEN_TRUY_CAP -->, token làm mới 7 ngày <!-- nguon: TOKEN_LAM_MOI -->; kiểm thử ở Chương 6: dùng lại token làm mới đã xoay vòng hoặc sau khi đăng xuất mọi thiết bị bị từ chối |
| NFR-05 | Bảo mật | Phân quyền theo vai cho điểm cuối quản trị và người đăng tin | Kiểm tra mã: năm bộ điều khiển quản trị (`AdminListingsController`, `AdminDemandsController`, `AdminListingReportsController`, `AdminManagementController`, `AdminBuildingsController`) gắn ràng buộc vai quản trị; kiểm thử ở Chương 6: gọi điểm cuối quản trị khi chưa đăng nhập nhận 401, bằng tài khoản thường nhận 403 |
| NFR-06 | Bảo mật | Khoá dịch vụ bên thứ ba không xuống trình duyệt; phiên giọng nói dùng token tạm | Phản hồi tạo phiên chỉ có token tạm; phiên dài tối đa 3 phút <!-- nguon: PHIEN_GIONG_NOI --> |
| NFR-07 | Riêng tư | Danh tính người tìm nhà ẩn tới khi nhận lời; lượt xem không lưu địa chỉ IP (Internet Protocol) thô | Danh sách nhu cầu khớp không chứa tên, thư, số điện thoại, mã người dùng |
| NFR-08 | Chịu lỗi | Dịch vụ định giá ngừng không làm chậm hay hỏng chức năng khác | Chờ tối đa 5 giây <!-- nguon: TO_DINH_GIA -->, sau lỗi kết nối ngắt mạch 30 giây <!-- nguon: CB_DINH_GIA --> và trả "chưa có giá tham khảo"; tìm kiếm vẫn bình thường |
| NFR-09 | Chịu lỗi | Trợ lý AI lỗi hoặc hết hạn mức không làm treo giao diện | Chờ tối đa 20 giây <!-- nguon: TO_TRO_LY -->; khi lỗi đề nghị dùng bộ lọc thường |
| NFR-10 | Đúng đắn | Trợ lý AI không đưa ra tin do mô hình tự sinh | Kiểm tra mã: kết quả của trợ lý chỉ lấy từ truy vấn tìm kiếm trên tin đã duyệt, mô hình chỉ trả bộ lọc; đối chiếu với bộ đánh giá 43 câu <!-- nguon: EVAL_TRO_LY_SO_CAU --> của trợ lý (Chương 4) |
| NFR-11 | Toàn vẹn | Quy tắc một tin đang sống (BR-01) đúng cả khi hai yêu cầu gửi duyệt đồng thời | Với tin cho một căn: kiểm tra chỉ mục duy nhất có lọc theo cặp bất động sản – căn ở tầng lưu trữ (`ListingConfiguration.cs`). Với tin cho cả bất động sản (không gắn căn) chỉ mục này không áp dụng, quy tắc do tầng dịch vụ kiểm; kiểm thử ở Chương 6: gửi duyệt đồng thời hai tin cho cùng bất động sản |
| NFR-12 | Kiểm thử được | Quy tắc nghiệp vụ tách khỏi hạ tầng; kiểm thử chạy tự động khi tích hợp | 100% ca kiểm thử tự động phía máy chủ, giao diện, dịch vụ định giá đạt |
| NFR-13 | Khả dụng | Giao diện tiếng Việt, lỗi nghiệp vụ có thông điệp cụ thể, hàng đợi và thông báo cập nhật không cần tải lại | Kiểm thử chức năng ở Chương 6: gửi duyệt tin thiếu ảnh nhận thông điệp tiếng Việt nêu rõ lỗi; mở hàng đợi duyệt ở hai phiên quản trị, duyệt ở phiên thứ nhất thì phiên thứ hai cập nhật và chuông thông báo của người đăng tăng mà không tải lại trang |

Các ngưỡng của NFR-03 áp theo người dùng khi đã đăng nhập, theo địa chỉ IP khi chưa: tạo tin 10 lần/10 phút <!-- nguon: RL_DANG_TIN -->; gửi yêu cầu xem nhà và báo vi phạm 20 lần/10 phút <!-- nguon: RL_LIEN_HE -->; đăng ký, đăng nhập, quên mật khẩu 10 lần/5 phút <!-- nguon: RL_XAC_THUC -->; định giá 15 lần/10 phút <!-- nguon: RL_DINH_GIA -->; trợ lý AI mặc định 20 câu/10 phút <!-- nguon: RL_TRO_LY -->; tạo phiên giọng nói mặc định 5 phiên/10 phút <!-- nguon: RL_GIONG_NOI -->.

### 2.2.5. Quy tắc nghiệp vụ

Quy tắc nghiệp vụ (business rule, BR) là các ràng buộc mọi chức năng phải tuân theo, bất kể được gọi từ đâu. Bảng 2.4 liệt kê các quy tắc; truy vết từng quy tắc tới mã nguồn được đặt ở Phụ lục F.

**Bảng 2.4.** Quy tắc nghiệp vụ

| Mã | Quy tắc |
|---|---|
| BR-01 | Mỗi bất động sản chỉ có một tin đang sống (Chờ duyệt, Đã duyệt), kiểm lúc gửi duyệt; bản nháp cho cả bất động sản không bị ràng buộc. Mỗi căn chỉ có một tin chưa đóng, kể cả bản nháp: tin thứ hai cho cùng căn bị chặn ngay khi tạo |
| BR-02 | Chỉ gửi duyệt tin Bản nháp, Cần chỉnh sửa hoặc Bị từ chối; cần ít nhất một ảnh và mô tả tối thiểu 30 ký tự <!-- nguon: BR_MO_TA_MIN --> |
| BR-03 | Sửa nội dung tin đã duyệt đưa tin về Chờ duyệt |
| BR-04 | Mở lại tin đã đóng đưa về Bản nháp, xoá lý do đóng cũ; chỉ bản nháp được xoá hẳn |
| BR-05 | Đóng tin luôn ghi lý do; người đăng chỉ chọn: có khách qua BigFortune, có khách qua kênh khác, thôi đăng; hết hạn và đóng theo báo vi phạm do hệ thống ghi |
| BR-06 | Tin đã duyệt tự đóng sau 60 ngày <!-- nguon: BR_HAN_TIN --> hiển thị |
| BR-07 | Chỉ tin đang hiển thị được đẩy, tối đa 24 giờ <!-- nguon: BR_DAY_TIN --> một lần |
| BR-08 | Một tin có tối đa 20 ảnh <!-- nguon: BR_ANH_TOI_DA --> |
| BR-09 | Chỉ duyệt, từ chối tin đang Chờ duyệt; yêu cầu sửa với lý do "Khác" bắt buộc ghi chú |
| BR-10 | Báo vi phạm được xác nhận đổi trạng thái tin: lừa đảo, rác, không phù hợp thì gỡ; đã cho thuê, đã bán thì đóng; sai thông tin, khác thì yêu cầu sửa; quản trị viên chọn lại được |
| BR-11 | Không báo vi phạm tin của mình; báo lại khi báo cáo cũ còn chờ thì bỏ qua |
| BR-12 | Chỉ khôi phục tin do quản trị viên gỡ hoặc đóng theo báo vi phạm. Tin bị gỡ khi đang chờ duyệt, do quản trị viên gỡ hoặc do khoá tài khoản, được khôi phục về Chờ duyệt; tin bị gỡ khi đang Đã duyệt và tin đóng theo báo vi phạm được khôi phục về Đã duyệt |
| BR-13 | Không tự khoá mình, không khoá quản trị viên; luôn còn ít nhất một quản trị viên; quản trị viên không có tin chưa đóng |
| BR-14 | Mỗi người lưu tối đa 20 bộ lọc <!-- nguon: BR_BO_LOC_TOI_DA -->, kể cả bộ lọc đang là nhu cầu |
| BR-15 | Nhu cầu chỉ được mở khi có khu vực (tỉnh, thành hoặc vòng bán kính) |
| BR-16 | Nhu cầu mở 30 ngày, nhắc một lần khi còn 3 ngày <!-- nguon: BR_HAN_NHU_CAU, BR_NHAC_NHU_CAU -->; hết hạn chỉ tắt chế độ mở; gia hạn tính từ lúc bấm |
| BR-17 | Nhu cầu chờ duyệt khi lời nhắn có liên kết, số điện thoại, thư điện tử, kênh liên lạc riêng, nội dung rao vặt, tài khoản chưa xác thực thư, hoặc mở quá 3 nhu cầu trong 24 giờ <!-- nguon: BR_DANG_DAY, BR_CUA_SO_DANG_DAY -->; không dấu hiệu thì duyệt ngay |
| BR-18 | Nhu cầu từng bị từ chối khi gửi lại luôn chờ duyệt; sửa lời nhắn đổi nội dung thì sàng lọc lại |
| BR-19 | Chỉ nhu cầu đã duyệt, còn hạn mới hiện cho người đăng tin |
| BR-20 | Tin khớp bộ lọc hoặc nhu cầu khi và chỉ khi thoả đúng điều kiện tìm kiếm công khai; chỉ xét tin đã duyệt |
| BR-21 | Gần khớp theo giá chỉ nới trần giá và trần tổng chi phí thêm 10% <!-- nguon: BR_GAN_KHOP -->, điều kiện khác phải khớp đủ |
| BR-22 | Lời mời hết hạn sau 14 ngày <!-- nguon: BR_HAN_LOI_MOI --> (suy ra khi đọc); mỗi người đăng gửi tối đa 30 lời mời <!-- nguon: BR_LOI_MOI_NGAY --> trong 24 giờ gần nhất; không mời lại cùng nhu cầu cho cùng tin, không mời nhu cầu của mình |
| BR-23 | Giá ưu đãi phải dương và thấp hơn giá đang đăng; khi nhận lời chỉ ghi vào yêu cầu xem nhà nếu vẫn thấp hơn giá hiện tại |
| BR-24 | Lời mời chỉ trả lời một lần; danh tính người tìm chỉ mở khi họ nhận lời |
| BR-25 | Mỗi người một yêu cầu xem nhà đang mở cho mỗi tin; không tự gửi cho tin của mình |
| BR-26 | Trợ lý AI chỉ sinh bộ lọc; điều kiện cứng loại tin, mong muốn mềm chỉ dùng xếp hạng |

### 2.2.6. Ràng buộc và giả định

Dữ liệu cho định giá và chỉ số giá là giá rao bán từ nguồn công khai, không phải giá giao dịch, và không có tin cho thuê, nên chức năng về giá chỉ áp dụng cho mua bán và mang tính tham khảo. Các dịch vụ bên thứ ba được dùng ở hạn mức miễn phí, nên hệ thống phải tự giới hạn tần suất (NFR-03) và chịu được lỗi dịch vụ ngoài (NFR-08, NFR-09). Hạ tầng triển khai được thiết kế cho chi phí thấp, phù hợp gói miễn phí của nhà cung cấp điện toán đám mây. Địa chỉ phải hỗ trợ đồng thời đơn vị hành chính cũ và mới sau sắp xếp năm 2025. Cuối cùng, người đăng tin chịu trách nhiệm về tính xác thực của tin; nền tảng kiểm soát chất lượng bằng kiểm duyệt và báo vi phạm, không thẩm định pháp lý.

## 2.3. Mô hình hoá ca sử dụng

### 2.3.1. Sơ đồ ca sử dụng tổng quát

Hình 2.2 là sơ đồ ca sử dụng tổng quát. Khung "Hệ thống BigFortune" là ranh giới hệ thống; 24 ca sử dụng (use case, UC) mang mã UC01 đến UC24, dùng thống nhất trong mọi sơ đồ và bảng sau. Nhờ quan hệ tổng quát hoá, các ca của Khách (UC01 đến UC05) cũng là ca của mọi thành viên. Hệ thống hẹn giờ khởi phát UC19.

![](hinh/so-do-2-2.png)

**Hình 2.2.** Sơ đồ ca sử dụng tổng quát của BigFortune

Các ca được phân rã theo sáu phân hệ ở mục 2.3.2 đến 2.3.7, trong đó «include» là hành vi luôn xảy ra cùng ca gốc, «extend» là hành vi tuỳ chọn, mũi tên chỉ về ca được mở rộng [3].

### 2.3.2. Phân hệ Tài khoản

Phân hệ ở Hình 2.3 gồm UC05 Đăng ký, đăng nhập, UC11 Quản lý hồ sơ và UC12 Xem thông báo. Đăng ký luôn kèm xác thực thư điện tử; đăng nhập được mở rộng bởi đăng nhập Google, đặt lại mật khẩu, làm mới phiên có xoay vòng token và đăng xuất mọi thiết bị.

![](hinh/so-do-2-3.png)

**Hình 2.3.** Sơ đồ ca sử dụng phân hệ Tài khoản

### 2.3.3. Phân hệ Tìm kiếm và trợ lý AI

Ở Hình 2.4, UC01 được mở rộng bởi lọc theo bản đồ và vùng đi lại, so sánh tin, xem tiện ích lân cận. UC02 «include» bước dịch câu thành bộ lọc và «include» chính UC01, tức trợ lý không có đường truy vấn riêng; KiGi mở rộng UC02. UC03 gồm ước tính giá và chỉ số giá; UC04 là xem toà nhà 3D.

![](hinh/so-do-2-4.png)

**Hình 2.4.** Sơ đồ ca sử dụng phân hệ Tìm kiếm và trợ lý AI

### 2.3.4. Phân hệ Đăng tin và quản lý bất động sản

Hình 2.5 có hai ca. UC13 Đăng tin gồm bốn bước; bước khai loại và vị trí «include» lưu nháp. Xem gợi ý giá (chỉ với tin bán) và AI viết tiêu đề, mô tả là hai phần mở rộng. UC14 Vòng đời tin gồm sửa, đẩy, đóng kèm lý do, mở lại và xem lịch sử kiểm duyệt.

![](hinh/so-do-2-5.png)

**Hình 2.5.** Sơ đồ ca sử dụng phân hệ Đăng tin

### 2.3.5. Phân hệ Nhu cầu và ghép đôi

Ở Hình 2.6, UC07 «include» bước tự kiểm tra dấu hiệu lạm dụng, được mở rộng bởi sửa lời nhắn và gia hạn. UC17 «include» xem nhu cầu khớp ở dạng ẩn danh; nhận lời và tạo yêu cầu xem nhà mở rộng UC09. Quản trị viên tham gia qua UC21.

![](hinh/so-do-2-6.png)

**Hình 2.6.** Sơ đồ ca sử dụng phân hệ Nhu cầu và ghép đôi

### 2.3.6. Phân hệ Tương tác và toà nhà

Hình 2.7 gom các tương tác quanh tin: UC06, UC08, UC10, UC15, UC16 và UC18.

![](hinh/so-do-2-7.png)

**Hình 2.7.** Sơ đồ ca sử dụng phân hệ Tương tác và toà nhà

### 2.3.7. Phân hệ Quản trị và kiểm duyệt

Ở Hình 2.8, UC20 Kiểm duyệt tin «include» xem chi tiết, lịch sử duyệt và ra quyết định có lý do; xử lý hàng loạt là phần mở rộng. UC22 có bốn kết cục mở rộng. UC23 gom thao tác quản lý người dùng và tin, UC24 là trang tổng quan.

![](hinh/so-do-2-8.png)

**Hình 2.8.** Sơ đồ ca sử dụng phân hệ Quản trị

### 2.3.8. Đặc tả các ca sử dụng trọng tâm

Mục này đặc tả tám ca thể hiện rõ nhất hai trụ cột và hoạt động kiểm duyệt, các ca còn lại ở Phụ lục A: Bảng 2.5 (UC01), Bảng 2.6 (UC02), Bảng 2.7 (KiGi, mở rộng UC02), Bảng 2.8 (UC13), Bảng 2.9 (UC07), Bảng 2.10 (UC17 và UC09), Bảng 2.11 (UC20) và Bảng 2.12 (UC03). Điểm chung của ba ca tìm kiếm là mô hình ngôn ngữ chỉ dịch câu thành bộ lọc, kết quả luôn đến từ truy vấn của UC01; hai ca UC17 và UC09 được đặc tả chung vì tạo thành một luồng liền mạch giữa hai tác nhân.


**Bảng 2.5.** Đặc tả ca sử dụng UC01 Tìm kiếm trên bản đồ và theo vùng đi lại

| Mục | Nội dung |
|---|---|
| Mã, tên | UC01 Tìm kiếm, xem tin trên bản đồ và theo vùng đi lại |
| Tác nhân | Khách (và mọi thành viên); dịch vụ bản đồ |
| Mô tả | Tìm tin đã duyệt theo bộ lọc, theo bán kính hoặc vùng đi lại, xem trên bản đồ và danh sách |
| Tiền điều kiện | Không cần đăng nhập |
| Hậu điều kiện | Hiển thị đúng các tin đã duyệt thoả bộ lọc; bộ lọc phản ánh trong địa chỉ trang |
| Luồng chính | (1) Chọn loại giao dịch, khu vực, giá, điều kiện khác. (2) Chọn điểm và bán kính, hoặc phương tiện và số phút để lấy vùng đi lại từ dịch vụ bản đồ. (3) Hệ thống truy vấn tin đã duyệt thoả điều kiện, trong bán kính hoặc vùng. (4) Trả danh sách phân trang, mặc định sắp theo khoảng cách khi có điểm gốc, kèm tổng số. (5) Xem trên bản đồ, bật lớp giá trên mét vuông, mở chi tiết hoặc đưa vào so sánh |
| Luồng thay thế, ngoại lệ | (3a) Vùng không hợp lệ: báo lỗi, không lọc theo vùng. (2a) Dịch vụ bản đồ không trả vùng: vẫn tìm theo bán kính, khu vực. (4a) Không có kết quả: báo để nới điều kiện |
| Quy tắc liên quan | BR-20, BR-26 |
| Yêu cầu liên quan | FR-01 đến FR-05, FR-09, FR-10 |

**Bảng 2.6.** Đặc tả ca sử dụng UC02 Tìm bằng ngôn ngữ tự nhiên

| Mục | Nội dung |
|---|---|
| Mã, tên | UC02 Tìm bằng trợ lý AI |
| Tác nhân | Khách (và mọi thành viên); mô hình ngôn ngữ lớn |
| Mô tả | Gõ nhu cầu bằng một câu tiếng Việt; hệ thống dựng bộ lọc, hiển thị điều kiện đã hiểu và kết quả |
| Tiền điều kiện | Chưa vượt giới hạn tần suất của trợ lý |
| Hậu điều kiện | Bộ lọc được áp lên trang tìm kiếm; người dùng thấy điều kiện đã hiểu và phần không hiểu |
| Luồng chính | (1) Gõ câu, ví dụ "phòng trọ dưới 5 triệu ở Bình Thạnh cho nuôi mèo". (2) Hệ thống gửi câu, danh sách khu vực hợp lệ và bộ lọc lần trước tới mô hình ngôn ngữ. (3) Kiểm tra từng trường, chuẩn hoá, bỏ điều kiện không hợp lệ. (4) Trả bộ lọc cứng, mong muốn mềm, điểm mốc, phần không hiểu. (5) Thực hiện UC01 với bộ lọc; mong muốn mềm chỉ xếp hạng. (6) Người dùng xem thẻ điều kiện và kết quả, sửa từng điều kiện |
| Luồng thay thế, ngoại lệ | (1a) Câu quá ngắn: từ chối, không gọi mô hình. (2a) Mô hình lỗi, quá thời gian chờ hoặc hết hạn mức: đề nghị dùng bộ lọc thường. (5a) Không có kết quả: giữ bộ lọc để nới |
| Quy tắc liên quan | BR-20, BR-26 |
| Yêu cầu liên quan | FR-06, FR-07 |

**Bảng 2.7.** Đặc tả ca sử dụng UC02.1 Trò chuyện giọng nói với KiGi

| Mục | Nội dung |
|---|---|
| Mã, tên | UC02.1 (mở rộng UC02) Trò chuyện giọng nói với KiGi |
| Tác nhân | Khách (và mọi thành viên); dịch vụ hội thoại giọng nói, mô hình ngôn ngữ lớn |
| Mô tả | Nói chuyện với linh vật KiGi; KiGi hỏi lại, đọc số tin khớp và đưa người dùng tới kết quả |
| Tiền điều kiện | Đã cấp quyền micro; chức năng giọng nói bật; chưa vượt giới hạn tạo phiên |
| Hậu điều kiện | Bộ lọc dựng từ hội thoại được áp lên trang tìm kiếm khi người dùng chọn xem |
| Luồng chính | (1) Bấm micro. (2) Hệ thống mở một phiên hội thoại giọng nói có thời hạn. (3) KiGi chào. (4) Người dùng nói nhu cầu. (5) Dịch vụ gọi công cụ cập nhật nhu cầu; hệ thống chạy bước dịch câu của UC02 và đếm số tin khớp. (6) KiGi đọc số tin, hỏi bù điều kiện thiếu. (7) Người dùng chọn xem; chuyển sang trang tìm kiếm với bộ lọc đã dựng |
| Luồng thay thế, ngoại lệ | (2a) Chức năng tắt hoặc vượt giới hạn: đề nghị dùng trợ lý gõ. (5a) Không có tin khớp: KiGi gợi ý nới điều kiện. (3a) Hết thời lượng phiên: kết nối đóng, mở phiên mới |
| Quy tắc liên quan | BR-20, BR-26 |
| Yêu cầu liên quan | FR-08 |

**Bảng 2.8.** Đặc tả ca sử dụng UC13 Đăng tin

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

**Bảng 2.9.** Đặc tả ca sử dụng UC07 Đăng nhu cầu

| Mục | Nội dung |
|---|---|
| Mã, tên | UC07 Đăng nhu cầu cho chủ nhà mời |
| Tác nhân | Người tìm nhà |
| Mô tả | Mở một bộ lọc cho chủ nhà có tin phù hợp nhìn thấy ở dạng ẩn danh, kèm lời nhắn, để nhận lời mời |
| Tiền điều kiện | Đã đăng nhập; chưa đạt số bộ lọc tối đa |
| Hậu điều kiện | Nhu cầu được lưu với trạng thái Đã duyệt hoặc Chờ duyệt kèm lý do; một lần mở được ghi nhận |
| Luồng chính | (1) Chọn điều kiện, bật "Mở cho chủ nhà mời", viết lời nhắn, gửi. (2) Hệ thống kiểm tra có khu vực. (3) Đếm số lần mở gần đây, sàng lọc lời nhắn và trạng thái xác thực thư. (4) Không có dấu hiệu: duyệt ngay, đặt hạn mở, hiện cho chủ tin khớp. (5) Báo số tin và số chủ nhà đang khớp |
| Luồng thay thế, ngoại lệ | (2a) Không có khu vực: yêu cầu chọn tỉnh, thành hoặc vòng bán kính. (4a) Có dấu hiệu hoặc từng bị từ chối: chuyển Chờ duyệt kèm lý do, tiếp tục ở UC21. (1a) Sửa lời nhắn đổi nội dung: quay lại bước 3. (1b) Gia hạn: hạn tính lại từ lúc bấm |
| Quy tắc liên quan | BR-14 đến BR-19 |
| Yêu cầu liên quan | FR-18, FR-19 |

**Bảng 2.10.** Đặc tả ca sử dụng UC17 và UC09 Mời và phản hồi lời mời

| Mục | Nội dung |
|---|---|
| Mã, tên | UC17 Gửi lời mời; UC09 Trả lời lời mời |
| Tác nhân | Người đăng tin (UC17), Người tìm nhà (UC09) |
| Mô tả | Người đăng tin xem nhu cầu khớp tin và mời; người tìm nhà nhận hoặc từ chối |
| Tiền điều kiện | Tin đang hiển thị; có nhu cầu đã duyệt, còn hạn khớp tin |
| Hậu điều kiện | Lời mời Đã nhận lời kèm một yêu cầu xem nhà, hoặc Đã từ chối |
| Luồng chính | (1) Người đăng tin mở danh sách nhu cầu khớp của một tin. (2) Hệ thống kiểm từng nhu cầu đang mở bằng chính điều kiện tìm kiếm của nó, trả danh sách ẩn danh kèm lý do khớp, gồm khớp đủ và gần khớp theo giá. (3) Chọn nhu cầu, viết lời nhắn, tuỳ chọn giá ưu đãi, gửi. (4) Hệ thống kiểm hạn mức và tính hợp lệ, tạo lời mời Chờ trả lời, thông báo người tìm. (5) Người tìm nhận lời kèm lời nhắn, thời gian xem mong muốn. (6) Lời mời chuyển Đã nhận lời, tạo yêu cầu xem nhà, ghi giá ưu đãi nếu còn hiệu lực, thông báo chủ tin; từ đây chủ tin thấy tên, số điện thoại người tìm |
| Luồng thay thế, ngoại lệ | (4a) Vượt số lời mời trong ngày, mời trùng, nhu cầu của chính mình, tin không còn khớp hoặc giá ưu đãi không thấp hơn giá đăng: từ chối kèm lý do. (5a) Từ chối: lời mời Đã từ chối, danh tính không mở. (5b) Lời mời quá hạn hoặc đã trả lời: từ chối thao tác. (6a) Tin không còn hiển thị: báo chủ nhà có thể đã cho thuê |
| Quy tắc liên quan | BR-19 đến BR-24 |
| Yêu cầu liên quan | FR-20, FR-21, FR-23 |

**Bảng 2.11.** Đặc tả ca sử dụng UC20 Kiểm duyệt tin

| Mục | Nội dung |
|---|---|
| Mã, tên | UC20 Kiểm duyệt tin |
| Tác nhân | Quản trị viên |
| Mô tả | Xem tin chờ duyệt và quyết định duyệt, yêu cầu sửa hoặc từ chối với lý do có cấu trúc |
| Tiền điều kiện | Đăng nhập vai quản trị viên; có tin Chờ duyệt |
| Hậu điều kiện | Tin chuyển Đã duyệt, Cần chỉnh sửa hoặc Bị từ chối; sự kiện kiểm duyệt được ghi kèm vòng duyệt; người đăng được báo; hàng đợi mọi quản trị viên cập nhật |
| Luồng chính | (1) Mở hàng đợi tin chờ duyệt. (2) Chọn tin, xem chi tiết và lịch sử các vòng trước. (3) Chọn duyệt. (4) Hệ thống kiểm tin vẫn Chờ duyệt, chuyển Đã duyệt, ghi thời điểm công khai và sự kiện. (5) Thông báo người đăng kèm số nhu cầu đang khớp, cập nhật hàng đợi của quản trị viên khác |
| Luồng thay thế, ngoại lệ | (3a) Yêu cầu sửa hoặc từ chối: chọn lý do từ danh sách, lý do "Khác" bắt buộc ghi chú; người đăng sửa và gửi lại theo UC14. (3b) Xử lý hàng loạt. (4a) Tin đã được người khác xử lý: báo xung đột, không đổi trạng thái |
| Quy tắc liên quan | BR-03, BR-09 |
| Yêu cầu liên quan | FR-30, FR-23 |

**Bảng 2.12.** Đặc tả ca sử dụng UC03 Định giá

| Mục | Nội dung |
|---|---|
| Mã, tên | UC03 Định giá tham khảo, xem chỉ số giá |
| Tác nhân | Khách (và mọi thành viên); dịch vụ định giá |
| Mô tả | Nhập thông số bất động sản bán, nhận giá ước tính kèm khoảng giá, độ tin cậy, mặt bằng giá khu vực |
| Tiền điều kiện | Chưa vượt giới hạn tần suất định giá |
| Hậu điều kiện | Kết quả hiển thị; không lưu dữ liệu |
| Luồng chính | (1) Chọn tỉnh, quận, phường, loại hình, nhập diện tích, số phòng, đặc điểm khác. (2) Hệ thống kiểm dữ liệu vào. (3) Gửi yêu cầu tới dịch vụ định giá. (4) Nhận giá ước tính, khoảng thấp – cao, độ tin cậy, giá trên mét vuông, mặt bằng khu vực, cỡ mẫu. (5) Hiển thị kết quả kèm lưu ý giá tham khảo dựa trên giá rao bán |
| Luồng thay thế, ngoại lệ | (2a) Dữ liệu không hợp lệ: từ chối kèm thông báo. (3a) Dịch vụ không phản hồi: chờ tối đa 5 giây <!-- nguon: TO_DINH_GIA --> rồi trả "chưa có giá tham khảo"; nếu đang ngắt mạch sau lỗi kết nối thì trả ngay, không gọi dịch vụ; chức năng khác không bị ảnh hưởng. (1a) Xem chỉ số giá: chọn khu vực, hiển thị chuỗi chỉ số theo thời gian |
| Quy tắc liên quan | Ràng buộc phạm vi ở mục 2.2.6 |
| Yêu cầu liên quan | FR-24, FR-26 |

### 2.3.9. Truy vết yêu cầu chức năng sang ca sử dụng

Bảng 2.13 ánh xạ mỗi yêu cầu chức năng sang ca sử dụng hiện thực nó; mọi yêu cầu có ít nhất một ca. Bảng là cột đầu của ma trận truy vết đầy đủ ở Chương 6.

**Bảng 2.13.** Truy vết yêu cầu chức năng sang ca sử dụng

| Yêu cầu | Ca sử dụng | Yêu cầu | Ca sử dụng |
|---|---|---|---|
| FR-01 đến FR-05 | UC01 | FR-21 | UC09 |
| FR-06, FR-07 | UC02 | FR-22 | UC10 |
| FR-08 | UC02 (UC02.1) | FR-23 | UC12; phát sinh trong UC09, UC17, UC20 |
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

## 2.4. Mô hình lớp lĩnh vực

Mô hình lớp lĩnh vực biểu diễn khái niệm nghiệp vụ và quan hệ giữa chúng, chưa quan tâm tới cách hiện thực [2]. Mô hình chia thành nhóm người dùng, tài sản, tin đăng ở Hình 2.9 và nhóm tương tác quanh tin đăng ở Hình 2.10.

Ý tưởng cốt lõi của Hình 2.9 là tách tài sản khỏi tin đăng. Asset là bất động sản thật (căn nhà, toà nhà) với địa chỉ, diện tích, số tầng, vị trí và mặt bằng phục vụ dựng 3D; Listing là một lần rao tài sản đó, mang giá, trạng thái, nội dung, lý do đóng. Một tài sản được rao nhiều lần theo thời gian (bội số `1` – `0..*`), và một tin rao cả tài sản hoặc một căn AssetUnit (bội số `0..1`), vì vậy BR-01 được phát biểu trên "bất động sản hoặc căn" chứ không trên tin. Hai đối tượng giá trị (value object) không có định danh riêng: Address lưu song song địa chỉ cũ và mã đơn vị hành chính mới; ListingTerms gom số tháng cọc, giá điện, nước, phí dịch vụ và nội quy, trong đó phí dịch vụ, gửi xe và internet cộng thành chi phí cố định hàng tháng mà FR-04 dùng để lọc. Một tin có tối đa 20 ảnh <!-- nguon: BR_ANH_TOI_DA -->, thể hiện bằng bội số `0..20`.

![](hinh/so-do-2-9.png)

**Hình 2.9.** Sơ đồ lớp lĩnh vực: người dùng, tài sản và tin đăng

Ở Hình 2.10, mỗi lớp nằm giữa lớp người dùng và Listing là một kiểu tương tác. SavedSearch đóng hai vai: bộ lọc đã lưu khi bật nhận thư, nhu cầu khi bật chế độ mở cho chủ nhà (có lời nhắn, hạn mở, trạng thái duyệt); đây là cơ sở mô hình của định nghĩa "khớp" duy nhất. ListingInvitation gắn với một tin, một nhu cầu và khi được nhận lời thì tạo đúng một ListingInquiry (bội số `0..1` – `0..1`), nối hai lối vào của quy trình xem nhà. ListingModerationEvent ghi từng sự kiện kiểm duyệt cùng số vòng; DemandOpening ghi mỗi lần mở nhu cầu, phục vụ BR-17 kể cả khi nhu cầu đã bị xoá; ListingView ghi lượt xem bằng giá trị băm thay cho địa chỉ IP, đáp ứng NFR-07.

![](hinh/so-do-2-10.png)

**Hình 2.10.** Sơ đồ lớp lĩnh vực: tương tác quanh tin đăng

## 2.5. Mô hình phân tích Boundary – Control – Entity

Mô hình Boundary – Control – Entity chia trách nhiệm của một nhóm ca sử dụng cho lớp biên (giao tiếp với tác nhân, hệ thống ngoài), lớp điều khiển (điều phối ca, chứa quy tắc) và lớp thực thể (dữ liệu sống lâu) [2]. Tác nhân chỉ nói với lớp biên, lớp biên chỉ gọi lớp điều khiển, chỉ lớp điều khiển chạm tới lớp thực thể.

Hình 2.11 áp dụng cho nhóm đăng tin và kiểm duyệt (UC13, UC14, UC20). Lớp biên gồm Trang Đăng tin bốn bước, Trang Tin của tôi, Trang Duyệt tin, Cổng dịch vụ định giá và Cổng mô hình ngôn ngữ. Lớp điều khiển (viết tắt ĐK) gồm ĐK gợi ý giá, ĐK viết tin bằng AI, ĐK đăng tin (nháp, gửi duyệt, BR-01), ĐK kiểm duyệt và ĐK thông báo. Lớp thực thể gồm Asset, Listing, ListingImage, ListingModerationEvent, Notification. ĐK thông báo được dùng chung bởi đăng tin và kiểm duyệt; hệ thống ngoài chỉ được chạm tới qua lớp biên riêng.

![](hinh/so-do-2-11.png)

**Hình 2.11.** Lớp phân tích nhóm Đăng tin và kiểm duyệt

Hình 2.12 áp dụng cho nhóm nhu cầu và ghép đôi (UC07, UC09, UC17, UC21). Lớp biên gồm Trang Nhu cầu và lời mời, Ô ghép đôi ở Tin của tôi, Trang Duyệt nhu cầu. Lớp điều khiển gồm ĐK nhu cầu, ĐK sàng lọc nội dung rác (spam), ĐK ghép đôi, ĐK duyệt nhu cầu, ĐK thông báo. Lớp thực thể gồm SavedSearch (vai nhu cầu), DemandOpening, Listing, ListingInvitation, ListingInquiry, Notification. ĐK sàng lọc nội dung rác là lớp điều khiển riêng, không phụ thuộc thực thể nào, nên cùng quy tắc BR-17, BR-18 được dùng khi đăng mới, sửa lời nhắn và gia hạn.

![](hinh/so-do-2-12.png)

**Hình 2.12.** Lớp phân tích nhóm Nhu cầu và ghép đôi

## 2.6. Luồng hoạt động nghiệp vụ

Các sơ đồ hoạt động chi tiết hoá những luồng nhiều bước của quy trình ở Hình 2.1.

Hình 2.13 là luồng đăng tin với ba làn Người đăng tin, Hệ thống, Quản trị viên. Với tin cho cả bất động sản, BR-01 được kiểm lúc gửi duyệt chứ không lúc tạo: bản nháp không hiện ra ngoài nên được có nhiều bản, chỉ khi hiển thị công khai mới cần bảo đảm một tin đang sống. Với tin cho một căn, tin thứ hai bị chặn ngay khi tạo, kể cả ở dạng bản nháp, vì mỗi căn trên mô hình toà nhà chỉ gắn với một tin.

![](hinh/so-do-2-13.png)

**Hình 2.13.** Sơ đồ hoạt động đăng tin

Hình 2.14 là luồng đăng nhu cầu và sàng lọc. Điểm rẽ nhánh "có dấu hiệu hoặc từng bị từ chối" quyết định nhu cầu được duyệt ngay với hạn 30 ngày <!-- nguon: BR_HAN_NHU_CAU --> hay chờ quản trị viên. Khi quản trị viên duyệt, hạn được tính lại từ lúc duyệt; khi bị từ chối, người tìm sửa và gửi lại, luồng luôn quay về chờ duyệt theo BR-18.

![](hinh/so-do-2-14.png)

**Hình 2.14.** Sơ đồ hoạt động đăng nhu cầu và sàng lọc

Hình 2.15 là luồng xử lý báo vi phạm: hệ thống chặn tự báo và báo trùng (BR-11), quản trị viên kết luận theo bốn nhánh của BR-10, ba nhánh xác nhận vi phạm hội tụ ở bước thông báo chủ tin kèm lý do.

![](hinh/so-do-2-15.png)

**Hình 2.15.** Sơ đồ hoạt động xử lý báo vi phạm

Hình 2.16 là luồng của Hệ thống hẹn giờ. Mỗi sáng, tác vụ thứ nhất đóng tin đã hiển thị quá 60 ngày <!-- nguon: BR_HAN_TIN --> và ghi lý do để chủ tin mở lại được. Tác vụ thứ hai xử lý hạn nhu cầu (nhắc nhu cầu đã duyệt sắp hết hạn, tắt chế độ mở với nhu cầu đã hết hạn), rồi với từng bộ lọc bật nhận thư tìm tin mới kể từ lần kiểm trước và gửi thư tóm tắt. Việc tìm tin mới dùng đúng điều kiện tìm kiếm công khai (BR-20), nên tin được báo luôn xuất hiện khi người dùng bấm vào xem. Hai tác vụ dọn ảnh đã xoá và phiên hết hạn chạy theo lịch riêng.

![](hinh/so-do-2-16.png)

**Hình 2.16.** Sơ đồ hoạt động tác vụ định kỳ

## 2.7. Vòng đời đối tượng

Sơ đồ trạng thái giúp kiểm tra mọi chuyển trạng thái đều có sự kiện kích hoạt và không có trạng thái ngõ cụt. Hình 2.17 mô tả vòng đời tin đăng với sáu trạng thái. Sửa tin đã duyệt đưa về Chờ duyệt (BR-03) để không thể qua duyệt bằng nội dung hợp lệ rồi thay nội dung khác; mở lại tin đã đóng đưa về Bản nháp (BR-04) vì giá và ngày trống có thể đã cũ. Cần chỉnh sửa (thiếu chi tiết) khác Bị từ chối (vi phạm), song cả hai đều cho sửa và gửi lại. Quản trị viên gỡ được tin Đã duyệt hoặc Chờ duyệt, và khoá tài khoản cũng gỡ các tin này về Bị từ chối; báo vi phạm được xác nhận tác động trực tiếp lên tin (BR-10). Khôi phục, thủ công hay khi mở khoá tài khoản, đưa tin về trạng thái trước lúc bị gỡ: tin bị gỡ khi đang chờ duyệt quay lại hàng đợi Chờ duyệt để không lên trang công khai khi chưa ai duyệt, tin bị gỡ khi đang hiển thị và tin đóng theo báo vi phạm về Đã duyệt (BR-12). Tự chuyển "đẩy tin" trên Đã duyệt bị giới hạn 24 giờ <!-- nguon: BR_DAY_TIN --> một lần.

![](hinh/so-do-2-17.png)

**Hình 2.17.** Sơ đồ trạng thái tin đăng

Hình 2.18 gồm bốn máy trạng thái. Yêu cầu xem nhà có bốn trạng thái Mới, Đã liên hệ, Đã xem, Đã đóng; chủ tin đặt trạng thái tự do, không ràng buộc thứ tự, mũi tên trên sơ đồ chỉ đường đi thường gặp. Người hỏi được báo khi yêu cầu chuyển sang Đã liên hệ, Đã xem hoặc Đã đóng. Lời mời có Chờ trả lời, Đã nhận lời, Đã từ chối và Hết hạn; Hết hạn là trạng thái suy ra khi đọc sau 14 ngày <!-- nguon: BR_HAN_LOI_MOI --> không trả lời, không cần lưu hay tác vụ định kỳ. Báo vi phạm đi từ Chờ xử lý sang Đã xử lý hoặc Bị bỏ qua. Duyệt nhu cầu có Đã duyệt, Chờ duyệt, Bị từ chối; nhu cầu không có dấu hiệu bất thường vào thẳng Đã duyệt, sửa lời nhắn có dấu hiệu đưa về Chờ duyệt, nhu cầu bị từ chối khi sửa hoặc gia hạn luôn quay về Chờ duyệt.

![](hinh/so-do-2-18.png)

**Hình 2.18.** Sơ đồ trạng thái yêu cầu xem nhà, lời mời, báo vi phạm và duyệt nhu cầu

## 2.8. Tiểu kết

Chương 2 đã chỉ ra ba điểm nghẽn của quy trình hiện tại, đề xuất quy trình theo hai trụ cột tìm kiếm và kết nối hai chiều, rồi xác định 35 yêu cầu chức năng, 13 yêu cầu phi chức năng có tiêu chí đo, 26 quy tắc nghiệp vụ truy vết được tới mã nguồn (Phụ lục F); mô hình hoá 24 ca sử dụng trong sáu phân hệ, đặc tả tám ca trọng tâm và lập bảng truy vết yêu cầu sang ca sử dụng. Các mô hình lớp lĩnh vực, Boundary – Control – Entity, hoạt động và trạng thái thống nhất ở một nguyên tắc: chỉ có một định nghĩa "khớp" giữa tin đăng và nhu cầu, dùng chung cho tìm kiếm, trợ lý AI, thư báo tin mới và ghép đôi. Chương 3 chuyển các mô hình này thành kiến trúc, thiết kế lớp, dữ liệu và giao diện, kèm các quyết định công nghệ.
