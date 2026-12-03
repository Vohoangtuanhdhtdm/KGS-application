# Ảnh chụp giao diện và biểu đồ thực nghiệm

Ảnh giao diện chụp ngày 03/12/2026 bằng Playwright điều khiển Microsoft Edge, khổ 1440×900, từ bản chạy cục bộ (web `http://localhost:8081`, API `https://localhost:7129`, dịch vụ ML cổng 8000) trên CSDL phát triển có dữ liệu trình diễn. Không gửi biểu mẫu nào; các màn cần đăng nhập dùng tài khoản quản trị thử nghiệm, màn hình đăng nhập không được chụp. Giao diện còn hiển thị tên cũ của sản phẩm ở thanh đầu trang; đó là nội dung gốc của ảnh, không chỉnh sửa.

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
| `hinh/gd-07-kigi.png` | `/` | Tìm kiếm | KiGi ở trạng thái đang nghe (thiết bị micro giả của trình duyệt kiểm thử, không có giọng nói thật) | 03/12/2026 |
| `hinh/gd-08-so-sanh.png` | `/so-sanh` | Hỗ trợ quyết định | Bảng so sánh ba tin: giá, tổng chi phí tháng, giá mỗi m², diện tích | 03/12/2026 |
| `hinh/gd-09-chi-tiet-tong-chi-phi.png` | trang chi tiết tin (`/tin-dang/<slug>`) | Hỗ trợ quyết định | Chi tiết tin, mục chi phí và điều kiện thuê: tổng chi phí cố định mỗi tháng. Ảnh cắt cột trái để không lộ khối liên hệ | 03/12/2026 |
| `hinh/gd-10-chi-tiet-tien-ich-xung-quanh.png` | trang chi tiết tin (`/tin-dang/<slug>`) | Hỗ trợ quyết định | Chi tiết tin, mục vị trí: vùng đi bộ 15 phút, sáu nhóm tiện ích quanh đây, thẻ toà nhà 3D | 03/12/2026 |
| `hinh/gd-11-toa-nha-3d.png` | trang chi tiết tin (`/tin-dang/<slug>`), hộp thoại 3D | Kết nối | Toà nhà 3D: chọn tầng, trạng thái từng căn, thẻ tin của căn đang chọn | 03/12/2026 |
| `hinh/gd-12-dang-nhu-cau.png` | `/nhu-cau` (hộp thoại) | Kết nối | Biểu mẫu đăng nhu cầu tìm nhà, chưa gửi | 03/12/2026 |
| `hinh/gd-13-nhu-cau-loi-moi.png` | `/nhu-cau` | Kết nối | Trang nhu cầu của tôi và lời mời xem nhà, ở trạng thái trống vì tài khoản quản trị không có nhu cầu | 03/12/2026 |
| `hinh/gd-14-dinh-gia.png` | `/dinh-gia` | Hỗ trợ quyết định | Định giá: khoảng giá ước tính, độ tin cậy, mặt bằng quận (Bình Thạnh, 60 m²) | 03/12/2026 |
| `hinh/gd-15-chi-so-gia.png` | `/chi-so-gia` | Hỗ trợ quyết định | Chỉ số giá theo tuần toàn quốc. Nhãn trục tung của biểu đồ hiển thị chưa đúng (9, 11, 11, 11) | 03/12/2026 |
| `hinh/gd-15b-chi-so-gia-so-sanh-quan.png` | `/chi-so-gia` | Hỗ trợ quyết định | Bảng so sánh các quận theo mức thay đổi chỉ số | 03/12/2026 |
| `hinh/gd-16-kiem-duyet.png` | `/admin/listings` | Quản trị | Hàng đợi duyệt tin đăng với số tin theo trạng thái; tên người đăng được che | 03/12/2026 |

### Màn hình chưa chụp

- Đăng tin và gợi ý giá AVM (`/dang-tin`): chỉ tài khoản chủ nhà dùng được; tài khoản quản trị bị chuyển sang trang chặn quyền, và không tạo tài khoản mới.
- Ghép đôi, lời mời xem nhà ở trạng thái có dữ liệu (`/yeu-cau`, phần lời mời của `/nhu-cau`): cũng thuộc tài khoản chủ nhà hoặc người tìm nhà; chỉ chụp được trạng thái trống.
- Quản lý toà nhà của chủ nhà (`/toa-nha`): chặn quyền với tài khoản quản trị. Mô hình 3D công khai đã chụp ở `gd-11`.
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
