# CHƯƠNG 4. HIỆN THỰC GIẢI PHÁP VÀ TRIỂN KHAI

Chương này trình bày hiện thực và kết quả đo của từng giải pháp theo trình tự vấn đề, giải pháp, kết quả, hạn chế. Số đo tìm kiếm dùng dữ liệu mô phỏng do `SeedCorpusController` sinh trong cơ sở dữ liệu đánh giá `bigfortune_eval`; số liệu định giá lấy từ `ml-service/models/avm.report.json` của mô hình đang phục vụ.

## 4.1. TÌM KIẾM HỢP NHẤT VÀ TRUY VẤN KHÔNG GIAN

**Vấn đề.** Tìm kiếm (FR-01 đến FR-05), ghép đôi (FR-20), báo tin mới (FR-16) và trợ lý AI (FR-06) phải dùng chung một định nghĩa "khớp" (BR-20), nếu không người dùng có thể nhận thư báo tin mới mà trang tìm kiếm không hiện tin đó.

**Giải pháp.** Mọi điều kiện lọc nằm trong lớp tĩnh thuần `ListingSearchFilter` ở tầng miền: nhận `PublicListingSearchQuery`, trả `IQueryable<Listing>` chưa thực thi, để EF Core và NetTopologySuite dịch thành một câu SQL gồm cả điều kiện thuộc tính lẫn không gian. Hình 4.1 cho thấy năm nơi dùng chung bộ lọc; trợ lý AI chỉ sinh bộ lọc rồi gọi đúng điểm cuối tìm kiếm.

![](hinh/so-do-4-1.png)

**Hình 4.1.** Một bộ lọc dùng chung cho năm nơi trong BigFortune

Trong Đoạn mã 4.1, trần chi phí so trên tổng giá thuê và các phí cố định (FR-04); bán kính dịch thành `ST_DWithin`, vùng đi lại thành `ST_Intersects`, phép PostGIS hỗ trợ cho kiểu `geography` (PostGIS Development Group, n.d.).

```csharp
var q = source.Where(l => l.Status == ListingStatus.Approved);
// ... điều kiện loại tin, khu vực chuẩn hoá, giá, diện tích, nội quy, tiện nghi
if (query.TotalCostMax is not null)
    q = q.Where(l => l.Price + (l.Terms.ServiceFee ?? 0)
                   + (l.Terms.ParkingFee ?? 0)
                   + (l.Terms.InternetFee ?? 0) <= query.TotalCostMax);
if (origin is not null && query.RadiusMeters is not null)
    q = q.Where(l => l.Asset.Location != null
                  && EF.Functions.IsWithinDistance(
                         l.Asset.Location, origin, query.RadiusMeters.Value, true));
if (area is not null)
    q = q.Where(l => l.Asset.Location != null && l.Asset.Location.Intersects(area));
return q;
```

**Đoạn mã 4.1.** Lõi của bộ lọc dùng chung (`kgs-api/kgs-api/Domain/Rules/ListingSearchFilter.cs`)

Vùng đi lại (isochrone) là tập điểm đến được trong một thời gian theo mạng đường thật, lấy từ Mapbox Isochrone API (Mapbox, n.d.-a); `TravelArea` nhận đa giác tối đa 300 đỉnh, sửa cạnh tự cắt bằng `Buffer(0)`, và giao diện gửi kèm vòng tròn bao ngoài vùng. <!-- nguon: ISO_MAX_DINH --> Lớp giá/m² (FR-05) gom tin theo ô lưới của khung nhìn, đọc tối đa 50.000 dòng; <!-- nguon: LUOI_MAX_DONG --> `WardBoundaries` dùng cây STRtree tra phường mới chứa một toạ độ; tiện ích quanh tin (FR-09) lấy từ Mapbox Tilequery (Mapbox, n.d.-c) trong bán kính 1.000 m. <!-- nguon: TIEN_ICH_BAN_KINH -->

**Kết quả.** Thực nghiệm so vùng đi lại 15 phút, lấy theo hồ sơ `driving` của Mapbox (giao diện dùng chung hồ sơ này cho xe máy và ô tô), với vòng tròn có bán kính bằng khoảng cách trung bình từ điểm gốc tới các đỉnh đa giác, đếm tin bằng chính điểm cuối tìm kiếm (Bảng 4.1). <!-- nguon: ISO_PHUT -->

**Bảng 4.1.** Số tin theo vùng đi lại và theo vòng tròn bán kính tương đương (dữ liệu mô phỏng)

| Điểm gốc | Bán kính (m) | Vòng tròn | Vùng đi lại | Cả hai | Chỉ vòng tròn | Chỉ vùng đi lại |
|---|---|---|---|---|---|---|
| Trung tâm Quận 1 | 3.387 | 7.869 | 7.300 | 6.769 | 1.100 | 531 <!-- nguon: ISO_Q1_BK, ISO_Q1_VT, ISO_Q1_ISO, ISO_Q1_CHUNG, ISO_Q1_CHI_VT, ISO_Q1_CHI_ISO --> |
| Bình Thạnh | 3.327 | 4.004 | 4.357 | 3.813 | 191 | 544 <!-- nguon: ISO_BT_BK, ISO_BT_VT, ISO_BT_ISO, ISO_BT_CHUNG, ISO_BT_CHI_VT, ISO_BT_CHI_ISO --> |
| Thủ Đức | 4.654 | 1.993 | 1.993 | 1.993 | 0 | 0 <!-- nguon: ISO_TD_BK, ISO_TD_SO_TIN, ISO_TD_LECH --> |

*(Nguồn: Tác giả, 2026, đếm trên cơ sở dữ liệu `bigfortune_eval`)*

Ở Trung tâm Quận 1, 14,0% số tin trong vòng tròn không tới được trong thời gian đã chọn, 7,3% số tin tới được lại nằm ngoài vòng tròn; ở Bình Thạnh là 4,8% và 12,5%. <!-- nguon: ISO_Q1_TL_VT, ISO_Q1_TL_ISO, ISO_BT_TL_VT, ISO_BT_TL_ISO --> Ở Thủ Đức hai tập trùng nhau do dữ liệu mô phỏng chỉ rải quanh tâm quận. Trên 23.926 tin, truy vấn bán kính 2 km đạt p50 48,2 ms, p95 68,9 ms, có dùng chỉ mục GiST; <!-- nguon: EVAL_SO_TIN, DO_BANKINH_P50, DO_BANKINH_P95 --> vùng đi lại kèm vòng tròn bao đạt p95 348,9 ms, lớp giá/m² đạt p95 77,8 ms, đều dưới một giây (NFR-01). <!-- nguon: DO_VUNGVONG_P95, DO_LUOIGIA_P95 -->

**Hạn chế.** Truy vấn chỉ có `within` không dùng chỉ mục GiST mà quét tuần tự rồi lọc `st_intersects`, p50 367,6 ms, chậm hơn truy vấn bán kính khoảng 7,6 lần; <!-- nguon: DO_VUNG_P50, DO_VUNG_GAP --> trường hợp này chỉ xảy ra khi gọi thẳng API vì giao diện web luôn gửi kèm vòng tròn bao. Khi lưu bộ lọc hoặc nhu cầu, `SavedSearchService` bỏ vùng đi lại, vì điều khoản Mapbox không cho lưu vùng này để dùng lại, và chỉ giữ vòng tròn bao; thư báo tin mới và ghép đôi vì vậy có thể gồm cả tin ngoài vùng đi lại. Dữ liệu mô phỏng không phản ánh phân bố thị trường, và số đo là độ trễ một người dùng, không phải thông lượng dưới tải.

## 4.2. TÌM KIẾM BẰNG NGÔN NGỮ TỰ NHIÊN VÀ TRỢ LÝ GIỌNG NÓI KIGI

**Vấn đề.** FR-06 đến FR-08 cho mô tả nhu cầu bằng câu hoặc giọng nói; rủi ro là mô hình ngôn ngữ sinh tin không có thật hoặc tự thêm điều kiện.

**Giải pháp.** Theo mục 3.2.1 (NFR-10, BR-26), mô hình chỉ dịch câu thành bộ lọc của mục 4.1. `SearchAssistantService` gửi tới Groq (Groq, n.d.), dịch vụ bên thứ ba, câu người dùng, danh sách khu vực có tin và bộ lọc lần trước, yêu cầu đầu ra có cấu trúc (structured output) là JSON đúng một lược đồ; `GroqChatClient` lùi sang mô hình dự phòng khi hết hạn mức hoặc lỗi, mỗi lần chờ tối đa 20 giây. <!-- nguon: TO_TRO_LY --> `Validate()` kiểm lại đầu ra: khu vực chỉ nhận giá trị có thật, số ngoài miền hợp lý bị bỏ, tiện nghi chỉ thành điều kiện cứng khi câu nhấn mạnh; hai quy tắc thêm sau đánh giá là coi giá thuê trên 2 tỷ đồng mỗi tháng là nhầm đơn vị nghìn lần và đổi "khoảng X" thành khoảng cộng trừ một phần mười. <!-- nguon: TRO_LY_NGUONG_NHAM -->

KiGi dùng Gemini Live API (Google, n.d.), cũng là dịch vụ bên thứ ba: máy chủ chỉ cấp token tạm dùng một lần, phiên tối đa 3 phút (NFR-06), trình duyệt gửi âm thanh PCM 16 kHz thẳng tới Gemini nên máy chủ không giữ âm thanh. <!-- nguon: PHIEN_GIONG_NOI, VOICE_PCM_VAO --> Khi Gemini gọi hàm (function calling) `cap_nhat_nhu_cau`, trình duyệt chuyển mô tả qua đúng điểm cuối của trợ lý gõ, đếm tin khớp và tính bằng mã điều kiện còn thiếu (`lib/voice/kigiTools.ts`) để KiGi đọc lên.

**Kết quả.** Bộ đánh giá 43 câu tự gán nhãn (mục E.4 Phụ lục E) chạy qua đúng điểm cuối thật, số tiền chấm với sai số 3%; "khớp hoàn toàn" là mọi điều kiện cứng đúng và không thêm điều kiện nào, precision thấp nghĩa là trợ lý tự thêm điều kiện (Bảng 4.2). <!-- nguon: EVAL_TRO_LY_SO_CAU, EVAL_SAI_SO_TIEN -->

**Bảng 4.2.** Kết quả đánh giá trợ lý AI trước và sau khi bổ sung quy tắc kiểm tra

| Mô hình | Lần chạy | Khớp hoàn toàn | Precision | Recall | p50 | p95 |
|---|---|---|---|---|---|---|
| `openai/gpt-oss-120b` (chính) | Trước | 79% | 95% | 93% | 1.304 ms | 1.470 ms <!-- nguon: EVAL_120B_TRUOC_KHOP, EVAL_120B_TRUOC_P, EVAL_120B_TRUOC_R, EVAL_120B_TRUOC_P50, EVAL_120B_TRUOC_P95 --> |
| `openai/gpt-oss-120b` (chính) | Sau | 91% | 98% | 98% | 1.304 ms | 1.587 ms <!-- nguon: EVAL_120B_SAU_KHOP, EVAL_120B_SAU_P, EVAL_120B_SAU_R, EVAL_120B_SAU_P50, EVAL_120B_SAU_P95 --> |
| `qwen/qwen3.8-27b` | Trước | 77% | 92% | 95% | 665 ms | 820 ms <!-- nguon: EVAL_QWEN_TRUOC_KHOP, EVAL_QWEN_TRUOC_P, EVAL_QWEN_TRUOC_R, EVAL_QWEN_TRUOC_P50, EVAL_QWEN_TRUOC_P95 --> |
| `qwen/qwen3.8-27b` | Sau | 88% | 97% | 99% | 675 ms | 791 ms <!-- nguon: EVAL_QWEN_SAU_KHOP, EVAL_QWEN_SAU_P, EVAL_QWEN_SAU_R, EVAL_QWEN_SAU_P50, EVAL_QWEN_SAU_P95 --> |
| `openai/gpt-oss-20b` | Trước | 51% | 87% | 89% | 893 ms | 1.099 ms <!-- nguon: EVAL_20B_TRUOC_KHOP, EVAL_20B_TRUOC_P, EVAL_20B_TRUOC_R, EVAL_20B_TRUOC_P50, EVAL_20B_TRUOC_P95 --> |

*(Nguồn: `kgs-api/eval/assistant/results_v1_truoc_khi_sua.md`, `results.md`)*

Với mô hình chính, khớp hoàn toàn tăng từ 79% lên 91%, nhận ra mong muốn mềm từ 60% lên 100%, độ trễ p50 không đổi; <!-- nguon: EVAL_120B_TRUOC_KHOP, EVAL_120B_SAU_KHOP, EVAL_120B_MONG_MUON_TRUOC, EVAL_120B_MONG_MUON_SAU --> cải thiện đến từ mã kiểm tra phía máy chủ chứ không từ đổi mô hình.

**Hạn chế.** Cùng 43 câu này vừa dùng để tìm lỗi vừa dùng để đo mức cải thiện, nên tỷ lệ 91% có thể lạc quan hơn khi gặp câu mới. <!-- nguon: EVAL_TRO_LY_SO_CAU, EVAL_120B_SAU_KHOP --> Bộ câu nhỏ, do người viết gán nhãn, mô hình dự phòng cuối chưa chạy lại sau khi sửa; KiGi mới được kiểm thử bước cấp phiên, chưa đánh giá chất lượng nhận dạng giọng nói.

## 4.3. GHÉP ĐÔI CUNG – CẦU HAI CHIỀU VÀ SÀNG LỌC NHU CẦU

**Vấn đề.** FR-18 đến FR-21 cho người tìm nhà đăng nhu cầu ẩn danh để người đăng tin chủ động mời, đòi hỏi giữ riêng tư, chống lạm dụng và dùng cùng định nghĩa "khớp" với tìm kiếm.

**Giải pháp.** Nhu cầu là bộ lọc đã lưu bật cờ mở cho chủ nhà, kèm lời nhắn và hạn mở 30 ngày. <!-- nguon: BR_HAN_NHU_CAU --> `MatchmakingService` (mục 3.2.2) xét tối đa 300 nhu cầu mới nhất mỗi lượt để số truy vấn không tăng theo tổng số nhu cầu, loại trước trong bộ nhớ nhu cầu khác loại tin hoặc khác tỉnh, rồi kiểm phần còn lại bằng `SavedSearchService.BuildMatchQuery`, tức bộ lọc của mục 4.1; "gần khớp theo giá" nới trần giá thêm 10%. <!-- nguon: BR_QUET_NHU_CAU, BR_GAN_KHOP --> Người đăng tin chỉ thấy bí danh và tiêu chí, gửi tối đa 30 lời mời mỗi ngày, lời mời hết hạn sau 14 ngày; danh tính người tìm chỉ mở khi họ nhận lời (BR-24, NFR-07). <!-- nguon: BR_LOI_MOI_NGAY, BR_HAN_LOI_MOI -->

Sàng lọc (FR-19, BR-17) dùng luật trong lớp thuần `DemandScreening`: biểu thức chính quy bắt đường liên kết, thư điện tử, số điện thoại kể cả khi viết tách hoặc thay chữ số bằng chữ, cụm từ rao vặt; tài khoản chưa xác thực thư hoặc mở quá 3 nhu cầu trong 24 giờ bị giữ lại chờ quản trị viên duyệt (FR-31). <!-- nguon: BR_DANG_DAY, BR_CUA_SO_DANG_DAY --> Tác vụ Hangfire `saved-search-alerts` báo tin mới khớp hằng ngày, cũng qua `BuildMatchQuery`.

**Kết quả.** Các luật nhu cầu và ghép đôi có 83 ca kiểm thử đơn vị độc lập với cơ sở dữ liệu, riêng `DemandScreeningTests` 40 ca, đều đạt trong lần chạy ngày 03/12/2026 (NFR-12). <!-- nguon: TEST_NHU_CAU_TONG, TEST_SANG_LOC, TEST_NGAY --> Luồng đăng, mời, nhận lời và các ca âm tính được kiểm thử chức năng ở Chương 5.

**Hạn chế.** Khi số nhu cầu mở vượt giới hạn quét, nhu cầu cũ hơn không được xét trong lượt đó; luật sàng lọc có thể bị vượt qua bởi cách viết mới.

## 4.4. MÔ HÌNH ĐỊNH GIÁ TỰ ĐỘNG

Mô hình định giá tự động AVM (Automated Valuation Model) phục vụ FR-24 đến FR-26, đáp ứng mục tiêu 3a và góp một phần vào mục tiêu 3b, chỉ cho bất động sản bán; giá trong dữ liệu là **giá rao bán**, không phải giá giao dịch, nên kết quả là mốc tham khảo về mặt bằng giá rao. Hình 4.2 tóm tắt quy trình.

![](hinh/so-do-4-2.png)

**Hình 4.2.** Quy trình xây dựng và phục vụ mô hình định giá

### 4.4.1. Dữ liệu và mô hình

Dữ liệu lấy từ bộ công khai `tinixai/vietnam-real-estates` (TiniX AI, 2026), giấy phép CC BY-NC 4.0 chỉ cho dùng phi thương mại, gồm 3.500.744 dòng trong 10 tệp, đăng từ 01/06/2025 đến 31/03/2026. <!-- nguon: BDL_GIAY_PHEP, BDL_TONG_DONG, BDL_SO_TEP, BDL_KY_DANG --> Đồ án chỉ dùng 3 tệp đầu, 1.050.225 dòng thô, vì lượng này đủ để huấn luyện trên máy cá nhân và rút ngắn mỗi vòng thử nghiệm. <!-- nguon: AVM_SO_TEP, NB01_DONG_THO --> `training/prepare_data.py` chuẩn hoá địa danh, loại dòng có giá, diện tích, giá/m² ngoài ngưỡng hoặc thiếu tỉnh, quận và bỏ tin trùng; còn 637.598 tin, đăng từ 01/06/2025 đến 29/09/2025, với 15 đặc trưng về địa danh, quy mô, cấu trúc, mặt tiền, tháng đăng. <!-- nguon: AVM_ROWS_TOTAL, AVM_KY_DANG, AVM_SO_DAC_TRUNG --> Dữ liệu chia theo thời gian để mô phỏng định giá tin tương lai: 15% tin mới nhất làm tập kiểm tra (95.532 mẫu), 10% cuối phần còn lại làm tập kiểm định. <!-- nguon: AVM_TEST_FRAC, AVM_TEST, AVM_VALID_FRAC -->

Ba mô hình nền làm mốc: trung vị giá/m² toàn quốc, trung vị theo quận, hồi quy Ridge (Hoerl & Kennard, 1970). Mô hình chính là LightGBM, cây tăng cường độ dốc dùng histogram để huấn luyện nhanh trên dữ liệu lớn (Ke & nnk., 2017), học log giá; tốc độ học 0,05, trần 3.000 vòng, dừng sớm sau 100 vòng không cải thiện. <!-- nguon: AVM_LR, AVM_TRAN_VONG, AVM_ES --> Theo chuẩn AVM của International Association of Assessing Officers (2018), MdAPE là trung vị sai số phần trăm tuyệt đối, PPE10, PPE20 là tỷ lệ dự đoán lệch không quá 10%, 20%; RMSLE là căn trung bình bình phương sai số trên thang log. Bảng 4.3 so sánh bốn mô hình.

**Bảng 4.3.** So sánh các mô hình định giá trên tập kiểm tra

| Mô hình | MdAPE | PPE10 | PPE20 | RMSLE |
|---|---|---|---|---|
| Trung vị giá/m² toàn quốc | 56,71% | 7,98% | 16,10% | 1,103 <!-- nguon: AVM_BASE_QUOC, AVM_PPE10_QUOC, AVM_PPE20_QUOC, AVM_RMSLE_QUOC --> |
| Trung vị giá/m² theo quận | 33,71% | 16,38% | 31,43% | 0,621 <!-- nguon: AVM_BASE_QUAN, AVM_PPE10_QUAN, AVM_PPE20_QUAN, AVM_RMSLE_QUAN --> |
| Hồi quy Ridge | 26,83% | 19,67% | 38,48% | 0,496 <!-- nguon: AVM_BASE_RIDGE, AVM_PPE10_RIDGE, AVM_PPE20_RIDGE, AVM_RMSLE_RIDGE --> |
| LightGBM | 17,44% | 31,11% | 55,46% | 0,369 <!-- nguon: AVM_MDAPE, AVM_PPE10, AVM_PPE20, AVM_RMSLE_LGBM --> |

*(Nguồn: `ml-service/models/avm.report.json`, huấn luyện ngày 06/09/2026)* <!-- nguon: AVM_NGAY -->

**Kết quả.** LightGBM giảm MdAPE từ 26,83% của mô hình nền tốt nhất xuống 17,44%, sai số tuyệt đối trung vị khoảng 1,20 tỷ đồng. <!-- nguon: AVM_BASE_RIDGE, AVM_MDAPE, AVM_MEDAE_LGBM --> Ridge không dùng cột phường, vì mã hoá hàng nghìn phường làm ma trận quá lớn, nên một phần chênh lệch có thể đến từ thông tin này chứ không chỉ từ thuật toán. Theo tổng gain, quận đóng góp 40,47% và diện tích 22,08%. <!-- nguon: AVM_GAIN_DISTRICT, AVM_GAIN_AREA --> Mô hình đang phục vụ có `best_iteration` bằng đúng trần 3.000, <!-- nguon: AVM_BEST_ITER --> tức dừng sớm chưa kích hoạt và mô hình còn có thể cải thiện; đường học và các biểu đồ bổ sung ở mục D.2 Phụ lục D.

### 4.4.2. Khoảng dự đoán và tích hợp

Độ rộng khoảng giá ban đầu được đặt tay; đo trên tập kiểm tra, "khoảng 80%" chỉ chứa giá rao từ 34,2% đến 53,1% số lần. <!-- nguon: AVM_PHU_CU_THAP, AVM_PHU_CU_TB --> Đồ án thay bằng dự đoán phù hợp chia tách (split conformal prediction), cho khoảng có bảo đảm độ phủ mà không cần giả định phân phối sai số, chỉ cần dữ liệu hiệu chỉnh và dữ liệu mới hoán đổi được (Lei & nnk., 2018; Vovk & nnk., 2005). Với mỗi mức tin cậy, gọi $r_1 \le \dots \le r_n$ là phần dư $|\log y - \log \hat y|$ trên tập kiểm định (tập này dùng cả cho dừng sớm, nhưng dừng sớm chưa kích hoạt nên không làm lệch hiệu chỉnh):

$$\hat q = r_{\lceil (n+1)(1-\alpha) \rceil}, \qquad [\,\hat y\, e^{-\hat q},\ \hat y\, e^{\hat q}\,] \qquad (4.1)$$

trong đó $1-\alpha$ là độ phủ mục tiêu 80% (`training/calibrate_interval.py`). <!-- nguon: AVM_MUC_PHU --> Mức tin cậy do luật trong `app/predict.py` quyết định: khu vực dưới 30 tin thì thấp, người dùng khai ít thông tin thì trung bình, còn lại cao (Bảng 4.4). <!-- nguon: AVM_KV_TOI_THIEU -->

**Bảng 4.4.** Độ phủ của khoảng giá 80% trên tập kiểm tra trước và sau hiệu chỉnh

| Mức tin cậy | Số tin kiểm tra | Biên ± cũ (log) | Độ phủ cũ | Biên ± mới (log) | Độ phủ mới |
|---|---|---|---|---|---|
| Cao | 28.487 | 0,12 | 39,6% | 0,327 | 78,7% <!-- nguon: AVM_NT_CAO, AVM_RONG_CU_CAO, AVM_PHU_CU_CAO, AVM_RONG_MOI_CAO, AVM_COVER_CAO --> |
| Trung bình | 66.661 | 0,20 | 53,1% | 0,400 | 79,3% <!-- nguon: AVM_NT_TB, AVM_RONG_CU_TB, AVM_PHU_CU_TB, AVM_RONG_MOI_TB, AVM_COVER_TB --> |
| Thấp | 492 | 0,32 | 34,2% | 0,854 | 75,2% <!-- nguon: AVM_NT_THAP, AVM_RONG_CU_THAP, AVM_PHU_CU_THAP, AVM_RONG_MOI_THAP, AVM_COVER_THAP --> |

*(Nguồn: `ml-service/models/avm.report.json`, khoá `interval_calibration`)*

Cả ba nhóm đều hơi dưới mục tiêu, nhóm cao 78,7%, nhóm thấp ít mẫu chỉ 75,2%, có thể do tin kiểm tra mới hơn tin hiệu chỉnh. <!-- nguon: AVM_COVER_CAO, AVM_COVER_THAP --> `ml-service` (FastAPI) nạp mô hình một lần khi khởi động; máy chủ API gọi qua `ValuationService` có thời gian chờ và ngắt mạch (mục 3.2.4); kết quả dùng ở trang định giá, ô giá tham khảo khi đăng tin bán và bảng so sánh tin.

**Hạn chế.** Mô hình học từ giá rao trong khoảng bốn tháng của phần dữ liệu đã chọn, nên phản ánh kỳ vọng người bán, không phải giá chốt; vị trí chỉ vào mô hình qua tên tỉnh, quận, phường, không có toạ độ hay khoảng cách; `best_iteration` chạm trần cho thấy chưa hội tụ; độ phủ chỉ được bảo đảm khi dữ liệu mới giống dữ liệu hiệu chỉnh.

## 4.5. CHỈ SỐ GIÁ THEO PHƯƠNG PHÁP HEDONIC

**Vấn đề.** FR-26 cần cho biết giá khu vực lên hay xuống, nhưng trung vị giá/m² theo tuần đổi theo cơ cấu tin: tuần nhiều tin ở khu đắt thì trung vị tăng dù không căn nào đổi giá. Sổ tay `02_chi_so_gia_hedonic.ipynb` (lần chạy Colab đã lưu) cho thấy biến động trung vị thô tương quan 0,81 với một chỉ số chỉ phản ánh thay đổi cơ cấu. <!-- nguon: NB02_TUONG_QUAN -->

**Giải pháp.** Phương pháp hedonic coi giá là tổng giá ngầm của các đặc điểm (Rosen, 1974); hồi quy log giá trên đặc điểm cùng biến giả tuần thì hệ số tuần đo thay đổi giá khi giữ cố định đặc điểm (Eurostat & nnk., 2013). `training/build_index.py` giải ma trận thưa 633.385 × 1.520 bằng Ridge, chỉ giữ tuần có từ 3.000 tin, và tính riêng cho 20 quận đủ tin; tuần gốc bằng 100, chỉ số tuần $t$ là $100 \cdot e^{\beta_t - \beta_0}$. <!-- nguon: NB02_MA_TRAN, NB02_NGUONG_MAU, NB02_SO_QUAN --> `app/price_index.py` dự báo một tuần tới bằng ba cách, chọn cách có sai số kiểm tra lùi nhỏ nhất trên 4 tuần cuối và chỉ gắn cờ `reliable` khi sai số dưới 2%. <!-- nguon: PI_KIEM_TRA_LUI, PI_NGUONG_TIN_CAY -->

**Kết quả.** Hình 4.3 so chỉ số hedonic với trung vị thô toàn quốc: dao động 2,36 điểm/tuần so với 4,23 điểm/tuần, <!-- nguon: NB02_DAO_DONG_HEDONIC, NB02_DAO_DONG_THO --> thay đổi cả kỳ +6,02 điểm so với +8,02 điểm. <!-- nguon: NB02_DOI_HEDONIC, NB02_DOI_THO --> Dự báo tốt nhất có sai số kiểm tra lùi 2,723%, trên ngưỡng, nên trang chỉ số giá không đưa ra dự báo. <!-- nguon: NB02_SAI_SO_LUI -->

![](hinh/nb02-2.png)

**Hình 4.3.** Chỉ số giá hedonic và trung vị thô theo tuần, toàn quốc (sổ tay 02, lần chạy Colab đã lưu)

**Hạn chế.** Chuỗi chỉ có 17 trong 19 tuần đủ mẫu của phần dữ liệu đã chọn, quá ngắn cho xu hướng dài hạn hay dự báo; tuần ít tin vẫn gây sụt đột ngột. <!-- nguon: NB02_TUAN_DU_MAU -->

## 4.6. TRỰC QUAN HOÁ TOÀ NHÀ VÀ CĂN 3D

**Vấn đề và giải pháp.** Người tìm nhà cần biết căn ở tầng nào, phía nào, còn trống không (FR-11, FR-15). Từ đường viền, số tầng và danh sách căn chủ nhà khai, `lib/buildingGeometry.ts` chiếu toạ độ sang mặt phẳng mét, xoay khung theo trục dài, chia hai dãy căn hai bên hành lang rồi cắt từng ô theo đường viền bằng thuật toán Sutherland–Hodgman (Sutherland & Hodgman, 1974). Mỗi căn là một khối `fill-extrusion` của Mapbox GL JS (Mapbox, n.d.-b), xếp theo tầng, tô màu theo trạng thái. Hình 4.4 chụp một toà nhà thử nghiệm có mọi căn đều trống.

![](hinh/gd-11-toa-nha-3d.png)

**Hình 4.4.** Mô hình toà nhà 3D: thanh chọn tầng, căn đang chọn cùng tin của căn và chú giải trạng thái

**Kết quả.** Không cần tệp mô hình 3D, thứ chủ nhà hiếm khi có: toà nhà nào đã khai đường viền cũng có hình, và màu căn lấy từ trạng thái hiện có mỗi lần tải dữ liệu.

**Hạn chế.** Mặt bằng căn chỉ là sơ đồ minh hoạ, không phải bản vẽ kiến trúc.

## 4.7. KIỂM SOÁT CHẤT LƯỢNG VÀ MINH BẠCH THÔNG TIN

**Giải pháp.** Mục tiêu 3b được đáp ứng một phần bằng quy tắc và quy trình: mọi tin qua kiểm duyệt, mỗi quyết định ghi `ListingModerationEvent` kèm lý do (FR-30); báo vi phạm có lý do cấu trúc, `ReportOutcomes` quyết định gỡ, đóng hay yêu cầu sửa (FR-22, FR-32, BR-10); nhãn chính chủ hoặc môi giới; `ListingTerms` lưu phí, cọc, nội quy để hiện tổng chi phí cố định; giá tin bán được so với khoảng giá của mục 4.4.2 và chỉ cảnh báo khi nằm ngoài khoảng, trừ khi mô hình tự nhận độ tin cậy thấp (`lib/priceBand.ts`).

**Kết quả.** Mọi tin công khai đều đã qua kiểm duyệt có lưu vết, và chi phí cố định hiện thành con số tổng (ảnh ở mục D.1 Phụ lục D).

**Hạn chế.** Đồ án chưa có thành phần học máy nhận diện tin bất thường hay tin trùng và chưa có điểm tin cậy tổng hợp cho từng tin.

## 4.8. SẢN PHẨM ĐẠT ĐƯỢC

Các hình sau là giao diện tiêu biểu, chụp với dữ liệu trình diễn hoặc mô phỏng: Hình 4.5 là tìm nhà theo vùng đi lại trên bản đồ (FR-03); Hình 4.6 là kết quả trợ lý AI, điều kiện hiểu được hiện thành chip bộ lọc sửa được (FR-06, FR-07); Hình 4.7 là nhu cầu đang mở và lời mời xem nhà của người tìm nhà (FR-18, FR-21); Hình 4.8 là ô giá tham khảo khi đăng tin bán (FR-25), trong đó nhãn "giá thật" của giao diện là giá rao bán trong dữ liệu.

![](hinh/gd-04-vung-isochrone.png)

**Hình 4.5.** Tìm nhà theo vùng đi lại trên bản đồ

![](hinh/gd-06b-tro-ly-ai-ket-qua.png)

**Hình 4.6.** Kết quả tìm bằng câu tự nhiên của trợ lý AI

![](hinh/gd-19-loi-moi-co-du-lieu.png)

**Hình 4.7.** Nhu cầu đang mở và lời mời xem nhà của người tìm nhà

![](hinh/gd-17-dang-tin-goi-y-gia.png)

**Hình 4.8.** Gợi ý giá tham khảo khi đăng tin bán

Mục D.1 Phụ lục D có thêm trang chi tiết tin với vùng đi bộ, tiện ích lân cận và thẻ toà nhà 3D (FR-09, FR-11), hàng đợi kiểm duyệt của quản trị viên (FR-30) và các màn hình khác.

## 4.9. ĐÓNG GÓI, TÍCH HỢP LIÊN TỤC VÀ MÃ HẠ TẦNG

**Đóng gói.** Mỗi thành phần có một Dockerfile (Docker Inc., n.d.): ảnh API và web dựng nhiều giai đoạn, ảnh API và học máy chạy bằng người dùng không phải root, cả ba có `HEALTHCHECK`; ảnh học máy không chứa mô hình mà gắn tệp mô hình chỉ đọc lúc chạy. `deploy/docker-compose.prod.yml` ghép ba container như mục 3.6.1.

**Tích hợp và triển khai liên tục.** Hình 4.9 mô tả quy trình CI/CD (Continuous Integration / Continuous Delivery) trên GitHub Actions (GitHub, n.d.). `ci.yml` chạy 5 job song song: kiểm thử API, kiểm tra kiểu, kiểm thử Vitest và dựng web, pytest cho dịch vụ học máy, `terraform fmt` và `validate` cho hạ tầng, dựng thử ảnh Nginx; lần chạy gần nhất trên nhánh của đồ án có cả 5 job đạt. <!-- nguon: CI_JOB -->

![](hinh/so-do-4-9.png)

**Hình 4.9.** Quy trình tích hợp và triển khai liên tục

**Mã hạ tầng và quy trình.** Hạ tầng AWS ở mục 3.6.2 được viết bằng Terraform (HashiCorp, n.d.), tách theo vòng đời: `terraform/bootstrap` cho tài nguyên lâu dài (DNS, chứng chỉ, ECR, bucket, vai trò OIDC), `terraform/app` cho phần dựng, xoá theo nhu cầu (mạng, ALB, ASG, RDS). Máy mới chạy `user-data.sh.tftpl` rồi `start.sh` đọc thẻ phiên bản và bí mật từ Parameter Store, tải mô hình, chạy Docker Compose. Theo `deploy.yml`, ảnh được đẩy lên ECR với thẻ là mã commit, xác thực bằng OIDC thay cho khoá dài hạn, rồi ASG được làm mới máy (instance refresh) (Amazon Web Services, n.d.-a), giữ tối thiểu 50% máy khoẻ; quay lui là chạy lại với thẻ của bản cũ. Các bước cài đặt và dựng hạ tầng ở mục D.3 Phụ lục D. <!-- nguon: DEP_MIN_KHOE -->

## 4.10. TIỂU KẾT

Chương 4 đã hiện thực các giải pháp trọng tâm: bộ lọc dùng chung với tìm theo vùng đi lại; trợ lý AI chỉ dịch câu thành bộ lọc, đạt 91% khớp hoàn toàn; <!-- nguon: EVAL_120B_SAU_KHOP --> ghép đôi ẩn danh có sàng lọc bằng luật; LightGBM đạt MdAPE 17,44% trên giá rao với khoảng giá hiệu chỉnh; <!-- nguon: AVM_MDAPE --> chỉ số hedonic; toà nhà 3D; kiểm soát chất lượng ở mức một phần; đóng gói, CI và mã hạ tầng. Chương 5 đánh giá hệ thống tích hợp.
