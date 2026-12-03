# Khảo sát tính năng các nền tảng bất động sản

Ngày truy cập: 03/12/2026. Phương pháp (lần 1): cả 5 nền tảng được mở như trang công khai thông thường bằng trình duyệt Microsoft Edge điều khiển bằng Playwright (không đăng nhập, không bấm chấp nhận cookie, không điền hay gửi biểu mẫu, không tạo tài khoản). Với alonhadat.com.vn và rightmove.co.uk, nội dung ghi nhận là văn bản hiển thị của trang sau khi tải và, ở một chỗ có nêu rõ, thuộc tính trong mã nguồn trang; không dùng công cụ tải trang riêng. Ở lần 1, ba nền tảng còn lại chỉ tải được trang chặn. Với Rightmove, các dòng bên dưới là nội dung trang công khai (nhãn, liên kết, thẻ) chứ không phải thao tác trên giao diện: không bấm hay mở tính năng nào. Không ghi số người dùng hay thị phần vì không trang nào được truy cập công bố số liệu đó. Bổ sung (lần 2, cùng ngày): ba nền tảng bị chặn ở lần 1 (batdongsan.com.vn, nhatot.com, zillow.com) được mở lại bằng trình duyệt tích hợp của ứng dụng như một phiên duyệt thông thường; lý do lần 1 bị chặn còn lần 2 thì không (khác trình duyệt và phiên) không được xác định; ở lần 2 các trang liệt kê tải bình thường và không hiện bước xác minh nào, nên không có bước xác minh nào bị vượt qua; trang duy nhất vẫn trả trang chặn (trang mô tả Zestimate của zillow.com) được ghi `chưa xác nhận` và dừng ở đó. Chi tiết từng nền tảng ghi rõ trang nào mở được, trang nào bị chặn (xem chú thích 6).

Quy ước giá trị: `Có` là thấy phần tử giao diện (hoặc văn bản của chính nền tảng) mô tả tính năng; `Không thấy` là đã xem các trang liệt kê trong phần chi tiết của nền tảng (dòng URL hoặc cột bằng chứng) mà không thấy tính năng; `Không truy cập được` (dùng ở lần 1) là trang chặn truy cập tự động bằng bước xác minh nên không quan sát được, và không cố vượt qua bước đó.

Ghi chú các chú thích trong ô: `(chưa xác nhận)` là thấy dấu hiệu của tính năng nhưng chưa mở hay dùng để xác nhận; `(chưa mở)` là thấy nhãn hoặc liên kết của tính năng nhưng không mở nó; `(có biểu tượng …, chưa xác định)` là thấy biểu tượng liên quan nhưng chưa xác định được có đúng là tính năng của tiêu chí hay không. `(chưa quan sát được tin)` là trang đã mở nhưng không hiển thị tin đăng nào, nên tính năng ở mức tin đăng không quan sát được. Một ô `Không thấy` có chú thích có thể nêu dấu hiệu đã thấy nhưng không xác nhận được.

## Bảng tổng hợp

| Tiêu chí | batdongsan.com.vn | nhatot.com | alonhadat.com.vn | zillow.com | rightmove.co.uk |
|---|---|---|---|---|---|
| 1. Lọc đa tiêu chí | Có | Có | Có | Có | Có |
| 2. Tìm trên bản đồ | Có | Không thấy | Không thấy | Có | Có |
| 3. Tìm theo vùng/thời gian di chuyển | Không thấy | Không thấy | Không thấy | Có (chưa mở) | Không thấy |
| 4. Định giá tự động | Không thấy | Không thấy | Không thấy | Có (chưa xác nhận) | Có |
| 5. Trợ lý AI/hội thoại | Không thấy | Không thấy | Không thấy | Không thấy | Có (chưa mở) |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không thấy | Không thấy | Có (chưa xác nhận) | Không thấy | Không thấy |
| 7. Minh bạch tổng chi phí thuê | Không thấy | Không thấy | Không thấy | Không thấy (chưa quan sát được tin) | Không thấy |
| 8. Xem toà nhà 3D | Không thấy | Không thấy | Không thấy | Không thấy (chưa quan sát được tin) | Không thấy (có biểu tượng tham quan ảo, chưa xác định) |

## Chi tiết từng nền tảng

### batdongsan.com.vn (trong nước)

- Lần 1 (Playwright): https://batdongsan.com.vn/ và https://batdongsan.com.vn/nha-dat-ban trả mã 403 kèm trang "Thực hiện xác minh bảo mật"; không vượt qua.
- Lần 2 (trình duyệt tích hợp của ứng dụng, phiên duyệt thông thường, không đăng nhập, không bấm chấp nhận cookie): https://batdongsan.com.vn/ và https://batdongsan.com.vn/nha-dat-cho-thue-tp-hcm tải bình thường, không gặp bước xác minh (03/12/2026).

| Tiêu chí | Giá trị | Bằng chứng / trang đã xem |
|---|---|---|
| 1. Lọc đa tiêu chí | Có | Trang tin cho thuê TP.HCM có nút "Lọc" và các mục "Loại nhà đất", "Khoảng giá", "Diện tích" |
| 2. Tìm trên bản đồ | Có | Trang tin cho thuê có mục "Bản đồ" / "Xem bản đồ" |
| 3. Tìm theo vùng/thời gian di chuyển | Không thấy | Đã xem trang chủ và trang tin cho thuê; không thấy lựa chọn thời gian di chuyển hay vẽ vùng |
| 4. Định giá tự động | Không thấy | Đã xem 2 trang trên; không thấy mục định giá |
| 5. Trợ lý AI/hội thoại | Không thấy | Đã xem 2 trang trên; không thấy khung hội thoại hay mục trợ lý |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không thấy | Đã xem 2 trang trên; chỉ thấy "Nhận email tin mới" (cảnh báo tin mới cho người tìm), không phải đăng nhu cầu để chủ nhà tiếp cận |
| 7. Minh bạch tổng chi phí thuê | Không thấy | Danh sách tin chỉ hiển thị giá thuê theo tháng và diện tích |
| 8. Xem toà nhà 3D | Không thấy | Đã xem 2 trang trên; không thấy mục 3D hay 360 độ |

### nhatot.com (trong nước)

- Lần 1 (Playwright): https://www.nhatot.com/ và https://www.nhatot.com/mua-ban-bat-dong-san trả mã 403 kèm trang "Thực hiện xác minh bảo mật"; không vượt qua.
- Lần 2 (trình duyệt tích hợp của ứng dụng, phiên duyệt thông thường, không đăng nhập): https://www.nhatot.com/thue-bat-dong-san-tp-ho-chi-minh tải bình thường, không gặp bước xác minh (03/12/2026).

| Tiêu chí | Giá trị | Bằng chứng / trang đã xem |
|---|---|---|
| 1. Lọc đa tiêu chí | Có | Trang thuê bất động sản TP.HCM có nút "Lọc" và các mục "Loại hình BĐS", "Giá thuê", "Đăng bởi", lọc theo quận/huyện |
| 2. Tìm trên bản đồ | Không thấy | Đã xem trang trên; không thấy mục bản đồ |
| 3. Tìm theo vùng/thời gian di chuyển | Không thấy | Bộ lọc chỉ theo đơn vị hành chính |
| 4. Định giá tự động | Không thấy | Không thấy mục định giá trên trang trên |
| 5. Trợ lý AI/hội thoại | Không thấy | Chỉ thấy mục "Liên hệ" (liên kết tới trang trò chuyện với người đăng), không phải trợ lý tìm kiếm |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không thấy | Chỉ thấy nút "Lưu tìm kiếm" (lưu bộ lọc cho người tìm), không thấy cơ chế để chủ nhà tiếp cận nhu cầu |
| 7. Minh bạch tổng chi phí thuê | Không thấy | Danh sách tin chỉ hiển thị giá thuê |
| 8. Xem toà nhà 3D | Không thấy | Không thấy mục 3D hay 360 độ |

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

- Lần 1 (Playwright): https://www.zillow.com/ và https://www.zillow.com/homes/for_rent/ trả mã 403 kèm bước "Press & Hold"; không vượt qua.
- Lần 2 (trình duyệt tích hợp của ứng dụng, phiên duyệt thông thường, không đăng nhập): https://www.zillow.com/homes/for_rent/ tải được (03/12/2026); https://www.zillow.com/z/zestimate/ trả mã 403 ("Access to this page has been denied") — dừng, không vượt qua.

| Tiêu chí | Giá trị | Bằng chứng / trang đã xem |
|---|---|---|
| 1. Lọc đa tiêu chí | Có | Trang tin thuê có các mục "Price", "Beds & baths", "Filters" |
| 2. Tìm trên bản đồ | Có | Trang tin thuê hiển thị bản đồ với nút phóng to/thu nhỏ |
| 3. Tìm theo vùng/thời gian di chuyển | Có (chưa mở) | Bản đồ có nút "Draw" (vẽ vùng tìm kiếm); không thao tác nên chưa xác nhận cách dùng; không thấy lựa chọn thời gian di chuyển |
| 4. Định giá tự động | Có (chưa xác nhận) | Chân trang của trang https://www.zillow.com/homes/for_rent/ có liên kết "About Zestimates"; trang giải thích trả 403 nên chưa mở được (xem chú thích 5) |
| 5. Trợ lý AI/hội thoại | Không thấy | Trên trang tin thuê không thấy khung hội thoại hay mục trợ lý tìm kiếm |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không thấy | Chỉ thấy "Save search" (lưu tìm kiếm cho người tìm) |
| 7. Minh bạch tổng chi phí thuê | Không thấy (chưa quan sát được tin) | Trang https://www.zillow.com/homes/for_rent/ trả 0 tin cho khu vực mặc định nên không xem được thẻ tin; không thấy mục tổng chi phí ở phần còn lại của trang |
| 8. Xem toà nhà 3D | Không thấy (chưa quan sát được tin) | Trang https://www.zillow.com/homes/for_rent/ trả 0 tin cho khu vực mặc định nên không xem được thẻ tin; không thấy mục 3D ở phần còn lại của trang |

### rightmove.co.uk (quốc tế)

URL quan sát (03/12/2026): https://www.rightmove.co.uk/, https://www.rightmove.co.uk/property-to-rent.html, https://www.rightmove.co.uk/property-to-rent/find.html?locationIdentifier=REGION%5E87490&channel=RENT (kết quả thuê tại London).

| Tiêu chí | Giá trị | Bằng chứng / trang đã xem |
|---|---|---|
| 1. Lọc đa tiêu chí | Có | Trang kết quả thuê hiển thị nút "Filters", các mục giá, số phòng ngủ tối thiểu/tối đa và mục sắp xếp theo giá, ngày đăng (chỉ ghi nhận các mục hiển thị, không thao tác) |
| 2. Tìm trên bản đồ | Có | Trang kết quả có nút "Map view" |
| 3. Tìm theo vùng/thời gian di chuyển | Không thấy | Đã xem 3 trang trên; không thấy lựa chọn thời gian di chuyển hay vẽ vùng tìm kiếm |
| 4. Định giá tự động | Có | Trang chủ có mục "Instant online valuation" (mô tả là cách nhanh để biết giá trị nhà của người dùng); đây là công cụ định giá dành cho chủ nhà/người bán, được tính cho tiêu chí "định giá tự động" vì tiêu chí không giới hạn ở phía người tìm |
| 5. Trợ lý AI/hội thoại | Có (chưa mở) | Thanh tìm kiếm trên trang chủ có thẻ "AI Search" cạnh "Classic" (xem chú thích 2) |
| 6. Đăng nhu cầu cho chủ nhà tiếp cận | Không thấy | Đã xem 3 trang trên; không có mục đăng nhu cầu thuê/mua, chỉ có lưu tìm kiếm và tạo cảnh báo |
| 7. Minh bạch tổng chi phí thuê | Không thấy | Trang kết quả chỉ hiển thị giá theo tháng hoặc tuần cho từng tin; không có mục tổng chi phí; trang https://www.rightmove.co.uk/property-to-rent.html có hướng dẫn về chi phí thuê nhưng là bài viết, không phải tính toán trên tin đăng |
| 8. Xem toà nhà 3D | Không thấy (có biểu tượng tham quan ảo, chưa xác định) | Một số tin trên trang kết quả có biểu tượng với nhãn "Property has virtual tour" (nhãn nằm trong thuộc tính của mã nguồn trang, không phải chữ hiển thị); chưa xác định được đây là mô hình 3D toà nhà hay ảnh 360 độ nên không tính là `Có` (xem chú thích 3) |

## Chú thích về các phán đoán chưa chắc chắn

1. alonhadat.com.vn: chỉ quan sát lựa chọn loại tin "Cần mua"/"Cần thuê" ở biểu mẫu tìm kiếm; không mở trang đăng tin nên không xác nhận được quy trình đăng nhu cầu và việc chủ nhà tiếp cận như thế nào.
2. rightmove.co.uk: chỉ thấy thẻ "AI Search", không mở để dùng nên không đánh giá được hình thức hội thoại.
3. rightmove.co.uk: nhãn virtual tour chỉ đọc được từ thuộc tính trong mã nguồn trang kết quả; không mở tin để xem nội dung, nên kết luận tiêu chí 8 của Rightmove là tạm thời.
4. Các trang của Rightmove được mở như trang công khai thông thường, không đăng nhập. Khảo sát không đối chiếu văn bản điều khoản sử dụng của Rightmove; chỉ tải 3 trang công khai, không thu thập hàng loạt và không lưu dữ liệu nào ngoài các ghi chú trong tệp này.
5. zillow.com: chỉ thấy liên kết "About Zestimates" ở chân trang; trang mô tả trả 403 khi mở bằng trình duyệt tích hợp, không vượt qua, nên tiêu chí 4 của Zillow là chưa xác nhận.
6. Lần khảo sát thứ hai (batdongsan.com.vn, nhatot.com, zillow.com) dùng trình duyệt tích hợp của ứng dụng như một phiên duyệt thông thường, chỉ mở các trang liệt kê ở trên, không đăng nhập, không điền biểu mẫu và không thu thập hàng loạt.

## Tóm tắt

Sau hai lần khảo sát, cả 5 nền tảng đều quan sát được ít nhất một phần (riêng trang mô tả định giá của zillow.com bị chặn). Lọc đa tiêu chí có ở 5/5 nền tảng. Tìm trên bản đồ có ở 3/5 (batdongsan.com.vn, zillow.com, rightmove.co.uk). Tìm theo vùng có ở 1/5 nhưng chưa mở (công cụ vẽ vùng của zillow.com); không nền tảng nào cho thấy tìm theo thời gian di chuyển. Định giá tự động có ở 2/5 (rightmove.co.uk; zillow.com chưa xác nhận). Trợ lý AI có ở 1/5 nhưng chưa mở (rightmove.co.uk). Đăng nhu cầu cho chủ nhà tiếp cận có ở 1/5 nhưng chưa xác nhận (alonhadat.com.vn); các nền tảng còn lại chỉ có lưu tìm kiếm hoặc nhận thông báo tin mới dành cho người tìm. Minh bạch tổng chi phí thuê: 0/5 (zillow.com chưa quan sát được ở mức tin đăng). Xem toà nhà 3D: 0/5, trong đó rightmove.co.uk có biểu tượng tham quan ảo chưa xác định và zillow.com chưa quan sát được ở mức tin đăng. Kết quả chỉ phản ánh các trang công khai đã liệt kê vào ngày truy cập.
