# Nguồn số liệu

Mọi con số trong bản thảo phải lấy y nguyên từ bảng này và kèm chú `<!-- nguon: MÃ -->` ngay sau câu chứa số. Định dạng số kiểu Việt (dấu phẩy thập phân, dấu chấm nghìn).

| Mã | Giá trị | Mô tả | Nguồn | Ngày |
|---|---|---|---|---|
| AVM_ROWS_TOTAL | 637.598 | Tổng số dòng dữ liệu AVM | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_TEST | 95.532 | Số mẫu tập kiểm thử AVM | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_MDAPE | 17,44% | MdAPE của LightGBM trên tập kiểm thử | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_PPE10 | 31,11% | PPE10 của LightGBM trên tập kiểm thử | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_PPE20 | 55,46% | PPE20 của LightGBM trên tập kiểm thử | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_BASE_QUOC | 56,71% | MdAPE baseline trung vị toàn quốc | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_BASE_QUAN | 33,71% | MdAPE baseline trung vị theo quận | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_BASE_RIDGE | 26,83% | MdAPE baseline Ridge | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_GAIN_DISTRICT | 40,47% | Tỷ trọng gain của đặc trưng quận/huyện (district) trong mô hình LightGBM | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_COVER_CAO | 78,7% | Độ phủ thực nghiệm của khoảng dự báo 80% trên tập kiểm thử, nhóm độ tin cậy cao | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_COVER_TB | 79,3% | Độ phủ thực nghiệm của khoảng dự báo 80% trên tập kiểm thử, nhóm độ tin cậy trung bình | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_COVER_THAP | 75,2% | Độ phủ thực nghiệm của khoảng dự báo 80% trên tập kiểm thử, nhóm độ tin cậy thấp | ml-service/models/avm.report.json | 2026-12-03 |
| AVM_BEST_ITER | 3.000 | Số vòng lặp tốt nhất (best_iteration) của LightGBM | ml-service/models/avm.report.json | 2026-12-03 |
| API_CONTROLLERS | 26 | Số lớp controller (`class …Controller`) trong `kgs-api/kgs-api/Controllers/` — 24 tệp, một tệp chứa 3 lớp | `kgs-api/kgs-api/Controllers/` | 2026-12-03 |
| API_ENDPOINTS | 118 | Số endpoint của API (đếm mã) | mã nguồn, đếm ngày 2026-12-03 | 2026-12-03 |
| WEB_ROUTES | 30 | Số tệp route giao diện trong `quanly-tai-san/src/routes/` (không tính `README.md`, `__root.tsx`) | `quanly-tai-san/src/routes/` | 2026-12-03 |
| DB_TABLES | 23 | Số bảng cơ sở dữ liệu (tên bảng riêng biệt trong ApplicationDbContextModelSnapshot, gồm DataProtectionKeys) | `kgs-api/kgs-api/Migrations/ApplicationDbContextModelSnapshot.cs` sau merge PR #81 | 2026-12-03 |
| TEST_BE_TONG | 253 | Tổng số ca kiểm thử backend (.NET) | `docs/bao-cao/so-lieu/test-backend.log` | 2026-12-03 |
| TEST_BE_DAT | 253 | Số ca kiểm thử backend đạt | `docs/bao-cao/so-lieu/test-backend.log` | 2026-12-03 |
| TEST_FE_TONG | 49 | Tổng số ca kiểm thử frontend (vitest, 8 tệp) | `docs/bao-cao/so-lieu/test-frontend.log` | 2026-12-03 |
| TEST_FE_DAT | 49 | Số ca kiểm thử frontend đạt | `docs/bao-cao/so-lieu/test-frontend.log` | 2026-12-03 |
| TEST_ML_TONG | 49 | Tổng số ca kiểm thử dịch vụ ML (pytest) | `docs/bao-cao/so-lieu/test-ml.log` | 2026-12-03 |
| TEST_ML_DAT | 49 | Số ca kiểm thử dịch vụ ML đạt | `docs/bao-cao/so-lieu/test-ml.log` | 2026-12-03 |
| TEST_NGAY | 03/12/2026 | Ngày chạy kiểm thử tự động | `docs/bao-cao/so-lieu/test-backend.log` | 2026-12-03 |
| EVAL_SO_TIN | 23.926 | Số tin đăng trong dữ liệu mô phỏng (SeedCorpusController, 20 seed từ 20260903, mỗi seed 200 khu trọ), CSDL bigfortune_eval; đã duyệt hết (`Status`=2) | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| EVAL_SO_TAISAN | 4.000 | Số tài sản trong dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_BANKINH_P50 | 48,2 ms | Độ trễ HTTP p50, truy vấn bán kính 2 km, 50 lần đo sau 5 lần khởi động, dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_BANKINH_P95 | 68,9 ms | Độ trễ HTTP p95, truy vấn bán kính 2 km, dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_VUNG_P50 | 367,6 ms | Độ trễ HTTP p50, truy vấn vùng isochrone (chỉ tham số `within`), dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_VUNG_P95 | 488,2 ms | Độ trễ HTTP p95, truy vấn vùng isochrone (chỉ tham số `within`), dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_VUNGVONG_P50 | 324,4 ms | Độ trễ HTTP p50, vùng isochrone kèm vòng tròn bao ngoài (`within` + `radiusMeters`), dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_VUNGVONG_P95 | 348,9 ms | Độ trễ HTTP p95, vùng isochrone kèm vòng tròn bao ngoài, dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_LUOIGIA_P50 | 53,0 ms | Độ trễ HTTP p50, `price-grid` loại Thuê zoom 13, dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
| DO_LUOIGIA_P95 | 77,8 ms | Độ trễ HTTP p95, `price-grid` loại Thuê zoom 13, dữ liệu mô phỏng (SeedCorpusController), CSDL bigfortune_eval | `docs/bao-cao/so-lieu/do-truy-van.md` | 2026-12-03 |
