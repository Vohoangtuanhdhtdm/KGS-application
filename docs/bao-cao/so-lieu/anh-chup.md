# Ảnh chụp giao diện và biểu đồ thực nghiệm

Ảnh giao diện chụp bằng Playwright điều khiển Microsoft Edge, khổ 1440×900, và được chụp lại ngày 03/12/2026 sau khi tên hiển thị đổi sang BigFortune. Hai môi trường:

- Môi trường phát triển (`gd-01` đến `gd-16`): web `http://localhost:8081`, API `https://localhost:7129`, dịch vụ ML cổng 8000, CSDL phát triển có dữ liệu trình diễn. Chỉ điều hướng, không gửi biểu mẫu nào; các màn cần đăng nhập dùng tài khoản quản trị thử nghiệm, màn hình đăng nhập không được chụp.
- Môi trường đánh giá (`gd-17` đến `gd-20`): web `http://localhost:8082`, API `http://localhost:5298`, CSDL `bigfortune_eval` (dữ liệu mô phỏng), ML cổng 8000, SMTP chặn. Dùng hai tài khoản thử nghiệm `@bigfortune.test` (chủ nhà và người tìm nhà) tạo qua màn hình đăng ký; dữ liệu trong ảnh (tin, nhu cầu, lời mời, yêu cầu xem nhà, toà nhà) là dữ liệu mô phỏng do chính các tài khoản này tạo ra. Ảnh dùng ảnh tin sinh bằng mã (hình chuyển màu), không phải ảnh thật.

## Ảnh giao diện

| Tệp | Đường dẫn | Nhóm FR | Nội dung | Ngày |
|---|---|---|---|---|
| `hinh/gd-01-trang-chu.png` | `/` | Tìm kiếm | Trang chủ: ô trợ lý AI, nút nói với KiGi, thống kê tin | 03/12/2026 |
| `hinh/gd-02-tim-kiem-bo-loc.png` | `/tin-dang` | Tìm kiếm | Danh sách và bản đồ chia đôi, bảng bộ lọc mở với hai điều kiện (căn hộ, từ 2 phòng tắm) | 03/12/2026 |
| `hinh/gd-03-ban-do-ban-kinh.png` | `/tin-dang` | Tìm kiếm | Tìm quanh vị trí trong bán kính 3 km: vòng tròn trên bản đồ, khoảng cách ghi trên từng tin | 03/12/2026 |
| `hinh/gd-04-vung-isochrone.png` | `/tin-dang` | Tìm kiếm | Vùng đi lại 15 phút bằng xe máy (isochrone) và bộ chọn cách đi, số phút | 03/12/2026 |
| `hinh/gd-05-lop-gia-m2.png` | `/tin-dang` | Hỗ trợ quyết định | Lớp giá thuê mỗi m² theo ô lưới, chú giải năm mức màu | 03/12/2026 |
| `hinh/gd-06-tro-ly-ai-go-cau.png` | `/` | Tìm kiếm | Trợ lý AI: câu mô tả gõ vào ô trước khi gửi | 03/12/2026 |
| `hinh/gd-06b-tro-ly-ai-ket-qua.png` | `/tin-dang` | Tìm kiếm | Kết quả trợ lý AI: các điều kiện được hiểu thành chip bộ lọc | 03/12/2026 |
| `hinh/gd-07-kigi.png` | `/` | Tìm kiếm | KiGi đã kết nối và chào, chờ người dùng bấm để nói (thiết bị micro giả của trình duyệt kiểm thử, không có giọng nói thật) | 03/12/2026 |
| `hinh/gd-08-so-sanh.png` | `/so-sanh` | Hỗ trợ quyết định | Bảng so sánh ba tin: giá, tổng chi phí tháng, giá mỗi m², diện tích | 03/12/2026 |
| `hinh/gd-09-chi-tiet-tong-chi-phi.png` | trang chi tiết tin (`/tin-dang/<slug>`) | Hỗ trợ quyết định | Chi tiết tin, mục chi phí và điều kiện thuê: tổng chi phí cố định mỗi tháng. Ảnh cắt cột trái để không lộ khối liên hệ | 03/12/2026 |
| `hinh/gd-10-chi-tiet-tien-ich-xung-quanh.png` | trang chi tiết tin (`/tin-dang/<slug>`) | Hỗ trợ quyết định | Chi tiết tin, mục vị trí: vùng đi bộ 15 phút, sáu nhóm tiện ích quanh đây, thẻ toà nhà 3D | 03/12/2026 |
| `hinh/gd-11-toa-nha-3d.png` | trang chi tiết tin (`/tin-dang/<slug>`), hộp thoại 3D | Kết nối | Toà nhà 3D: chọn tầng, chú giải trạng thái, thẻ tin của căn đang chọn; mọi căn đều trống. Chụp lại sau PR #86 ở môi trường đánh giá (xem ghi chú cuối bảng): khối sàn tầng 2 nằm gọn trong khung toà nhà | 10/12/2026 |
| `hinh/gd-12-dang-nhu-cau.png` | `/nhu-cau` (hộp thoại) | Kết nối | Biểu mẫu đăng nhu cầu tìm nhà, chưa gửi | 03/12/2026 |
| `hinh/gd-13-nhu-cau-loi-moi.png` | `/nhu-cau` | Kết nối | Trang nhu cầu của tôi và lời mời xem nhà, ở trạng thái trống vì tài khoản quản trị không có nhu cầu | 03/12/2026 |
| `hinh/gd-14-dinh-gia.png` | `/dinh-gia` | Hỗ trợ quyết định | Định giá: khoảng giá ước tính, độ tin cậy, mặt bằng quận (Bình Thạnh, 60 m²) | 03/12/2026 |
| `hinh/gd-15-chi-so-gia.png` | `/chi-so-gia` | Hỗ trợ quyết định | Chỉ số giá theo tuần toàn quốc. Nhãn trục tung của biểu đồ hiển thị đúng (98 đến 108) sau khi sửa lỗi | 03/12/2026 |
| `hinh/gd-15b-chi-so-gia-so-sanh-quan.png` | `/chi-so-gia` | Hỗ trợ quyết định | Bảng so sánh các quận theo mức thay đổi chỉ số | 03/12/2026 |
| `hinh/gd-16-kiem-duyet.png` | `/admin/listings` | Quản trị | Hàng đợi duyệt tin đăng với số tin theo trạng thái; tên người đăng được che | 03/12/2026 |
| `hinh/gd-17-dang-tin-goi-y-gia.png` | `/dang-tin` (bước 2) | Hỗ trợ quyết định | Biểu mẫu đăng tin loại Bán (căn hộ 70 m², 2 phòng ngủ, Quận 7) với ô giá tham khảo AVM đã tính: khoảng giá, độ tin cậy, mặt bằng khu vực. Chưa gửi tin. Dữ liệu mô phỏng | 03/12/2026 |
| `hinh/gd-18-yeu-cau-xem-nha.png` | `/yeu-cau` | Kết nối | Trang yêu cầu xem nhà của chủ nhà, có 1 yêu cầu từ người tìm nhà thử nghiệm; dòng thư điện tử của người gửi được che. Dữ liệu mô phỏng | 03/12/2026 |
| `hinh/gd-19-loi-moi-co-du-lieu.png` | `/nhu-cau` | Kết nối | Trang nhu cầu của người tìm nhà: 1 nhu cầu đang mở (khớp 267 căn của 9 chủ nhà) và 1 lời mời xem nhà từ chủ nhà; thanh đầu trang chỉ còn một mục "Tìm nhà" (PR #86). Dữ liệu mô phỏng | 10/12/2026 |
| `hinh/gd-20-quan-ly-toa-nha.png` | `/toa-nha` | Kết nối | Trang quản lý toà nhà của chủ nhà, có 1 khu trọ (5 tầng, 16 căn) tạo bằng giao diện. Dữ liệu mô phỏng | 03/12/2026 |

Ghi chú chụp lại ngày 10/12/2026 (sau PR #86): `gd-11` và `gd-19` chụp lại ở môi trường đánh giá (web 8082, API 5298, `bigfortune_eval`), cùng khổ 1440×900, Playwright. Dữ liệu dựng qua API bằng tài khoản thử nghiệm `anh-*@bigfortune.test` mới: một toà văn phòng 12 tầng, 2 sàn mỗi tầng từ tầng 2, khung chữ nhật 30 × 20 m xoay −12° như toà Lê Thánh Tôn của bộ trình diễn, 3 tin căn đã duyệt; trạng thái đang dùng/đang sửa của một số căn đặt bằng SQL trên `bigfortune_eval`; một tin phòng trọ Quận 7, một nhu cầu mở và một lời mời. Ô "Căn trống" trong ảnh hiện 22/22, chưa phản ánh trạng thái đặt bằng SQL ngay trước khi chụp (đối chiếu mã ngày 11/12/2026: máy chủ không lưu đệm phản hồi này; trang được mở lại cùng địa chỉ có `#toa-nha-3d` nên nhiều khả năng không tải lại, và giao diện giữ dữ liệu cũ trong 60 giây). Tên trong ảnh là tên tài khoản thử nghiệm ("Người tìm thử nghiệm", "Chủ nhà thử nghiệm"), không có tên người thật; ảnh tin là ảnh chuyển màu sinh bằng mã.

### Màn hình chưa chụp

- Ghép đôi: trạng thái đã nhận lời của lời mời xem nhà (hai bên trao đổi thông tin liên hệ) chưa chụp, để tránh hiện thư điện tử của người dùng thử nghiệm.
- Trang người dùng của quản trị: loại khỏi phạm vi chụp vì hiện địa chỉ thư điện tử.

## Biểu đồ trong sổ tay thực nghiệm

Mọi ảnh trích nguyên trạng từ đầu ra `image/png` đã lưu trong sổ tay; nguồn là lần chạy Colab đã lưu.

| Tệp | Sổ tay | Ô mã nguồn tạo ra (dòng đầu) | Ghi chú |
|---|---|---|---|
| `hinh/nb01-1.png` | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb` | `fig, axes = plt.subplots(1, 3, figsize=(15, 3.8))` | lần chạy Colab đã lưu |
| `hinh/nb01-2.png` | như trên | `curve = history["valid"]["rmse"]` | lần chạy Colab đã lưu |
| `hinh/nb01-3.png` | như trên | `stages = [k for k in [10, 50, 100, 250, 500, 1000, 1500, 2000, 2500] if k < booster.best_iteration]` | lần chạy Colab đã lưu |
| `hinh/nb01-4.png` | như trên | `idx = np.random.default_rng(SEED).choice(len(y_test), size=min(20_000, len(y_test)), replace=False)` | lần chạy Colab đã lưu |
| `hinh/nb01-5.png` | như trên | `gains = pd.Series(booster.feature_importance("gain"), index=booster.feature_name()).sort_values()` | lần chạy Colab đã lưu |
| `hinh/nb01-6.png` | như trên | `fig, ax = plt.subplots(figsize=(8, 2.8))` | lần chạy Colab đã lưu |
| `hinh/nb02-1.png` | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb` | `X_all = build_features(df)` | lần chạy Colab đã lưu |
| `hinh/nb02-2.png` | như trên | `print(f"Trung vị thô nhiễu gấp {st_n['weekly_volatility'] / st_h['weekly_volatility']:.2f} lần hedonic")` | lần chạy Colab đã lưu |
| `hinh/nb02-3.png` | như trên | `pick = ["thu duc", "cau giay", "binh thanh", "nha trang"]` | lần chạy Colab đã lưu |

Số liệu từ bảng Tổng kết của hai sổ tay được ghi vào `NGUON.md` với tiền tố `NB01_` và `NB02_`. Chúng là kết quả của lần chạy Colab đã lưu, có thể lệch nhẹ so với `ml-service/models/avm.report.json` (mã `AVM_*`), vì hai lần chạy khác nhau về cỡ tập kiểm thử.
