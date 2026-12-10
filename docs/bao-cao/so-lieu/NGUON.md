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
| NB01_DONG_THO | 1.050.225 | Số dòng thô tải về từ 3 shard | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| BDL_TONG_DONG | 3.500.744 | Tổng số dòng của cả bộ dữ liệu | Trang bộ dữ liệu https://huggingface.co/datasets/tinixai/vietnam-real-estates (README, bảng Dataset Summary); khớp num_rows của datasets-server | 2026-12-11 |
| BDL_SO_TEP | 10 tệp | Số tệp Parquet của cả bộ dữ liệu | Trang bộ dữ liệu https://huggingface.co/datasets/tinixai/vietnam-real-estates (README, bảng Dataset Summary) | 2026-12-11 |
| BDL_KY_DANG | từ 01/06/2025 đến 31/03/2026 | Khoảng ngày đăng tin của cả bộ dữ liệu | Trang bộ dữ liệu https://huggingface.co/datasets/tinixai/vietnam-real-estates (README, bảng Dataset Summary) | 2026-12-11 |
| BDL_GIAY_PHEP | CC BY-NC 4.0 | Giấy phép của bộ dữ liệu (phi thương mại) | Trang bộ dữ liệu https://huggingface.co/datasets/tinixai/vietnam-real-estates (README, bảng Dataset Summary) | 2026-12-11 |
| AVM_SO_TEP | 3 tệp đầu | Số tệp đồ án dùng để huấn luyện | `ml-service/training/prepare_data.py` (mặc định và lý do trong docstring); `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, `N_SHARDS = 3` | 2026-12-11 |
| AVM_KY_DANG | từ 01/06/2025 đến 29/09/2025 | Ngày đăng sớm nhất và muộn nhất của 637.598 tin sau làm sạch | `ml-service/data/prepared.parquet`, cột `published_at`; khớp kết quả đã lưu của sổ tay 01 | 2026-12-11 |
| NB01_DONG_SAU_LAM_SACH | 637.598 | Số tin bán còn lại sau làm sạch và bỏ trùng | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_TRAIN | 487.763 | Số mẫu tập học | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_VAL | 54.195 | Số mẫu tập kiểm định | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_TEST | 95.640 | Số mẫu tập kiểm tra | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_RIDGE_MDAPE | 26,8% | MdAPE của mô hình nền tốt nhất (Ridge) | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_LGBM_VONG | 2.999 | Số vòng lặp của LightGBM | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_LGBM_GIAY | 107 giây | Thời gian huấn luyện LightGBM | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_MDAPE | 17,5% | MdAPE của LightGBM trên tập kiểm tra | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_PPE10 | 31,0% | PPE10 của LightGBM trên tập kiểm tra | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_PPE20 | 55,4% | PPE20 của LightGBM trên tập kiểm tra | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_GAIN_DISTRICT | 40,3% | Tỷ trọng gain của đặc trưng quận/huyện (district) | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_COVER_CAO | 78,4% | Độ phủ khoảng dự báo nhóm tin cậy cao | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_COVER_TB | 79,2% | Độ phủ khoảng dự báo nhóm tin cậy trung bình | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB01_COVER_THAP | 72,8% | Độ phủ khoảng dự báo nhóm tin cậy thấp | `ml-service/notebooks/01_mo_hinh_dinh_gia_AVM.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_SO_TIN | 637.598 | Số tin bán sau làm sạch dùng cho chỉ số giá | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_TUAN_DU_MAU | 17 trong 19 tuần | Số tuần đủ mẫu trên tổng số tuần | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_NGUONG_MAU | 3.000 | Ngưỡng tin tối thiểu mỗi tuần | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_TUONG_QUAN | 0,81 | Tương quan giữa biến động thô và biến động cơ cấu | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_MA_TRAN | 633.385 × 1.520 | Kích thước ma trận hồi quy hedonic (gồm 17 biến giả tuần) | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_DAO_DONG_HEDONIC | 2,36 điểm/tuần | Dao động hàng tuần của chỉ số hedonic | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_DAO_DONG_THO | 4,23 điểm/tuần | Dao động hàng tuần của chỉ số trung vị thô | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_DOI_HEDONIC | +6,02 điểm | Thay đổi cả kỳ của chỉ số hedonic | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_DOI_THO | +8,02 điểm | Thay đổi cả kỳ của chỉ số thô | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_SO_QUAN | 20 | Số quận có chỉ số riêng | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| NB02_SAI_SO_LUI | 2,723% | Sai số kiểm tra lùi của dự báo làm mượt hàm mũ | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
| KTCN_TONG | 20 | Số ca kiểm thử chức năng theo ca sử dụng đã thực hiện (môi trường `bigfortune_eval`, dữ liệu mô phỏng) | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-03 |
| KTCN_DAT | 18 | Số ca kiểm thử chức năng đạt (kết quả quan sát bằng kết quả mong đợi) | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-03 |
| BR_HAN_TIN | 60 ngày | Tin đã duyệt tự đóng sau số ngày hiển thị này | `kgs-api/kgs-api/Services/ListingExpiryJob.cs` (`DaysVisible`) | 2026-12-10 |
| BR_DAY_TIN | 24 giờ | Khoảng cách tối thiểu giữa hai lần đẩy tin | `kgs-api/kgs-api/Services/ListingService.cs` (`BumpCooldown`) | 2026-12-10 |
| BR_ANH_TOI_DA | 20 ảnh | Số ảnh tối đa của một tin | `kgs-api/kgs-api/Services/ListingService.cs` (`MaxImagesPerListing`) | 2026-12-10 |
| BR_MO_TA_MIN | 30 ký tự | Độ dài mô tả tối thiểu khi gửi duyệt | `kgs-api/kgs-api/Services/ListingService.cs` (`SubmitAsync`) | 2026-12-10 |
| BR_BO_LOC_TOI_DA | 20 bộ lọc | Số bộ lọc đã lưu (kể cả nhu cầu) tối đa của một người dùng | `kgs-api/kgs-api/Services/SavedSearchService.cs` (`MaxPerUser`) | 2026-12-10 |
| BR_HAN_NHU_CAU | 30 ngày | Thời hạn mở của một nhu cầu | `kgs-api/kgs-api/Domain/Rules/DemandExpiry.cs` (`Lifetime`) | 2026-12-10 |
| BR_NHAC_NHU_CAU | 3 ngày | Nhắc gia hạn khi nhu cầu còn số ngày này | `kgs-api/kgs-api/Domain/Rules/DemandExpiry.cs` (`RemindBefore`) | 2026-12-10 |
| BR_DANG_DAY | 3 nhu cầu | Ngưỡng đăng dày: mở quá số nhu cầu này trong cửa sổ BR_CUA_SO_DANG_DAY thì bị giữ lại | `kgs-api/kgs-api/Domain/Rules/DemandScreening.cs` (`BurstLimit`) | 2026-12-10 |
| BR_CUA_SO_DANG_DAY | 24 giờ | Cửa sổ thời gian đếm số lần mở nhu cầu | `kgs-api/kgs-api/Domain/Rules/DemandScreening.cs`, `SavedSearchService.cs` | 2026-12-10 |
| BR_HAN_LOI_MOI | 14 ngày | Lời mời chưa trả lời quá số ngày này được coi là hết hạn | `kgs-api/kgs-api/Services/MatchmakingService.cs` (`InvitationLifetime`) | 2026-12-10 |
| BR_LOI_MOI_NGAY | 30 lời mời | Số lời mời tối đa mỗi người đăng tin gửi trong một ngày | `kgs-api/kgs-api/Services/MatchmakingService.cs` (`MaxInvitationsPerDay`) | 2026-12-10 |
| BR_QUET_NHU_CAU | 300 nhu cầu | Số nhu cầu đang mở tối đa được xét trong một lần ghép đôi | `kgs-api/kgs-api/Services/MatchmakingService.cs` (`MaxDemandsScanned`) | 2026-12-10 |
| BR_GAN_KHOP | 10% | Mức nới trần giá và trần tổng chi phí khi xét nhu cầu gần khớp theo giá | `kgs-api/kgs-api/Domain/Rules/NearMatch.cs` (`Tolerance`) | 2026-12-10 |
| RL_DANG_TIN | 10 lần/10 phút | Giới hạn tạo tin mỗi người dùng (hoặc IP) | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` | 2026-12-10 |
| RL_LIEN_HE | 20 lần/10 phút | Giới hạn gửi yêu cầu xem nhà và báo vi phạm | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` | 2026-12-10 |
| RL_XAC_THUC | 10 lần/5 phút | Giới hạn đăng ký, đăng nhập, quên mật khẩu | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` | 2026-12-10 |
| RL_DINH_GIA | 15 lần/10 phút | Giới hạn gọi định giá | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` | 2026-12-10 |
| RL_TRO_LY | 20 câu/10 phút | Giới hạn mặc định gọi trợ lý AI (dịch câu, viết tin) | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` | 2026-12-10 |
| RL_GIONG_NOI | 5 phiên/10 phút | Giới hạn mặc định tạo phiên giọng nói | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` | 2026-12-10 |
| TOKEN_TRUY_CAP | 60 phút | Thời hạn mặc định của token truy cập | `kgs-api/kgs-api/Utility/AuthSettings.cs` (`AccessTokenMinutes`) | 2026-12-10 |
| TOKEN_LAM_MOI | 7 ngày | Thời hạn mặc định của token làm mới | `kgs-api/kgs-api/Utility/AuthSettings.cs` (`RefreshTokenDays`) | 2026-12-10 |
| TO_TRO_LY | 20 giây | Thời gian chờ tối đa khi gọi mô hình ngôn ngữ của trợ lý | `kgs-api/kgs-api/Services/Assistant/GroqChatClient.cs`, `appsettings.json` | 2026-12-10 |
| TO_DINH_GIA | 5 giây | Thời gian chờ tối đa khi gọi dịch vụ định giá | `kgs-api/kgs-api/Services/ValuationService.cs`, `appsettings.json` | 2026-12-10 |
| CB_DINH_GIA | 30 giây | Thời gian ngắt mạch sau lỗi kết nối tới dịch vụ định giá | `kgs-api/kgs-api/Services/ValuationService.cs` (`CoolDown`) | 2026-12-10 |
| PHIEN_GIONG_NOI | 3 phút | Độ dài tối đa một phiên giọng nói | `kgs-api/kgs-api/Services/Voice/GeminiSettings.cs`, `appsettings.json` (`SessionMinutes`) | 2026-12-10 |
| EVAL_TRO_LY_SO_CAU | 43 câu | Số câu trong bộ đánh giá trợ lý AI (tự gán nhãn) | `kgs-api/eval/assistant/results.md`, `cases.json` | 2026-12-10 |
| HANGFIRE_JOBS | 4 tác vụ định kỳ | Số tác vụ định kỳ đăng ký với Hangfire (refresh-token-cleanup, file-cleanup, listing-expiry, saved-search-alerts) | `kgs-api/kgs-api/Program.cs` (`recurringJobs.AddOrUpdate`) | 2026-12-10 |
| ADMIN_CONTROLLERS | 5 bộ điều khiển | Số bộ điều khiển gắn `[Authorize(Roles = "Admin")]` | `kgs-api/kgs-api/Controllers/Admin*Controller.cs` (trừ `AdminUnitsController` công khai) | 2026-12-10 |
| ERD_BANG | 17 bảng | Số bảng vẽ trong ERD (16 bảng nghiệp vụ, vận hành và `AspNetUsers`) | `kgs-api/kgs-api/Migrations/ApplicationDbContextModelSnapshot.cs` | 2026-12-10 |
| IDENTITY_PHU | 6 bảng | Số bảng phụ của ASP.NET Identity không vẽ trong ERD (AspNetRoles, AspNetRoleClaims, AspNetUserClaims, AspNetUserLogins, AspNetUserRoles, AspNetUserTokens) | `kgs-api/kgs-api/Migrations/ApplicationDbContextModelSnapshot.cs` | 2026-12-10 |
| RL_PHAN_DOAN | 6 phân đoạn | Số phân đoạn của cửa sổ trượt trong bộ giới hạn tần suất | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` (`SegmentsPerWindow`) | 2026-12-10 |
| AWS_ASG | 2 đến 4 máy | Số máy tối thiểu và tối đa mặc định của nhóm tự co giãn trong thiết kế | `deploy/terraform/app/variables.tf` (`asg_min`, `asg_max`) | 2026-12-10 |
| AWS_AZ | 2 vùng sẵn sàng | Số vùng sẵn sàng dùng cho mạng con trong thiết kế | `deploy/terraform/app/main.tf` (`slice(..., 0, 2)`) | 2026-12-10 |
| AWS_PG | PostgreSQL 16 | Phiên bản máy chủ cơ sở dữ liệu RDS trong thiết kế | `deploy/terraform/app/database.tf` (`engine_version`) | 2026-12-10 |
| ISO_PHUT | 15 phút | Thời gian đi lại của vùng isochrone trong thực nghiệm so sánh (hồ sơ `driving`) | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_BK | 3.387 | Bán kính tương đương (m), điểm gốc Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_VT | 7.869 | Số tin trong vòng tròn, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_ISO | 7.300 | Số tin trong vùng isochrone, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_CHUNG | 6.769 | Số tin trong cả hai, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_CHI_VT | 1.100 | Số tin chỉ trong vòng tròn, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_CHI_ISO | 531 | Số tin chỉ trong isochrone, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_TL_VT | 14,0% | Tỷ lệ tin trong vòng tròn nằm ngoài isochrone, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_Q1_TL_ISO | 7,3% | Tỷ lệ tin trong isochrone nằm ngoài vòng tròn, Trung tâm Quận 1 | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_BK | 3.327 | Bán kính tương đương (m), Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_VT | 4.004 | Số tin trong vòng tròn, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_ISO | 4.357 | Số tin trong vùng isochrone, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_CHUNG | 3.813 | Số tin trong cả hai, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_CHI_VT | 191 | Số tin chỉ trong vòng tròn, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_CHI_ISO | 544 | Số tin chỉ trong isochrone, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_TL_VT | 4,8% | Tỷ lệ tin trong vòng tròn nằm ngoài isochrone, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_BT_TL_ISO | 12,5% | Tỷ lệ tin trong isochrone nằm ngoài vòng tròn, Bình Thạnh | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_TD_BK | 4.654 | Bán kính tương đương (m), Thủ Đức | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_TD_SO_TIN | 1.993 | Số tin trong vòng tròn, trong isochrone và trong cả hai (bằng nhau), Thủ Đức | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_TD_LECH | 0 | Số tin chỉ thuộc một trong hai vùng, Thủ Đức | `docs/bao-cao/so-lieu/so-sanh-isochrone.md` | 2026-12-10 |
| ISO_MAX_DINH | 300 đỉnh | Số đỉnh tối đa của đa giác vùng đi lại gửi qua tham số `within` | `kgs-api/kgs-api/Domain/Rules/TravelArea.cs` (`MaxPoints`) | 2026-12-10 |
| DO_VUNG_GAP | 7,6 lần | Tỷ số p50 truy vấn chỉ có `within` so với p50 truy vấn bán kính 2 km (367,6 / 48,2) | tính từ DO_VUNG_P50, DO_BANKINH_P50 (`docs/bao-cao/so-lieu/do-truy-van.md`) | 2026-12-10 |
| LUOI_MAX_DONG | 50.000 dòng | Số dòng tối đa đọc khi dựng lớp giá/m² một khung nhìn | `kgs-api/kgs-api/Services/ListingService.cs` (`MaxPriceGridRows`) | 2026-12-10 |
| TIEN_ICH_BAN_KINH | 1.000 m | Bán kính tra tiện ích quanh tin bằng Tilequery | `quanly-tai-san/src/lib/mapboxNearby.ts` (`MAX_RADIUS`) | 2026-12-10 |
| EVAL_120B_TRUOC_KHOP | 79% | Khớp hoàn toàn, `openai/gpt-oss-120b`, trước khi thêm quy tắc sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_TRUOC_P | 95% | Precision, `openai/gpt-oss-120b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_TRUOC_R | 93% | Recall, `openai/gpt-oss-120b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_TRUOC_P50 | 1.304 ms | Độ trễ p50, `openai/gpt-oss-120b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_TRUOC_P95 | 1.470 ms | Độ trễ p95, `openai/gpt-oss-120b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_SAU_KHOP | 91% | Khớp hoàn toàn, `openai/gpt-oss-120b`, sau khi thêm quy tắc sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_120B_SAU_P | 98% | Precision, `openai/gpt-oss-120b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_120B_SAU_R | 98% | Recall, `openai/gpt-oss-120b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_120B_SAU_P50 | 1.304 ms | Độ trễ p50, `openai/gpt-oss-120b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_120B_SAU_P95 | 1.587 ms | Độ trễ p95, `openai/gpt-oss-120b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_QWEN_TRUOC_KHOP | 77% | Khớp hoàn toàn, `qwen/qwen3.8-27b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_QWEN_TRUOC_P | 92% | Precision, `qwen/qwen3.8-27b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_QWEN_TRUOC_R | 95% | Recall, `qwen/qwen3.8-27b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_QWEN_TRUOC_P50 | 665 ms | Độ trễ p50, `qwen/qwen3.8-27b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_QWEN_TRUOC_P95 | 820 ms | Độ trễ p95, `qwen/qwen3.8-27b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_QWEN_SAU_KHOP | 88% | Khớp hoàn toàn, `qwen/qwen3.8-27b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_QWEN_SAU_P | 97% | Precision, `qwen/qwen3.8-27b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_QWEN_SAU_R | 99% | Recall, `qwen/qwen3.8-27b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_QWEN_SAU_P50 | 675 ms | Độ trễ p50, `qwen/qwen3.8-27b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_QWEN_SAU_P95 | 791 ms | Độ trễ p95, `qwen/qwen3.8-27b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_20B_TRUOC_KHOP | 51% | Khớp hoàn toàn, `openai/gpt-oss-20b`, trước khi sửa (không chạy lại sau khi sửa) | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_20B_TRUOC_P | 87% | Precision, `openai/gpt-oss-20b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_20B_TRUOC_R | 89% | Recall, `openai/gpt-oss-20b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_20B_TRUOC_P50 | 893 ms | Độ trễ p50, `openai/gpt-oss-20b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_20B_TRUOC_P95 | 1.099 ms | Độ trễ p95, `openai/gpt-oss-20b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_MONG_MUON_TRUOC | 60% | Tỷ lệ nhận ra mong muốn mềm, `openai/gpt-oss-120b`, trước khi sửa | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md` | 2026-12-10 |
| EVAL_120B_MONG_MUON_SAU | 100% | Tỷ lệ nhận ra mong muốn mềm, `openai/gpt-oss-120b`, sau khi sửa | `kgs-api/eval/assistant/results.md` | 2026-12-10 |
| EVAL_SAI_SO_TIEN | 3% | Sai số cho phép khi chấm số tiền trong bộ đánh giá trợ lý | `kgs-api/eval/assistant/README.md` | 2026-12-10 |
| VOICE_PCM_VAO | 16 kHz | Tần số lấy mẫu âm thanh PCM gửi từ micro tới Gemini Live | `quanly-tai-san/src/lib/voice/useGeminiLive.ts` | 2026-12-10 |
| VOICE_PCM_RA | 24 kHz | Tần số lấy mẫu âm thanh PCM nhận từ Gemini Live | `quanly-tai-san/src/lib/voice/useGeminiLive.ts` | 2026-12-10 |
| TEST_SANG_LOC | 40 ca | Số ca kiểm thử đơn vị `DemandScreeningTests` (đạt hết) | `docs/bao-cao/so-lieu/test-backend.log` | 2026-12-10 |
| TEST_NHU_CAU_TONG | 83 ca | Tổng ca kiểm thử đơn vị các luật nhu cầu và ghép đôi: DemandScreening 40, DemandExpiry 10, DemandPulse 10, NearMatch 7, InvitationOffer 8, InvitationOfferEffective 4, MatchmakingPrefilter 4 (đạt hết) | `docs/bao-cao/so-lieu/test-backend.log` | 2026-12-10 |
| AVM_SO_DAC_TRUNG | 15 đặc trưng | Số đặc trưng đầu vào của LightGBM (khoá `feature_gain_percent`) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_FIT | 487.215 | Số mẫu tập học (rows_fit) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_VALID | 54.134 | Số mẫu tập kiểm định dùng dừng sớm và hiệu chỉnh khoảng (rows_valid) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_TEST_FRAC | 15% | Tỷ lệ tin mới nhất giữ làm tập kiểm tra | `ml-service/training/train.py` (`TEST_FRACTION`) | 2026-12-10 |
| AVM_VALID_FRAC | 10% | Tỷ lệ cuối phần huấn luyện tách làm tập kiểm định | `ml-service/training/train.py` | 2026-12-10 |
| AVM_LR | 0,05 | Tốc độ học (learning_rate) của LightGBM | `ml-service/training/train.py` | 2026-12-10 |
| AVM_LA | 96 lá | Số lá tối đa mỗi cây (num_leaves) | `ml-service/training/train.py` | 2026-12-10 |
| AVM_ES | 100 vòng | Số vòng không cải thiện trước khi dừng sớm (early_stopping) | `ml-service/training/train.py` | 2026-12-10 |
| AVM_TRAN_VONG | 3.000 vòng | Trần số vòng boosting (num_boost_round) | `ml-service/training/train.py` | 2026-12-10 |
| AVM_GIAY | 130,9 giây | Thời gian huấn luyện LightGBM của mô hình đang phục vụ (train_seconds) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_RMSLE_LGBM | 0,369 | RMSLE của LightGBM trên tập kiểm tra (làm tròn 3 chữ số) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_RMSLE_RIDGE | 0,496 | RMSLE của Ridge (làm tròn) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_RMSLE_QUAN | 0,621 | RMSLE của trung vị theo quận (làm tròn) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_RMSLE_QUOC | 1,103 | RMSLE của trung vị toàn quốc (làm tròn) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PPE10_RIDGE | 19,67% | PPE10 của Ridge | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PPE10_QUAN | 16,38% | PPE10 của trung vị theo quận | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PPE10_QUOC | 7,98% | PPE10 của trung vị toàn quốc | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PPE20_RIDGE | 38,48% | PPE20 của Ridge | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PPE20_QUAN | 31,43% | PPE20 của trung vị theo quận | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PPE20_QUOC | 16,10% | PPE20 của trung vị toàn quốc | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_MEDAE_LGBM | 1,20 tỷ đồng | Sai số tuyệt đối trung vị của LightGBM (median_ae_vnd ≈ 1,197 tỷ, làm tròn) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_GAIN_AREA | 22,08% | Tỷ trọng gain của đặc trưng diện tích (area) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_MUC_PHU | 80% | Độ phủ mục tiêu của khoảng dự đoán (split conformal) | `ml-service/models/avm.report.json` (`interval_calibration.coverage`) | 2026-12-10 |
| AVM_NT_CAO | 28.487 | Số tin kiểm tra nhóm tin cậy cao | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_NT_TB | 66.661 | Số tin kiểm tra nhóm tin cậy trung bình | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_NT_THAP | 492 | Số tin kiểm tra nhóm tin cậy thấp | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_RONG_CU_CAO | 0,12 | Độ rộng đặt tay cũ (thang log) nhóm cao | `ml-service/models/avm.report.json` (`old_spread`) | 2026-12-10 |
| AVM_RONG_CU_TB | 0,20 | Độ rộng đặt tay cũ (thang log) nhóm trung bình | `ml-service/models/avm.report.json` (`old_spread`) | 2026-12-10 |
| AVM_RONG_CU_THAP | 0,32 | Độ rộng đặt tay cũ (thang log) nhóm thấp | `ml-service/models/avm.report.json` (`old_spread`) | 2026-12-10 |
| AVM_PHU_CU_CAO | 39,6% | Độ phủ trên tập kiểm tra với độ rộng cũ, nhóm cao (0,3955) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PHU_CU_TB | 53,1% | Độ phủ với độ rộng cũ, nhóm trung bình (0,5308) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_PHU_CU_THAP | 34,2% | Độ phủ với độ rộng cũ, nhóm thấp (0,3415) | `ml-service/models/avm.report.json` | 2026-12-10 |
| AVM_RONG_MOI_CAO | 0,327 | Độ rộng hiệu chỉnh (thang log) nhóm cao (0,3265) | `ml-service/models/avm.report.json` (`spread_80`) | 2026-12-10 |
| AVM_RONG_MOI_TB | 0,400 | Độ rộng hiệu chỉnh nhóm trung bình (0,3998) | `ml-service/models/avm.report.json` (`spread_80`) | 2026-12-10 |
| AVM_RONG_MOI_THAP | 0,854 | Độ rộng hiệu chỉnh nhóm thấp (0,8544) | `ml-service/models/avm.report.json` (`spread_80`) | 2026-12-10 |
| AVM_KV_TOI_THIEU | 30 tin | Số tin tối thiểu ở khu vực để mức tin cậy không bị hạ xuống thấp | `ml-service/app/predict.py` (`_MIN_AREA_SAMPLE`) | 2026-12-10 |
| PI_TUAN_DAU | 02/06/2025 | Tuần gốc (chỉ số = 100) của chuỗi chỉ số giá đang phục vụ | `ml-service/models/price_index.json` (`base_week`) | 2026-12-10 |
| PI_TUAN_CUOI | 22/09/2025 | Tuần cuối của chuỗi chỉ số giá toàn quốc | `ml-service/models/price_index.json` | 2026-12-10 |
| PI_NGUONG_QUAN | 4.000 tin | Số tin tối thiểu để một quận có chỉ số riêng | `ml-service/training/build_index.py` (`MIN_DISTRICT_SAMPLE`) | 2026-12-10 |
| PI_TUAN_QUAN | 150 tin | Số tin tối thiểu mỗi tuần trong chỉ số quận | `ml-service/training/build_index.py` (`MIN_WEEK_SAMPLE_DISTRICT`) | 2026-12-10 |
| PI_KIEM_TRA_LUI | 4 tuần | Số tuần cuối dùng kiểm tra lùi dự báo một bước | `ml-service/app/price_index.py` (`_HOLDOUT`) | 2026-12-10 |
| PI_NGUONG_TIN_CAY | 2% | Ngưỡng MAPE kiểm tra lùi để dự báo được gắn cờ `reliable` | `ml-service/app/price_index.py` (`forecast`) | 2026-12-10 |
| CI_JOB | 5 job | Số job song song của `ci.yml` (api, web, ml, infra, web-image) | `.github/workflows/ci.yml`; `docs/bao-cao/so-lieu/ci-final.md` | 2026-12-10 |
| CI_KIEM_THU | 381 | Tổng số ca xUnit, Vitest, pytest (272 + 60 + 49) đạt trong lần chạy CI 48667070841 của PR #89 (commit `d3980a6`), không ca nào hỏng | `docs/bao-cao/so-lieu/ci-final.md` | 2026-12-11 |
| DEP_MIN_KHOE | 50% | Tỷ lệ máy khoẻ tối thiểu khi làm mới máy (MinHealthyPercentage) | `.github/workflows/deploy.yml` | 2026-12-10 |
| AVM_NGAY | 06/09/2026 | Ngày huấn luyện mô hình AVM đang phục vụ (`trained_at`) | `ml-service/models/avm.report.json` | 2026-12-10 |
| TRO_LY_NGUONG_NHAM | 2 tỷ đồng | Ngưỡng giá thuê mỗi tháng mà trên đó trợ lý coi là nhầm đơn vị nghìn lần và chia lại | `kgs-api/kgs-api/Services/Assistant/SearchAssistantService.cs` (`Validate`) | 2026-12-10 |
| TEST_BE_TONG_1012 | 258 | Tổng số ca kiểm thử backend (.NET, xUnit), chạy lại trên commit `431a1fd` (đã gồm PR #82, #85) | `docs/bao-cao/so-lieu/test-backend-2026-12-10.log` | 2026-12-10 |
| TEST_BE_DAT_1012 | 258 | Số ca kiểm thử backend đạt, lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-backend-2026-12-10.log` | 2026-12-10 |
| TEST_BE_LOP_1012 | 31 lớp | Số lớp kiểm thử backend có ca chạy, lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-backend-2026-12-10.log` | 2026-12-10 |
| TEST_BE_TANG_1012 | 5 ca | Số ca backend tăng so với lần chạy 03/12/2026 (253 lên 258): kiểm thử hồi quy của PR #82 (1 ca) và PR #85 (4 ca) | `test-backend.log`, `test-backend-2026-12-10.log`; commit `b64e5e9`, `07f4817` | 2026-12-10 |
| TEST_FE_TONG_1012 | 53 | Tổng số ca kiểm thử frontend (Vitest), lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-frontend-2026-12-10.log` | 2026-12-10 |
| TEST_FE_DAT_1012 | 53 | Số ca kiểm thử frontend đạt, lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-frontend-2026-12-10.log` | 2026-12-10 |
| TEST_FE_TEP_1012 | 9 tệp | Số tệp kiểm thử frontend, lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-frontend-2026-12-10.log` | 2026-12-10 |
| TEST_FE_TANG_1012 | 4 ca | Số ca frontend tăng so với 03/12/2026 (49 lên 53): `priceAxis.test.ts` của PR #82 | `test-frontend.log`, `test-frontend-2026-12-10.log`; commit `1a451f2` | 2026-12-10 |
| TEST_ML_TONG_1012 | 49 | Tổng số ca kiểm thử dịch vụ ML (pytest), lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-ml-2026-12-10.log` | 2026-12-10 |
| TEST_ML_DAT_1012 | 49 | Số ca kiểm thử dịch vụ ML đạt, lần chạy 10/12/2026 | `docs/bao-cao/so-lieu/test-ml-2026-12-10.log` | 2026-12-10 |
| TEST_ML_TEP_1012 | 2 tệp | Số tệp kiểm thử dịch vụ ML (`test_normalize.py` 38 ca, `test_price_index.py` 11 ca) | `docs/bao-cao/so-lieu/test-ml-2026-12-10.log` | 2026-12-10 |
| TEST_TONG_1012 | 360 | Tổng ca kiểm thử tự động ba thành phần, lần chạy 10/12/2026 (258 + 53 + 49), tất cả đạt | tính từ TEST_BE_TONG_1012, TEST_FE_TONG_1012, TEST_ML_TONG_1012 | 2026-12-10 |
| TEST_NGAY_1012 | 10/12/2026 | Ngày chạy lại kiểm thử tự động | `docs/bao-cao/so-lieu/test-backend-2026-12-10.log` | 2026-12-10 |
| KTCN_NHOM_TIM | 7 | Số ca kiểm thử chức năng nhóm Tìm kiếm và AI (TC-01 đến TC-06, TC-20) | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-10 |
| KTCN_NHOM_TIM_DAT | 6 | Số ca đạt nhóm Tìm kiếm và AI (TC-03 không đạt do thiết kế ca, thay bằng TC-04) | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-10 |
| KTCN_NHOM_QT | 3 | Số ca nhóm Quản trị, kiểm duyệt tin (TC-09 đến TC-11), đạt hết | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-10 |
| KTCN_NHOM_NC | 6 | Số ca nhóm Nhu cầu và ghép đôi (TC-12 đến TC-17), đạt hết | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-10 |
| KTCN_NHOM_TT | 2 | Số ca nhóm Tương tác và toà nhà (TC-18, TC-19), đạt hết | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-10 |
| KTCN_NHOM_MOT | 1 | Số ca của mỗi nhóm Tài khoản (TC-07) và Đăng tin (TC-08) | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` | 2026-12-10 |
| KTCN_CHAY_LAI_NGAY | 10/12/2026 | Ngày chạy lại TC-07 (đăng ký khi gửi thư lỗi) sau bản sửa PR #82, qua API trên `bigfortune_eval` | `docs/bao-cao/so-lieu/kiem-thu-nfr.md`, `kiem-thu-nfr.json` | 2026-12-10 |
| KTCN_DAT_SAU | 19 | Số ca kiểm thử chức năng đạt sau khi chạy lại TC-07 (đạt); TC-03 vẫn ghi không đạt | `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md` (mục chạy lại) | 2026-12-10 |
| NFR_CA_TONG | 10 | Số ca kiểm thử bổ sung yêu cầu phi chức năng (không tính TC-07 chạy lại) | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` | 2026-12-10 |
| NFR_CA_DAT | 8 | Số ca kiểm thử bổ sung yêu cầu phi chức năng đạt (không đạt: NFR-03 thiếu `Retry-After`, NFR-11a) | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` | 2026-12-10 |
| NFR03_LAN_CHAN | 11 | Lần tạo tin liên tiếp đầu tiên bị từ chối 429 (10 lần trước đạt 200), không có tiêu đề `Retry-After` | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` | 2026-12-10 |
| NFR08_LAN1 | 5.088,1 ms | Thời gian lần định giá đầu khi dịch vụ ML nhận kết nối nhưng không trả lời (trả 503) | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` | 2026-12-10 |
| NFR08_LAN2 | 26,6 ms | Thời gian lần định giá thứ hai ngay sau đó (ngắt mạch, trả 503 ngay) | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` | 2026-12-10 |
| NFR11_SO_LAN | 4 lần | Số lần thử gửi duyệt đồng thời cho mỗi trường hợp (cả bất động sản; căn) | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` | 2026-12-10 |
| NFR11A_VI_PHAM | 3/4 | Số lần (trên 4) hai bản nháp của cùng một bất động sản đều được nhận Chờ duyệt khi gửi đồng thời | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` | 2026-12-10 |
| NFR11B_500 | 3/4 | Số lần (trên 4) yêu cầu thua cuộc ở trường hợp căn bị chỉ mục duy nhất chặn và trả HTTP 500 (lần còn lại 409 do kiểm tra dịch vụ) | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` | 2026-12-10 |
| NFR13_GUI | 22,0 ms | Thời gian từ lúc gửi yêu cầu gửi duyệt tới khi phiên quản trị thứ hai nhận sự kiện `admin-queue` | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` | 2026-12-10 |
| NFR13_CHU | 82,0 ms | Thời gian từ lúc gửi yêu cầu duyệt tới khi chủ tin nhận sự kiện `notification` | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` | 2026-12-10 |
| NFR13_AD | 2.132,5 ms | Thời gian từ lúc gửi yêu cầu duyệt tới khi phiên quản trị thứ hai nhận `admin-queue` (sự kiện phát sau khi yêu cầu duyệt kết thúc; yêu cầu duyệt mất 2.134,2 ms vì bước gửi thư tới SMTP bị chặn) | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` | 2026-12-10 |
| YC_FR | 35 | Số yêu cầu chức năng (FR-01 đến FR-35) | `docs/bao-cao/chuong-2.md` (Bảng 2.1) | 2026-12-10 |
| YC_NFR | 13 | Số yêu cầu phi chức năng (NFR-01 đến NFR-13) | `docs/bao-cao/chuong-2.md` (Bảng 2.2) | 2026-12-10 |
| YC_UC | 24 | Số ca sử dụng (UC01 đến UC24) | `docs/bao-cao/chuong-2.md`, `phu-luc.md` (A.1, A.4) | 2026-12-10 |
| TRUY_DA_KIEM | 10 | Số FR có ca kiểm thử tự động hoặc chức năng phủ phần chính của yêu cầu (ma trận truy vết, Phụ lục E) | `docs/bao-cao/phu-luc.md` (E.3) | 2026-12-10 |
| TRUY_MOT_PHAN | 22 | Số FR chỉ được kiểm thử một phần (còn hành vi nêu trong yêu cầu chưa có ca kiểm) | `docs/bao-cao/phu-luc.md` (E.3) | 2026-12-10 |
| TRUY_CHI_MA | 3 | Số FR chưa có ca kiểm thử, chỉ kiểm tra mã (FR-10, FR-25, FR-27) | `docs/bao-cao/phu-luc.md` (E.3) | 2026-12-10 |
| EVAL_120B_TRUOC_SO | 34 câu | Số câu khớp hoàn toàn của `openai/gpt-oss-120b` trước khi sửa (34/43) | `kgs-api/eval/assistant/results_v1_truoc_khi_sua.json` (tính lại theo từng câu) | 2026-12-10 |
| EVAL_120B_SAU_SO | 39 câu | Số câu khớp hoàn toàn của `openai/gpt-oss-120b` sau khi sửa (39/43) | `kgs-api/eval/assistant/results.json` (tính lại theo từng câu) | 2026-12-10 |
| TEST_BE_TONG_1012B | 272 | Tổng số ca kiểm thử backend (xUnit), lần chạy lại thứ hai ngày 10/12/2026 trên commit `751d59e` (đã gồm PR #86, #87), tất cả đạt | `docs/bao-cao/so-lieu/test-backend-2026-12-10b.log` | 2026-12-10 |
| TEST_BE_LOP_1012B | 33 lớp | Số lớp kiểm thử backend có ca chạy, lần chạy lại thứ hai | `docs/bao-cao/so-lieu/test-backend-2026-12-10b.log` | 2026-12-10 |
| TEST_BE_TANG_1012B | 14 ca | Số ca backend tăng so với lần chạy đầu ngày 10/12/2026 (258 lên 272): `ListingSlotConstraintTests` 4 ca, `RateLimitRetryAfterTests` 10 ca của PR #87 | `test-backend-2026-12-10.log`, `test-backend-2026-12-10b.log` | 2026-12-10 |
| TEST_FE_TONG_1012B | 60 | Tổng số ca kiểm thử frontend (Vitest), lần chạy lại thứ hai, tất cả đạt | `docs/bao-cao/so-lieu/test-frontend-2026-12-10b.log` | 2026-12-10 |
| TEST_FE_TEP_1012B | 11 tệp | Số tệp kiểm thử frontend, lần chạy lại thứ hai | `docs/bao-cao/so-lieu/test-frontend-2026-12-10b.log` | 2026-12-10 |
| TEST_FE_TANG_1012B | 7 ca | Số ca frontend tăng (53 lên 60): `buildingGeometry.test.ts` 2 ca, `publicNav.test.ts` 5 ca của PR #86 | `test-frontend-2026-12-10.log`, `test-frontend-2026-12-10b.log` | 2026-12-10 |
| TEST_ML_TONG_1012B | 49 | Tổng số ca kiểm thử dịch vụ ML (pytest), lần chạy lại thứ hai, tất cả đạt | `docs/bao-cao/so-lieu/test-ml-2026-12-10b.log` | 2026-12-10 |
| TEST_TONG_1012B | 381 | Tổng ca kiểm thử tự động ba thành phần, lần chạy lại thứ hai (272 + 60 + 49), tất cả đạt | tính từ TEST_BE_TONG_1012B, TEST_FE_TONG_1012B, TEST_ML_TONG_1012B | 2026-12-10 |
| RL_RETRY_AFTER_10P | 100 giây | `Retry-After` của các chính sách cửa sổ 10 phút: độ dài một phân đoạn, làm tròn lên (600 / 6) | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` (`RetryAfterSeconds`) | 2026-12-10 |
| RL_RETRY_AFTER_XT | 50 giây | `Retry-After` của chính sách xác thực (cửa sổ 5 phút, 6 phân đoạn) | `kgs-api/kgs-api/Extensions/RateLimitingExtensions.cs` (`RetryAfterSeconds`) | 2026-12-10 |
| NFR2_CA_DAT | 10 | Số ca NFR bổ sung đạt ở lần chạy 2 (trên 10 ca), sau PR #87 | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` (Lần chạy 2) | 2026-12-10 |
| NFR2_RETRY_AFTER | 100 giây | `Retry-After` đo được ở lần tạo tin thứ 11 bị từ chối 429, lần chạy 2 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_11A_VI_PHAM | 0/4 | Số lần (trên 4) có hai tin sống cho cùng một bất động sản, lần chạy 2; mọi yêu cầu thua nhận 409 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_409 | 8/8 | Số yêu cầu thua cuộc nhận 409 (4 lần cả bất động sản, 4 lần căn), lần chạy 2; không có 500 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_08_LAN1 | 5.056,3 ms | Thời gian lần định giá đầu khi dịch vụ ML không trả lời (503), lần chạy 2 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_08_LAN2 | 3,0 ms | Thời gian lần định giá thứ hai (ngắt mạch, 503 ngay), lần chạy 2 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_13_GUI | 26,9 ms | Gửi duyệt tới khi phiên quản trị thứ hai nhận `admin-queue`, lần chạy 2 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_13_CHU | 59,7 ms | Duyệt tới khi chủ tin nhận `notification`, lần chạy 2 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_13_AD | 2.119,1 ms | Duyệt tới khi phiên quản trị thứ hai nhận `admin-queue` (yêu cầu duyệt mất 2.121,5 ms vì gửi thư thất bại), lần chạy 2 | `docs/bao-cao/so-lieu/kiem-thu-nfr.json` (lan_chay[1]) | 2026-12-10 |
| NFR2_DONG_TIN | 3 tin | Số tin kiểm thử trùng của lần chạy 1 được đóng (Status 4, Withdrawn) trên `bigfortune_eval` để migration PR #87 áp dụng được | `docs/bao-cao/so-lieu/kiem-thu-nfr.md` (Lần chạy 2) | 2026-12-10 |
| CHUP_LAI_NGAY | 10/12/2026 | Ngày chụp lại `gd-11` và `gd-19` sau PR #86 | `docs/bao-cao/so-lieu/anh-chup.md` | 2026-12-10 |
| MAY_CPU | i5-10300H | CPU của máy đo độ trễ (Intel Core i5-10300H 2,50 GHz) | `docs/bao-cao/so-lieu/do-truy-van.md` (Cấu hình máy) | 2026-12-11 |
| MAY_RAM | 23,8 GB | RAM của máy đo độ trễ | `docs/bao-cao/so-lieu/do-truy-van.md` (Cấu hình máy) | 2026-12-11 |
| KS_NGAY | 03/12/2026 | Ngày khảo sát các nền tảng bất động sản | `docs/bao-cao/so-lieu/khao-sat-nen-tang.md` | 2026-12-11 |
| KS_SO_NEN_TANG | 5 nền tảng | Số nền tảng khảo sát (3 trong nước, 2 nước ngoài) | `docs/bao-cao/so-lieu/khao-sat-nen-tang.md` | 2026-12-11 |
| KS_SO_TIEU_CHI | 8 tiêu chí | Số tiêu chí khảo sát nền tảng | `docs/bao-cao/so-lieu/khao-sat-nen-tang.md` | 2026-12-11 |
| TL_Q4_THAP | 62 | Giá trung bình của vùng giá trị thấp nhất (triệu đồng/m², khoảng), mô hình định giá đất ở Quận 4 năm 2025 | Võ Quốc Khánh và cộng sự (2026), phần tóm tắt, https://journal.vnuf.edu.vn/vi/article/view/2052 | 2026-12-11 |
| TL_Q4_CAO | 383,44 triệu đồng/m² | Giá trung bình của vùng giá trị cao nhất, cùng mô hình | Võ Quốc Khánh và cộng sự (2026), phần tóm tắt, https://journal.vnuf.edu.vn/vi/article/view/2052 | 2026-12-11 |
| PB_ASPNET | ASP.NET Core 8 | Phiên bản nền tảng máy chủ API (`net8.0`) | `kgs-api/kgs-api/kgs-api.csproj`, `kgs-api/kgs-api/Dockerfile` | 2026-12-11 |
| PB_EFCORE | 8.0 | Phiên bản EF Core (gói 8.0.25; Npgsql và NetTopologySuite 8.0.11) | `kgs-api/kgs-api/kgs-api.csproj` | 2026-12-11 |
| PB_HANGFIRE | Hangfire 1.8 | Phiên bản Hangfire (1.8.23) | `kgs-api/kgs-api/kgs-api.csproj` | 2026-12-11 |
| PB_SIGNALR | SignalR 8.0 | Phiên bản SignalR (theo .NET 8; máy khách `@microsoft/signalr` 8.0.29) | `kgs-api/kgs-api/kgs-api.csproj`, `quanly-tai-san/package.json`, `package-lock.json` | 2026-12-11 |
| PB_REACT | React 19.2 | Phiên bản React (khai báo ^19.2.0, khoá 19.2.8) | `quanly-tai-san/package.json`, `package-lock.json` | 2026-12-11 |
| PB_TS | TypeScript 5.9 | Phiên bản TypeScript (khai báo ^5.8.3, khoá 5.9.3) | `quanly-tai-san/package.json`, `package-lock.json` | 2026-12-11 |
| PB_MAPBOX | Mapbox GL JS 3.31 | Phiên bản `mapbox-gl` (3.31.0) | `quanly-tai-san/package.json`, `package-lock.json` | 2026-12-11 |
| PB_LEAFLET | Leaflet 1.9 | Phiên bản `leaflet` (1.9.4) | `quanly-tai-san/package.json`, `package-lock.json` | 2026-12-11 |
| PB_PYTHON | Python 3.12 | Phiên bản Python của dịch vụ học máy | `ml-service/Dockerfile` | 2026-12-11 |
| PB_FASTAPI | FastAPI 0.115 | Phiên bản FastAPI (0.115.6) | `ml-service/requirements.txt` | 2026-12-11 |
| PB_LGBM | LightGBM 4.5 | Phiên bản LightGBM (4.5.0) | `ml-service/requirements.txt` | 2026-12-11 |
| PB_SKLEARN | scikit-learn 1.5 | Phiên bản scikit-learn (1.5.2) | `ml-service/requirements.txt` | 2026-12-11 |
| PB_TERRAFORM | từ 1.10 | Phiên bản Terraform tối thiểu (`required_version >= 1.10`) | `deploy/terraform/app/main.tf`, `deploy/terraform/bootstrap/main.tf` | 2026-12-11 |
| MAY_PG | PostgreSQL 18 | Phiên bản máy chủ cơ sở dữ liệu cục bộ dùng để đo | `docs/bao-cao/so-lieu/do-truy-van.md` (Cách chạy lại) | 2026-12-11 |
