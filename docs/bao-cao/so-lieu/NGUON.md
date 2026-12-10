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
| NB02_TUAN_DU_MAU | 17 / 19 tuần | Số tuần đủ mẫu trên tổng số tuần | `ml-service/notebooks/02_chi_so_gia_hedonic.ipynb`, ô Tổng kết, lần chạy Colab đã lưu | 2026-12-03 |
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
