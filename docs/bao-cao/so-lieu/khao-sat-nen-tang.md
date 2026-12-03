# Khảo sát tính năng các nền tảng bất động sản

Ngày truy cập: 03/12/2026. Phương pháp: cả 5 nền tảng được mở như trang công khai thông thường bằng trình duyệt Microsoft Edge điều khiển bằng Playwright (không đăng nhập, không bấm chấp nhận cookie, không điền hay gửi biểu mẫu, không tạo tài khoản). Với alonhadat.com.vn và rightmove.co.uk, nội dung ghi nhận là văn bản hiển thị của trang sau khi tải và, ở một chỗ có nêu rõ, thuộc tính trong mã nguồn trang; không dùng công cụ tải trang riêng. Ba nền tảng còn lại chỉ tải được trang chặn. Với Rightmove, các dòng bên dưới là nội dung trang công khai (nhãn, liên kết, thẻ) chứ không phải thao tác trên giao diện: không bấm hay mở tính năng nào. Không ghi số người dùng hay thị phần vì không trang nào được truy cập công bố số liệu đó.

Quy ước giá trị: `Có` là thấy phần tử giao diện (hoặc văn bản của chính nền tảng) mô tả tính năng; `Không thấy` là đã xem các trang liệt kê ở cột URL mà không thấy tính năng; `Không truy cập được` là trang chặn truy cập tự động bằng bước xác minh nên không quan sát được, và không cố vượt qua bước đó.

Ghi chú các chú thích trong ô: `(chưa xác nhận)` là thấy dấu hiệu của tính năng nhưng chưa mở hay dùng để xác nhận; `(chưa mở)` là thấy nhãn hoặc liên kết của tính năng nhưng không mở nó; `(có biểu tượng …, chưa xác định)` là thấy biểu tượng liên quan nhưng chưa xác định được có đúng là tính năng của tiêu chí hay không. Một ô `Không thấy` có chú thích có thể nêu dấu hiệu đã thấy nhưng không xác nhận được.

## Bảng tổng hợp

| Tiêu chí | batdongsan.com.vn | nhatot.com | alonhadat.com.vn | zillow.com | rightmove.co.uk |
|---|---|---|---|---|---|
| 1. Lọc đa tiêu chí | Không truy cập được | Không truy cập được | Có | Không truy cập được | Có |
| 2. Tìm trên bản đồ | Không truy cập được | Không truy cập được | Không thấy | Không truy cập được | Có |
| 3. Tìm theo vùng/thời gian di chuyển | Không truy cập được | Không truy cập được | Không thấy | Không truy cập được | Không thấy |
| 4. Định giá tự động | Không truy cập được | Không truy cập được | Không thấy | Không truy cập được | Có |
| 5. Trợ lý AI/hội thoại | Không truy cập được | Không truy cập được | Không thấy | Không truy cập được | Có (chưa mở) |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không truy cập được | Không truy cập được | Có (chưa xác nhận) | Không truy cập được | Không thấy |
| 7. Minh bạch tổng chi phí thuê | Không truy cập được | Không truy cập được | Không thấy | Không truy cập được | Không thấy |
| 8. Xem toà nhà 3D | Không truy cập được | Không truy cập được | Không thấy | Không truy cập được | Không thấy (có biểu tượng tham quan ảo, chưa xác định) |

## Chi tiết từng nền tảng

### batdongsan.com.vn (trong nước)

- URL thử truy cập: https://batdongsan.com.vn/ và https://batdongsan.com.vn/nha-dat-ban (03/12/2026).
- Kết quả: cả hai trang trả mã 403 và hiển thị trang "Thực hiện xác minh bảo mật" thay cho nội dung. Không vượt qua bước xác minh.
- Cả 8 tiêu chí: `Không truy cập được`.

### nhatot.com (trong nước)

- URL thử truy cập: https://www.nhatot.com/ và https://www.nhatot.com/mua-ban-bat-dong-san (03/12/2026).
- Kết quả: cả hai trang trả mã 403 và hiển thị trang "Thực hiện xác minh bảo mật". Không vượt qua bước xác minh.
- Cả 8 tiêu chí: `Không truy cập được`.

### alonhadat.com.vn (trong nước)

URL quan sát (03/12/2026): https://alonhadat.com.vn/, https://alonhadat.com.vn/nha-dat/can-ban.html, https://alonhadat.com.vn/nha-dat/cho-thue.html.

| Tiêu chí | Giá trị | Bằng chứng / trang đã xem |
|---|---|---|
| 1. Lọc đa tiêu chí | Có | Biểu mẫu tìm kiếm trên trang chủ có các ô chọn loại tin, loại bất động sản, tỉnh/thành, quận/huyện, phường/xã, đường/phố, hướng, diện tích, mức giá |
| 2. Tìm trên bản đồ | Không thấy | Đã xem 3 trang trên; không có liên kết hay nút bản đồ trong văn bản hiển thị |
| 3. Tìm theo vùng/thời gian di chuyển | Không thấy | Đã xem 3 trang trên; bộ lọc chỉ theo đơn vị hành chính, không có lựa chọn thời gian di chuyển |
| 4. Định giá tự động | Không thấy | Đã xem 3 trang trên; không có mục định giá |
| 5. Trợ lý AI/hội thoại | Không thấy | Đã xem 3 trang trên; không có khung hội thoại hay mục trợ lý |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Có (chưa xác nhận) | Ô "Loại tin" của biểu mẫu tìm kiếm có lựa chọn "Cần mua" và "Cần thuê" bên cạnh "Cần bán" và "Cho thuê" (xem chú thích 1) |
| 7. Minh bạch tổng chi phí thuê | Không thấy | Đã xem https://alonhadat.com.vn/ và https://alonhadat.com.vn/nha-dat/cho-thue.html (danh sách tin cho thuê); trang `can-ban.html` là trang bán nên không dùng cho tiêu chí này (chỉ dùng cho các tiêu chí khác); chỉ thấy giá thuê và diện tích, không có mục chi phí phát sinh. Chưa mở trang chi tiết từng tin |
| 8. Xem toà nhà 3D | Không thấy | Đã xem 3 trang trên; không có phần tử xem 3D hay 360 độ |

### zillow.com (quốc tế)

- URL thử truy cập: https://www.zillow.com/ và https://www.zillow.com/homes/for_rent/ (03/12/2026).
- Kết quả: cả hai trang trả mã 403 và hiển thị bước xác nhận "Press & Hold" chống bot. Không vượt qua bước xác minh.
- Cả 8 tiêu chí: `Không truy cập được`.

### rightmove.co.uk (quốc tế)

URL quan sát (03/12/2026): https://www.rightmove.co.uk/, https://www.rightmove.co.uk/property-to-rent.html, https://www.rightmove.co.uk/property-to-rent/find.html?locationIdentifier=REGION%5E87490&channel=RENT (kết quả thuê tại London).

| Tiêu chí | Giá trị | Bằng chứng / trang đã xem |
|---|---|---|
| 1. Lọc đa tiêu chí | Có | Trang kết quả thuê hiển thị nút "Filters", các mục giá, số phòng ngủ tối thiểu/tối đa và mục sắp xếp theo giá, ngày đăng (chỉ ghi nhận các mục hiển thị, không thao tác) |
| 2. Tìm trên bản đồ | Có | Trang kết quả có nút "Map view" |
| 3. Tìm theo vùng/thời gian di chuyển | Không thấy | Đã xem 3 trang trên; không thấy lựa chọn thời gian di chuyển hay vẽ vùng tìm kiếm |
| 4. Định giá tự động | Có | Trang chủ có mục "Instant online valuation" (mô tả là cách nhanh để biết giá trị nhà của người dùng) |
| 5. Trợ lý AI/hội thoại | Có (chưa mở) | Thanh tìm kiếm trên trang chủ có thẻ "AI Search" cạnh "Classic" (xem chú thích 2) |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không thấy | Đã xem 3 trang trên; không có mục đăng nhu cầu thuê/mua, chỉ có lưu tìm kiếm và tạo cảnh báo (yêu cầu đăng nhập) |
| 7. Minh bạch tổng chi phí thuê | Không thấy | Trang kết quả chỉ hiển thị giá theo tháng hoặc tuần cho từng tin; không có mục tổng chi phí; trang https://www.rightmove.co.uk/property-to-rent.html có hướng dẫn về chi phí thuê nhưng là bài viết, không phải tính toán trên tin đăng |
| 8. Xem toà nhà 3D | Không thấy (có biểu tượng tham quan ảo, chưa xác định) | Một số tin trên trang kết quả có biểu tượng với nhãn "Property has virtual tour" (nhãn nằm trong thuộc tính của mã nguồn trang, không phải chữ hiển thị); chưa xác định được đây là mô hình 3D toà nhà hay ảnh 360 độ nên không tính là `Có` (xem chú thích 3) |

## Chú thích về các phán đoán chưa chắc chắn

1. alonhadat.com.vn: chỉ quan sát lựa chọn loại tin "Cần mua"/"Cần thuê" ở biểu mẫu tìm kiếm; không mở trang đăng tin (cần đăng nhập) nên không xác nhận được quy trình đăng nhu cầu và việc chủ nhà tiếp cận như thế nào.
2. rightmove.co.uk: chỉ thấy thẻ "AI Search", không mở để dùng nên không đánh giá được hình thức hội thoại.
3. rightmove.co.uk: nhãn virtual tour chỉ đọc được từ thuộc tính trong mã nguồn trang kết quả; không mở tin để xem nội dung, nên kết luận tiêu chí 8 của Rightmove là tạm thời.
4. Các trang của Rightmove được mở như trang công khai thông thường, không đăng nhập. Điều khoản của Rightmove hạn chế việc thu thập nội dung tự động; khảo sát này chỉ tải 3 trang công khai, không thu thập hàng loạt và không lưu dữ liệu nào ngoài các ghi chú trong tệp này.

## Tóm tắt

Trong 5 nền tảng, 3 nền tảng (batdongsan.com.vn, nhatot.com, zillow.com) chặn truy cập tự động nên cả 8 tiêu chí ở các nền tảng đó là `Không truy cập được`. Trên 2 nền tảng quan sát được, lọc đa tiêu chí xuất hiện ở 2/2; tìm trên bản đồ và định giá tự động ở 1/2 (cùng một nền tảng, Rightmove); trợ lý AI/hội thoại ở 1/2 nhưng mới thấy nhãn, chưa mở; đăng nhu cầu ở 1/2 nhưng chưa xác nhận (mới thấy lựa chọn "Cần mua/Cần thuê" trong biểu mẫu tìm kiếm). Tìm theo vùng/thời gian di chuyển và minh bạch tổng chi phí thuê chưa thấy ở nền tảng nào (0/2); xem toà nhà 3D chưa thấy ở nền tảng nào (0/2) nhưng tạm thời, vì Rightmove có biểu tượng tham quan ảo chưa xác định. Kết quả chỉ phản ánh các trang công khai đã xem ở ngày truy cập, không kết luận cho toàn bộ chức năng của từng nền tảng.
