# Làm lại giao diện Trang chủ, trợ lý gõ chữ và KiGi — thiết kế

Ngày: 13/12/2026 · Nhánh: `final_bctn_bigfortune` · Người dùng đã đồng ý ("Đồng ý cả hai").

## Mục đích

1. Trang chủ bớt "giống trang do AI dựng": bỏ các mẫu trang trí quen thuộc và nói thẳng điểm riêng
   của BigFortune là **tổng chi phí mỗi tháng**.
2. Trợ lý gõ chữ ở trang Tìm nhà thành một cuộc trò chuyện thật: người dùng thấy câu mình hỏi và
   câu trợ lý trả lời. Điều kiện chỉ hiện một lần.
3. KiGi (giọng nói) có khung riêng, nút nói rõ ràng, lịch sử hội thoại và thời gian còn lại của phiên.

## Ràng buộc

- Chỉ đổi giao diện. Không đổi API, không đổi cấu hình AWS, không thêm thư viện.
- Giữ nguyên luồng: trợ lý vẫn chỉ dựng bộ lọc. KiGi vẫn đi qua `search-intent` và hai công cụ
  `cap_nhat_nhu_cau` và `mo_ket_qua`.
- Không bịa số liệu: ví dụ tổng chi phí ở Trang chủ lấy từ **một tin thật đang hiển thị**. Câu trả
  lời của trợ lý chỉ nêu số căn mà trang thật sự đếm được.
- Giữ chế độ giảm chuyển động của KiGi. Giữ hỗ trợ bàn phím (tab, Esc đóng khung).
- Giữ các định danh trong mã. Chú thích và tên test bằng tiếng Việt.

## 1. Trang chủ (`routes/index.tsx`)

| Phần | Hiện tại | Sau khi sửa |
|---|---|---|
| Nhãn mở đầu | Nhãn bo tròn có ✨ "Tìm nhà bằng một câu — trợ lý AI hiểu tiếng Việt" | Bỏ |
| Tiêu đề | Hai câu, câu sau màu xanh | Một câu, một màu, nói về tổng chi phí. Ví dụ: "Thuê nhà, biết trước mỗi tháng trả bao nhiêu." Câu chữ cuối cùng do người dùng chốt |
| Nền | Lưới mờ + hai quầng màu | Nền phẳng màu nền trang |
| Ô tìm | Tab "Hỏi trợ lý AI" ✨ · nút "Tìm với AI" ✨ | Tab "Mô tả bằng lời" · "Theo khu vực", nút "Tìm". Bỏ toàn bộ icon lấp lánh |
| Dòng "Giọng nói được xử lý bởi Google Gemini" | Nằm cạnh nút | Giữ, chuyển vào khung KiGi (mục 3) |
| `LiveStats` (322 / 38 / 36) | Ba con số lớn dưới ô tìm | Bỏ khối. Gộp thành một dòng chữ nhỏ dưới ô tìm: "322 tin đang hiển thị ở 38 quận" |
| `HeroShowcase` | Ảnh lớn + 2 ảnh nhỏ + thẻ giá | Thay bằng **thẻ tách chi phí** của một tin thật: ảnh nhỏ + giá thuê + từng khoản cố định (phí dịch vụ, internet, gửi xe…) = "Tổng cố định", kèm dòng "Chưa gồm điện, nước theo mức dùng". Đây chính là khối "Mỗi tháng bạn trả" của trang chi tiết, tách thành thành phần dùng chung. Chọn trong các tin cho thuê mới nhất tin có `totalMonthlyCost - price` lớn nhất, rồi gọi API chi tiết của tin đó để lấy từng khoản. Bấm vào mở tin |
| `PropertyTypes` | Hàng icon trong vòng tròn | Giữ (đây là điều hướng thật), bỏ vòng tròn nền, chỉ còn icon + chữ |
| `LatestListings` | Lưới tin | Giữ |
| `Showcase3D` | Nhãn "Mô hình 3D" + nền chuyển màu | Bỏ nhãn, bỏ chuyển màu, giữ nội dung |
| `HotAreas` | Thẻ xếp hạng #1–#8 có thanh tiến độ | Danh sách liên kết hai cột: tên quận · tỉnh · số tin |
| Khối "Không muốn tự lục tìm?" | Nhãn "Chủ nhà sẽ mời bạn" + 6 thẻ số | Bỏ nhãn. Thẻ số đổi thành danh sách dòng |
| `WhyKgs` | 3 thẻ icon-tiêu đề-mô tả + 2 thẻ công cụ | Bỏ 3 thẻ (thẻ tách chi phí ở đầu trang đã nói điều này). Giữ hai liên kết Định giá và Chỉ số giá thành một hàng |
| Chân trang | "Nền tảng … tích hợp AI." | "Tìm nhà theo tổng chi phí." |
| Lời văn chung | Rất nhiều dấu "—" | Viết lại thành câu ngắn, ít gạch ngang |

## 2. Trợ lý gõ chữ ở trang Tìm nhà (`components/public/AssistantBar.tsx`)

- **Lượt hội thoại.** Mỗi lần gửi thêm một lượt gồm hai dòng:
  - bong bóng "Bạn" chứa câu đã gõ;
  - dòng trả lời của trợ lý, dựng từ dữ liệu có sẵn:
    - có kết quả: "Có 12 căn khớp."
    - không có căn nào: "Chưa có căn nào khớp. Thử bỏ bớt một điều kiện ở dưới."
    - có phần không hiểu: "Mình chưa áp dụng được: …"
  - Số căn lấy từ `totalCount` của trang, truyền vào `AssistantBar`.
- **Lịch sử.** Lượt mới nhất luôn hiện. Các lượt cũ thu gọn sau nút "Xem N lượt trước". Bấm "Làm lại"
  thì xoá lịch sử. Lịch sử chỉ sống trong trang, không lưu.
- **Điều kiện chỉ hiện một lần.** Bỏ hàng chip "Trợ lý hiểu là". Hàng chip bộ lọc bên dưới là nơi
  duy nhất xem và gỡ điều kiện. Chip "ưu tiên" và chip vị trí (neo) chuyển xuống hàng đó, có kiểu
  riêng để phân biệt. Khối "không có kết quả" không lặp lại chip nữa mà trỏ lên hàng chip.
- **Giải thích.** Dòng chữ 11 px chuyển vào biểu tượng (i) cạnh hàng chip.
- **Ô nhập.** Bỏ icon ✨. Gợi ý chữ ngắn, không bị cắt: "Ví dụ: rẻ hơn chút, đổi sang Quận 3".

## 3. KiGi — trò chuyện giọng nói

**Mở ra ở đâu.** Bấm "Nói với KiGi" mở một khung riêng, không bung trong ô tìm nữa:
- Máy tính: hộp thoại giữa màn hình, rộng khoảng 480 px.
- Điện thoại: ngăn trượt từ dưới lên, cao khoảng 85% màn hình.
- Đóng khung (nút X, Esc, bấm ra ngoài) = kết thúc phiên.

**Bố cục từ trên xuống:**
1. Đầu khung: "KiGi" · đồng hồ thời gian còn lại của phiên (tính từ `expiresAt`, chuyển màu cảnh
   báo khi còn dưới 1 phút) · nút đóng.
2. Lịch sử hội thoại: bong bóng KiGi (trái) và Bạn (phải), cuộn được, tự cuộn xuống lượt mới. Câu
   đang nói dở hiện mờ, chốt lại khi hết lượt. Hook `useGeminiLive` thêm mảng `turns` (chỉ trong
   bộ nhớ, không gửi về máy chủ).
3. Thẻ "KiGi đã hiểu": các chip điều kiện, cập nhật mỗi khi công cụ chạy.
4. Khu điều khiển:
   - nút micro tròn lớn ở giữa, có vòng sáng theo trạng thái (đang nghe: vòng theo âm lượng; đang
     nghĩ: chấm chạy; đang nói: sóng nhẹ);
   - dòng chữ trạng thái dưới nút ("Chạm để nói", "Đang nghe… chạm để gửi"…);
   - linh vật KiGi thu nhỏ, đặt cạnh tên ở đầu khung.
5. Chân khung:
   - nút chính "Xem 12 căn", chỉ hiện khi đã có số căn;
   - nút phụ "Đăng nhu cầu này";
   - dòng "Giọng nói được xử lý bởi Google Gemini".

**Khi lỗi.** Câu lỗi hiện thành bong bóng KiGi, kèm nút "Gõ thay": đóng khung và đặt con trỏ vào ô
tìm. Từ chối quyền micro thì giữ cách cũ (thông báo + đưa về ô gõ).

**Không đổi:** cách cấp phiên, giới hạn tần suất, báo cáo sử dụng, hai công cụ.

## Kiểm thử

- Hàm thuần (vitest):
  - dựng câu trả lời của trợ lý từ (số căn, phần chưa hiểu);
  - tính thời gian còn lại từ `expiresAt`;
  - chọn tin có nhiều khoản phí nhất cho thẻ tách chi phí;
  - gom lượt hội thoại trong `useGeminiLive`.
  Tất cả viết test trước.
- Trình duyệt: trang chủ ở 1366 px và 375 px không tràn ngang. Trợ lý gõ chữ: hỏi hai lượt, lịch sử
  đúng, chip không lặp. KiGi: mở/đóng khung, Esc, đồng hồ.
- Một phiên KiGi thật để xác nhận lịch sử và đồng hồ (tốn một lượt Gemini).

## Ngoài phạm vi

Không đổi trang Tìm nhà ngoài thanh trợ lý, không đổi khu quản trị, không đổi màu thương hiệu và phông chữ.
