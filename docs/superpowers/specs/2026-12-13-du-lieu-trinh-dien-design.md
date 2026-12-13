# Làm lại bộ dữ liệu trình diễn cho buổi bảo vệ 30/12 — thiết kế ngắn

## Vì sao

Buổi bảo vệ tốt nghiệp ngày 30/12/2026 chạy trên trang thật https://app.vohoangtuan.id.vn.
Hội đồng cần thấy một sàn tin đăng **đang sống**: tìm ở khu vực nào, loại hình nào cũng có kết quả
hợp lý, không chỉ chạy đúng một kịch bản.

Hiện trạng (đo ngày 13/12):

- `ListingExpiryJob` tự đóng tin sau **60 ngày** hiển thị. Bộ dữ liệu tạo khoảng 04/10, ngày đăng
  rải tới 55 ngày trước đó, nên tin hết hạn dần: máy dev 65/169 tin đã đóng (53 tin ngày 02/12);
  trang thật còn **35 tin công khai (5 bán, 30 thuê)**, số còn lại hết hạn trong khoảng 13–25/12 →
  tới 30/12 gần như trống.
- Nhu cầu tìm nhà mở cho chủ nhà có hạn **30 ngày** (`DemandExpiry`); seeder đặt hạn 2–28 ngày.
  Máy dev hiện **0 nhu cầu đang mở** → Nhịp cầu và ghép đôi trống.
- Lệch: 101/169 tin ở TP.HCM; nhiều quận không còn tin công khai (Q4, Q12, Bình Chánh, Sơn Trà,
  Đống Đa, Thuận An…); tin thuê gấp đôi tin bán.
- Giá/diện tích nhìn chung hợp lý — không đụng.

## Mục tiêu

- Khoảng **150 tin**, khoảng **120 tin công khai**.
- Bán/thuê trên tin công khai xấp xỉ **45/55**.
- Theo tỉnh/thành: TP.HCM ~55%, Hà Nội ~20%, Bình Dương ~13%, Đà Nẵng ~12%.
- Mỗi quận/huyện có trong danh mục địa điểm có **ít nhất 2 tin công khai**.
- Khoảng **15%** tin ở các trạng thái khác (chờ duyệt, cần sửa, bị từ chối, nháp, đã đóng) — đủ
  cho khu quản trị và trang chủ tin, không lấn tin công khai.
- Không tin công khai nào hết hạn trước 30/12; mọi nhu cầu mở cho chủ nhà còn mở vào 30/12, vài
  nhu cầu nằm trong cửa sổ "sắp hết hạn" để trình diễn nút Gia hạn.

## Không làm

- Không đổi giá, công thức giá, địa điểm thật, tài khoản demo, toà nhà 3D, mẫu nội dung tin, các
  kịch bản có sẵn (nhu cầu, lời mời, báo vi phạm, tài khoản bị khoá).
- Không đổi `ListingExpiryJob` hay `DemandExpiry` — chúng là nghiệp vụ thật, dữ liệu phải sống được
  với chúng.
- Không đụng `SeedCorpusController` (corpus đo truy hồi).

## Hướng làm

Các hướng đã cân nhắc:

1. **Sửa bộ sinh (`ShowcaseCatalog` + `ShowcaseSeeder`), tạo lại ở máy rồi chép lên RDS** — chọn.
   Tất định, có test giữ phân bổ, dùng lại đường chép dữ liệu đã chạy ngày 12/12.
2. Sửa thẳng dữ liệu trên RDS bằng SQL (dời ngày, mở lại tin) — nhanh nhưng không sửa được lệch
   phân bổ, và lần tạo lại sau lại hỏng y như cũ.
3. Tắt/kéo dài hạn tin trên môi trường thật — bị loại: đổi nghiệp vụ để che dữ liệu.

Cụ thể:

- **Ngày đăng:** tin nguyên căn đăng trong khoảng 1–35 ngày trước lúc tạo (trước đây 1–55); căn
  trong toà nhà giữ 1–25 ngày.
- **Hạn nhu cầu:** 4–30 ngày kể từ lúc tạo (trước đây 2–28).
- **Trạng thái tin nguyên căn:** chu kỳ 40 thay cho 20 — 2 chờ duyệt, 1 nháp, 1 cần sửa, 1 bị từ
  chối, 2 đã đóng trên mỗi 40 tin (≈17,5%); lý do đóng vẫn đủ các loại.
- **Số lượng theo loại hình / địa điểm:** chỉnh `Specs` (số tin và danh sách địa điểm) để đạt
  phân bổ ở trên; toà nhà 3D giữ nguyên.
- **Test** trên danh mục (không cần cơ sở dữ liệu) giữ các mục tiêu: tỉ lệ bán/thuê, tỉ lệ tỉnh,
  mỗi quận ≥ 2 tin công khai, ngày đăng ≤ 35 ngày, hạn nhu cầu 4–30 ngày.

## Đưa lên trang thật (bước vận hành, cần người dùng đồng ý lúc làm)

Tạo lại bộ dữ liệu ở máy dev (`POST api/dev/showcase`) rồi chép đè lên RDS bằng script chép dữ
liệu đã dùng ngày 12/12. Làm vào **26–27/12** để nhu cầu ngắn hạn nhất vẫn còn mở ngày 30/12.
Việc chép đè xoá mọi thay đổi làm trên trang thật từ 12/12 (ví dụ khoá admin@kgs.local) — làm lại
sau khi chép.

## Để người làm tự quyết

Danh sách địa điểm cụ thể cho từng loại hình và số tin từng `Spec`, miễn đạt mục tiêu và hợp lẽ
thường (kho xưởng ở vùng ven/KCN, biệt thự ở khu cao cấp, phòng trọ gần trường/KCN).

## Mở rộng (13/12, người dùng duyệt): ~190 tin, 8 tỉnh/thành

Sau khi xem trang thật (50 tin, dồn về TP.HCM), người dùng muốn tổng 150–200 tin. Chốt:

- Thêm 4 tỉnh/thành, mỗi nơi 2 địa điểm có thật: **Hải Phòng** (Ngô Quyền, Lê Chân),
  **Cần Thơ** (Ninh Kiều, Cái Răng), **Khánh Hòa** (Nha Trang — ven biển Trần Phú và Vĩnh Hải),
  **Đồng Nai** (Biên Hòa — Tân Mai và Long Bình). Hệ số giá ước theo mặt bằng chung từng nơi
  (không phải số liệu khảo sát).
- ~150 tin nguyên căn + căn toà nhà ≈ 190 tin, ~160 công khai.
- Tỉ lệ công khai toàn trang dự kiến: TP.HCM ~45%, Hà Nội ~17%, Đà Nẵng ~11%, Bình Dương ~9%,
  4 tỉnh mới ~18%; bán/thuê ~45/55; mỗi quận ≥ 2 tin công khai.
- Không thêm nhu cầu tìm nhà ở tỉnh mới (Nhịp cầu cần ≥ 3 người cùng khu).
- Hải Phòng dùng cách chọn pháp lý như Hà Nội (sổ đỏ phổ biến ở miền Bắc).
