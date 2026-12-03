# BigFortune — Brainstorming đề cương Báo cáo tốt nghiệp (phiên 1)

> Tài liệu làm việc, chưa phải nội dung báo cáo. Ngày 03/12/2026, đối chiếu trên nhánh
> `final_bctn_bigfortune`. Ký hiệu: **[TT]** thực tế đã kiểm trong code/tệp · **[SL]** suy luận ·
> **[ĐX]** đề xuất · **[CXN]** cần bạn xác nhận.

---

## A. Những gì đã kiểm tra

| Nguồn | Kết quả kiểm |
|---|---|
| `SoDo_KGS_VoHoangTuan_v4.drawio` | **49 trang** (không phải 51) — 42 hình + 7 bảng; không có phiên bản khác trong thư mục `BaoCaoTotNghiep` [TT] |
| `VoHoangTuan_De_Cuong_Tot_Nghiep_CNTT.docx` (cùng thư mục) | Đề cương đã đăng ký — **lệch đáng kể so với sản phẩm**, xem mục B.3 [TT] |
| `BM09 BCTN - 04 Mẫu bìa` | Chỉ có trang bìa: Trường ĐH Thủ Dầu Một – Viện Công nghệ số, cỡ chữ từng dòng; **không có** quy định lề, phông thân bài, giãn dòng, kiểu trích dẫn [TT] |
| `docs/thiet-ke-he-thong.md`, `thiet-ke-co-so-du-lieu.md` | Đánh số hình trùng với drawio (2.3 → 2.23); có Hình 1.1, 2.2 chỉ ở dạng mô tả, không có trong drawio [TT] |
| Mã nguồn | 24 controller, 118 endpoint, 32 route giao diện, 22 bảng (snapshot), 32 migration [TT] |
| Kiểm thử | Backend: 26 tệp xUnit, 186 test method → **253 test case** (đã chạy pass ngày 02/12); Frontend: 9 tệp Vitest, 49 khối `it/test`; ML: 2 tệp pytest [TT] |
| Đánh giá trợ lý AI | `kgs-api/eval/assistant/`: bộ **43 câu** tự gán nhãn, có kết quả **trước/sau khi sửa** (gpt-oss-120b: khớp hoàn toàn 79% → 91%) [TT] |
| Notebook ML | `01_mo_hinh_dinh_gia_AVM.ipynb` (54 ô, 6 biểu đồ, chạy trên Colab), `02_chi_so_gia_hedonic.ipynb` (35 ô, 3 biểu đồ) — **có output đã lưu** [TT] |
| `ml-service/models/avm.report.json` | Báo cáo của mô hình **đang phục vụ** — số liệu **lệch nhẹ** so với notebook (xem B.4) [TT] |
| AWS / DevOps | 3 trạng thái khác nhau giữa các nhánh (xem B.5) [TT] |
| Bí mật | Quét mẫu khoá trên tệp được git theo dõi: **không phát hiện**. `appsettings.Development.json`, `.env`, `.env.local` chỉ có cục bộ, đã gitignore [TT] |

---

## B. Nhận định về phạm vi, quy mô và giá trị kỹ thuật

### B.1 Phạm vi thực tế (đã kiểm từng mục bạn liệt kê)

| Hạng mục bạn nêu | Trạng thái | Bằng chứng |
|---|---|---|
| Tìm kiếm đa tiêu chí | Có | `ListingSearchFilter.cs` (~25 điều kiện, gồm tổng chi phí) |
| Bản đồ & dữ liệu không gian | Có | PostGIS `geography`, GiST, `ST_DWithin`, `ST_Intersects`, lớp giá/m² |
| Vùng tiếp cận / thời gian di chuyển | Có | Mapbox Isochrone (client) → `TravelArea.cs` (server lọc PostGIS) |
| Ngôn ngữ tự nhiên / Trợ lý AI | Có | `SearchAssistantService` + Groq (LLM bên thứ ba) |
| KiGi giọng nói | Có | `VoiceSessionService` (ephemeral token), `useGeminiLive.ts` (Gemini Live, bên thứ ba) |
| So sánh & khám phá | Có | route `so-sanh.tsx`, `da-luu`, `chi-so-gia` |
| Quản lý tài sản & tin đăng | Có | `Asset`, `AssetUnit`, `Listing`, `OwnerBuildings*` |
| Đăng nhu cầu, ghép đôi 2 chiều, lời mời | Có | `SavedSearchService`, `MatchmakingService`, `ListingInvitation` |
| Yêu cầu xem nhà | Có | `ListingInquiry`, `InquiriesController` |
| AVM LightGBM | Có — **chỉ mua bán** | Nguồn `tinixai/vietnam-real-estates` chỉ có tin rao bán (README + report) |
| Chỉ số giá hedonic | Có | `training/build_index.py`, `app/price_index.py`, route `chi-so-gia.tsx` |
| Toà nhà 3D | Có | `buildingGeometry.ts` (Sutherland–Hodgman), `BuildingScene.tsx` (fill-extrusion) |
| Minh bạch chi phí, điều khoản | Có | `ListingTerms` (value object), lọc `TotalCostMax` |
| Xác thực, phân quyền | Có | JWT 60′ + refresh token xoay vòng 7 ngày, Google Sign-In, policy `Owner` |
| Kiểm duyệt tin / nhu cầu, sàng lọc spam | Có | `AdminListingsController`, `DemandScreening` (luật, không phải ML) |
| Báo vi phạm | Có | `ListingReportService`, `ReportOutcomes` |
| Thông báo & tác vụ định kỳ | Có | SignalR, email, Hangfire (4 job) |
| Kiểm thử tự động, Docker, CI | Có | xUnit/Vitest/pytest, 3 Dockerfile, `ci.yml` |
| Kiến trúc AWS | **Mới ở mức thiết kế + mã IaC chưa chạy** | xem B.5 |

**Không tồn tại / không nên khẳng định [TT]:** tìm kiếm vector/ngữ nghĩa (nhánh Vector, Hybrid
tự lùi về Keyword); chấm điểm độ tin cậy tin đăng bằng ML; phát hiện tin trùng/bất thường tự động; hạ
tầng dữ liệu nhiều tầng (data pipeline, kho dữ liệu); mô hình học sâu đa phương thức; app di động.

### B.2 Quy mô và giá trị kỹ thuật [SL]

Quy mô tương đương một sản phẩm web hoàn chỉnh ba dịch vụ. Giá trị kỹ thuật nổi bật — đủ để làm
"luận điểm" của báo cáo — nằm ở **sự gắn kết** chứ không ở số tính năng:

1. **Một định nghĩa "khớp" duy nhất** (`ListingSearchFilter.Apply`) được tái sử dụng cho tìm kiếm,
   bản đồ, ghép đôi, báo tin và cả hai trợ lý AI → đây là sợi chỉ nối Trụ cột 1 và Trụ cột 2.
2. **AI được kiến trúc để không bịa dữ liệu**: LLM chỉ dịch câu thành bộ lọc có kiểm tra; kết quả luôn
   từ CSDL. Có bộ đánh giá 43 câu định lượng.
3. **Mô hình ML tự huấn luyện có phương pháp thực nghiệm đúng**: chia theo thời gian, 3 baseline,
   conformal calibration, phân tích sai số — đây là phần "nghiên cứu" của đề tài.
4. **Dữ liệu không gian thực thụ** (geography, GiST, isochrone, point-in-polygon ranh giới 2025).
5. **Kỹ thuật phần mềm**: phân tầng, quy tắc nghiệp vụ là hàm thuần có test, CI.

### B.3 Lệch giữa ĐỀ CƯƠNG ĐÃ ĐĂNG KÝ và sản phẩm thật — vấn đề lớn nhất [TT]

| Đề cương đăng ký | Sản phẩm hiện tại |
|---|---|
| Phân hệ Đối tác & Giao dịch (hợp đồng, vòng đời) | **Đã gỡ** ngày 09/10/2026 (tag `truoc-khi-bo-quan-ly-tai-san`) |
| Phân hệ Tài chính & Báo cáo (thu chi) | **Đã gỡ** |
| Phân hệ Vận hành (nhắc lịch, bảo trì) | **Đã gỡ** |
| Hạ tầng dữ liệu nhiều tầng, kho dữ liệu phân tích, điều phối pipeline | **Chưa làm** (lộ trình "Data Engineering" trên nhánh cuối) |
| So sánh tìm kiếm không gian nâng cao với tìm theo khoảng cách | **Có tính năng** (isochrone vs bán kính) nhưng **chưa có thực nghiệm so sánh** |
| Định giá ML | Có (chỉ mua bán) |
| Phát hiện tin bất thường/trùng, **chỉ báo độ tin cậy từng tin** | **Chưa làm** (chỉ có kiểm duyệt thủ công + sàng lọc nhu cầu bằng luật) |
| Vector search, học sâu đa phương thức | **Chưa làm** |
| (không có trong đề cương) | Trợ lý AI gõ, KiGi giọng nói, ghép đôi 2 chiều, toà nhà 3D, chỉ số hedonic — **làm thêm** |

Đề cương có câu "các phương pháp … có thể được điều chỉnh, lựa chọn lại … bảo đảm đúng mục tiêu" — là
cơ sở để giải trình, nhưng **mục tiêu (b) "độ tin cậy tin đăng" hiện chưa có lời giải tương xứng**. Hội
đồng có đề cương trong tay sẽ hỏi. Đây là quyết định số 1 (mục I).

### B.4 Hai bộ số liệu ML khác nhau [TT]

| Chỉ số | Notebook 01 (Colab, lần chạy đã lưu) | `avm.report.json` (mô hình đang phục vụ) |
|---|---|---|
| Tập kiểm tra | 95.640 | 95.532 |
| LightGBM | 2.999 vòng, 107 s | best_iteration 3.000, 130,9 s |
| MdAPE / PPE10 / PPE20 | 17,5% / 31,0% / 55,4% | 17,44% / 31,11% / 55,46% |
| Đặc trưng mạnh nhất | district 40,3% | district 40,47% |
| Độ phủ khoảng 80% (cao/TB/thấp) | 78,4 / 79,2 / 72,8% | 78,7 / 79,3 / 75,2% |

Kết luận giống nhau, chênh do hai lần chạy (môi trường, phiên bản dữ liệu). **Báo cáo phải chọn một
nguồn chính và ghi rõ nguồn** cho mọi con số [ĐX: lấy số của mô hình đang phục vụ làm chính vì đó là mô
hình tích hợp thật; notebook là minh hoạ quy trình, ghi chú độ lệch]. Lưu ý thêm: số vòng tối ưu chạm
trần 3.000 → early stopping chưa kích hoạt (điểm cần nêu ở phần hạn chế).

### B.5 Ba trạng thái AWS [TT]

| Trạng thái | Nội dung |
|---|---|
| 1. Kiến trúc đề xuất | Bản cũ trên `main`: CloudFront + S3 + 1 EC2 (Hình 2.23 trong drawio). Bản mới đã chốt: Route 53 + ALB + ASG 2 AZ + RDS (`deploy/kien-truc-aws.drawio`, `kien-truc-aws.md`) |
| 2. Mã triển khai đã viết | Terraform bootstrap/app, `start.sh`, compose 3 container, `deploy.yml` mới — **nằm trong PR #81, chưa merge**, chỉ mới `terraform validate`, chưa `plan/apply` |
| 3. Đã triển khai & kiểm chứng | **Chưa.** CloudFront bị AWS từ chối; ALB chỉ tạo thử rồi xoá. Không có hệ thống chạy trên AWS |

Hình 2.23 hiện tại mô tả kiến trúc **đã bị loại bỏ** → phải thay.

---

## C. Những nội dung thực sự quan trọng với đồ án Kỹ thuật phần mềm

Thứ hội đồng KTPM chấm là **chuỗi truy vết**: bài toán → yêu cầu (FR/NFR/BR có mã) → mô hình phân tích →
thiết kế → mã nguồn → kiểm thử/đánh giá. Theo đó, theo thứ tự quan trọng:

1. Yêu cầu có mã định danh và được truy vết tới use case, thiết kế, test (đã có ma trận UC — cần mở rộng
   tới FR/NFR và test).
2. OOAD nhất quán: use case → domain model → BCE → sequence → design class — **cùng tên, cùng ranh giới**.
3. Quyết định thiết kế có lý do và đánh đổi (ADR-style): geography vs geometry, LLM chỉ sinh bộ lọc,
   ML-service tách riêng + circuit breaker, ALB vs Route 53 multivalue…
4. Thiết kế CSDL 3 mức + chuẩn hoá + chỉ mục có lý do.
5. Kiểm thử có số liệu thật và đánh giá **định lượng** cho phần "nghiên cứu" (ML, trợ lý AI).
6. Trung thực về giới hạn và phần chưa làm.

Không quan trọng (tránh sa đà): lý thuyết chung về OOP/REST/HTTP, mô tả từng màn hình, liệt kê
thư viện.

---

## D. Phản biện phương án 5 chương

**D1. Tách Phân tích yêu cầu (Ch2) và Thiết kế (Ch3)?** — **Nên giữ tách.** Đó chính là bằng chứng
chuyển hoá "yêu cầu → thiết kế"; lớp BCE thuộc phân tích, lớp thiết kế chi tiết thuộc thiết kế. Bộ sơ
đồ hiện có đã chia đúng hai lớp này.

**D2. Tách Kiểm thử & đánh giá thành chương riêng?** — **Nên giữ.** Nhưng cần quy tắc: chương này đánh
giá **hệ thống đã tích hợp** (test, NFR, truy vết, độ hoàn thành); không lặp lại toàn bộ thực nghiệm ML.

**D3. AI/ML: rải trong các chương hay chương riêng?** — Điểm yếu lớn nhất của phương án 5 chương: ML bị
cắt làm 4 mảnh (1.5 lý thuyết, 3.5 thiết kế, 4.4 hiện thực, 5.5–5.6 đánh giá). Thực nghiệm ML có vòng
riêng (dữ liệu → đặc trưng → baseline → huấn luyện → đánh giá → phân tích sai số); cắt nhỏ thì người
đọc mất mạch và các chương lặp nhau. Mục 3.5 của bạn cũng đang ôm 8 giải pháp — chương 3 sẽ phình to.
→ **Đề xuất tách một chương "Các giải pháp kỹ thuật trọng tâm"** (xem E).

**D4. AWS và triển khai đặt ở đâu?** — Thiết kế kiến trúc triển khai (Deployment diagram, lý do chọn) ở
**chương Thiết kế**; Docker/CI/IaC ở **chương Xây dựng & triển khai**; trạng thái vận hành thực tế nói
thẳng ở đó. Không dành chương riêng — khối lượng chưa đủ và chưa chạy thật.

**D5. Tránh trùng Mở đầu – Tổng quan – Khảo sát nghiệp vụ:**
- *Mở đầu* (độc lập): lý do chọn đề tài, mục tiêu, đối tượng – phạm vi, phương pháp, đóng góp, bố cục. Không có công nghệ.
- *Ch1 Tổng quan*: thị trường và **các nền tảng hiện có** (khảo sát giải pháp, so sánh tính năng) → khoảng trống → hướng tiếp cận.
- *Ch2 Khảo sát nghiệp vụ*: **quy trình** tìm–đăng–kết nối của các tác nhân (as-is → to-be), thành yêu cầu.

**D6. Tránh trùng CSLT – Thiết kế – Hiện thực – Đánh giá:** mỗi mục lý thuyết chỉ giữ khái niệm **được
dùng về sau** và kết thúc bằng một câu "được áp dụng ở mục X.Y"; thiết kế nói **cái gì & vì sao**, hiện
thực nói **làm thế nào trong mã** (trích đoạn ngắn), đánh giá chỉ nói **kết quả đo được**. Một kỹ thuật
không được giải thích lần thứ hai — chỉ tham chiếu.

**D7. Giới thiệu đơn vị thực tập** — Báo cáo *tốt nghiệp* (không phải *thực tập*); Hình 1.1 thuộc mạch
báo cáo thực tập. [ĐX] bỏ khỏi nội dung chương, nếu cần chỉ 1 đoạn "bối cảnh thực hiện" trong Mở đầu.
[CXN với GVHD/quy định trường.]

---

## E. Cấu trúc "Nội dung các chương" đề xuất (6 chương)

> Tỷ trọng tính trên phần nội dung chương (không gồm Mở đầu, Kết luận, Phụ lục).

### CHƯƠNG 1. TỔNG QUAN VÀ CƠ SỞ LÝ THUYẾT (~12%)
- 1.1 Bài toán tìm kiếm và kết nối bất động sản trực tuyến
  - 1.1.1 Đặc điểm thị trường và hành vi tìm kiếm
  - 1.1.2 Vấn đề: thông tin thiếu minh bạch, tìm kiếm theo vị trí hạn chế, kết nối một chiều
- 1.2 Khảo sát các nền tảng hiện có *(chỉ so sánh tính năng quan sát được, có nguồn; không bịa số liệu khảo sát)*
  - 1.2.1 Các nền tảng trong nước · 1.2.2 Các nền tảng quốc tế tham chiếu · 1.2.3 Khoảng trống và hướng tiếp cận của BigFortune
- 1.3 Cơ sở lý thuyết kỹ thuật phần mềm: quy trình lặp – tăng dần, OOAD và UML, kiến trúc phân tầng, nguyên lý SOLID và mẫu thiết kế được dùng
- 1.4 Cơ sở dữ liệu quan hệ và dữ liệu không gian: chuẩn hoá; PostGIS, `geography` vs `geometry`, chỉ mục R-tree/GiST; isochrone
- 1.5 Học máy cho dữ liệu bảng và định giá: AVM, gradient boosting/LightGBM, biến đổi log, độ đo MdAPE/PPE; split conformal; hồi quy hedonic và chỉ số giá
- 1.6 Mô hình ngôn ngữ lớn và hội thoại giọng nói: structured output, function calling, kiến trúc realtime audio *(phân biệt rõ: tích hợp mô hình bên thứ ba)*
- 1.7 Mô hình hoá 3D trên bản đồ: extrusion từ footprint, cắt đa giác *(ngắn — có thể gộp vào 1.4)*
- 1.8 Công nghệ sử dụng và cơ sở lựa chọn (bảng so sánh ngắn có tiêu chí)
- 1.9 Tiểu kết

### CHƯƠNG 2. PHÂN TÍCH YÊU CẦU HỆ THỐNG (~20%)
- 2.1 Khảo sát nghiệp vụ: tác nhân và quy trình hiện tại → quy trình đề xuất (hai trụ cột)
- 2.2 Xác định yêu cầu: stakeholders · phạm vi và ranh giới · actor · **FR (mã FR-xx)** · **NFR (mã NFR-xx, có tiêu chí đo)** · **Business Rules (BR-xx)** · ràng buộc & giả định
- 2.3 Mô hình hoá ca sử dụng: tổng quát + 6 phân hệ; đặc tả 6–8 UC trọng tâm (phần còn lại vào Phụ lục)
- 2.4 Mô hình lĩnh vực
- 2.5 Mô hình phân tích Boundary – Control – Entity
- 2.6 Luồng hoạt động nghiệp vụ (Activity)
- 2.7 Vòng đời đối tượng (State)
- 2.8 Tiểu kết

### CHƯƠNG 3. THIẾT KẾ HỆ THỐNG (~22%)
- 3.1 Kiến trúc tổng thể: mức cao, Component, phân tầng backend, kiến trúc frontend, ML-service, tích hợp dịch vụ ngoài, **lý do và đánh đổi**
- 3.2 Thiết kế tương tác (Sequence) — 6 luồng trọng tâm trong thân bài, còn lại vào Phụ lục
- 3.3 Thiết kế lớp chi tiết (Design Class) — nhóm Tin đăng + AI trong thân bài; các nhóm khác vào Phụ lục
- 3.4 Thiết kế CSDL: khái niệm → logic (ERD, lược đồ, chuẩn hoá) → vật lý (kiểu dữ liệu, chỉ mục, ràng buộc, dữ liệu không gian); từ điển dữ liệu vào Phụ lục
- 3.5 Thiết kế API và giao tiếp (REST, SignalR, tích hợp ML-service, xử lý lỗi thống nhất)
- 3.6 Thiết kế bảo mật và toàn vẹn (xác thực, phân quyền, rate limit, bí mật, kiểm duyệt)
- 3.7 Thiết kế giao diện và Sitemap
- 3.8 Thiết kế kiến trúc triển khai (Deployment, AWS, health check, rollback — **ở mức thiết kế**)
- 3.9 Tiểu kết

### CHƯƠNG 4. CÁC GIẢI PHÁP KỸ THUẬT TRỌNG TÂM (~22%)
> Mỗi giải pháp trình bày theo một khung: *vấn đề trong trụ cột nào → thiết kế/thuật toán → hiện thực
> cốt lõi → kết quả thực nghiệm (nếu có)*. Đây là nơi chứng minh "vì sao kỹ thuật này phục vụ tìm kiếm/kết nối".
- 4.1 Tìm kiếm hợp nhất và truy vấn không gian (bộ lọc dùng chung, bán kính, vùng tiếp cận, lớp giá, ranh giới phường) — *Trụ cột 1*
- 4.2 Tìm kiếm bằng ngôn ngữ tự nhiên và trợ lý giọng nói KiGi (pipeline, kiểm tra hậu LLM, ephemeral token; **đánh giá 43 câu**) — *Trụ cột 1*
- 4.3 Ghép đôi cung – cầu hai chiều và sàng lọc nhu cầu — *Trụ cột 2*
- 4.4 Mô hình định giá AVM (dữ liệu, tiền xử lý, chuẩn hoá địa danh, khử trùng, đặc trưng, chia theo thời gian, baseline, LightGBM, conformal, phân tích sai số, tích hợp) — *Hỗ trợ quyết định*
- 4.5 Chỉ số giá hedonic (giới hạn trung vị thô, mix shift, hồi quy time-dummy, chỉ số quận, dự báo & kiểm tra lùi, giới hạn dữ liệu) — *Hỗ trợ quyết định*
- 4.6 Trực quan hoá toà nhà 3D — *Hỗ trợ quyết định / minh bạch*
- 4.7 Tiểu kết

### CHƯƠNG 5. XÂY DỰNG VÀ TRIỂN KHAI HỆ THỐNG (~12%)
- 5.1 Môi trường và công cụ phát triển
- 5.2 Tổ chức mã nguồn và quy trình phát triển (nhánh, PR, CI)
- 5.3 Kết quả xây dựng các phân hệ (giao diện chính theo hai trụ cột — chọn lọc, không chụp mọi trang)
- 5.4 Đóng gói Docker và tích hợp liên tục
- 5.5 Triển khai: cấu hình và mã hạ tầng; **trạng thái vận hành thực tế** (ghi đúng một trong 3 trạng thái)
- 5.6 Tiểu kết

### CHƯƠNG 6. KIỂM THỬ VÀ ĐÁNH GIÁ (~12%)
- 6.1 Mục tiêu, phạm vi, phương pháp và môi trường kiểm thử
- 6.2 Kiểm thử tự động (xUnit, Vitest, pytest, CI) — số liệu chạy thật
- 6.3 Kiểm thử chức năng theo ca sử dụng (bảng test case trọng tâm)
- 6.4 Đánh giá yêu cầu phi chức năng (chỉ những NFR đo được)
- 6.5 Tổng hợp kết quả các giải pháp trọng tâm (tham chiếu Ch4, không lặp)
- 6.6 Ma trận truy vết FR/UC → thiết kế → test và mức độ hoàn thành
- 6.7 Tiểu kết

**Phương án thay thế (giữ 5 chương):** gộp Ch4 vào Ch3 thành "3.5 Thiết kế giải pháp đặc thù" và đưa
toàn bộ kết quả thực nghiệm sang Ch5 (đánh giá). Ưu: đúng khung bạn đã nghĩ. Nhược: Ch3 dài ~35%,
ML tách làm đôi giữa thiết kế và đánh giá.

---

## F. Ánh xạ 49 trang draw.io vào đề cương đề xuất

| Trang drawio | Vị trí đề xuất | Số mới [ĐX] | Ghi chú đối chiếu |
|---|---|---|---|
| Hình 2.3 Use case tổng quát | 2.3 | Hình 2.1 | Đổi tên hệ thống → BigFortune |
| Hình 2.4, 2.4a–e Use case 6 phân hệ | 2.3 | Hình 2.2–2.7 | Thứ tự theo trụ cột: tài khoản, tìm kiếm & AI, đăng tin, nhu cầu & ghép đôi, tương tác & toà nhà, quản trị |
| Hình 2.5, 2.6 Lớp lĩnh vực | 2.4 | Hình 2.8–2.9 | Tên lớp khớp code [TT] |
| Hình 2.6a, 2.6b BCE | 2.5 | Hình 2.10–2.11 | Khớp code [TT] |
| Hình 2.9, 2.9a–c Activity | 2.6 | Hình 2.12–2.15 | |
| Hình 2.7, 2.8 State | 2.7 | Hình 2.16–2.17 | |
| Hình 2.16 Thành phần | 3.1 | Hình 3.x | Cần bổ sung khối Mapbox (Isochrone/Tilequery) nếu chưa có |
| Hình 2.17 Phân tầng API | 3.1 | Hình 3.x | |
| Hình 2.10 Tuần tự đăng nhập | 3.2 / 3.6 | Hình 3.x | Có thể đặt ở 3.6 Bảo mật |
| Hình 2.11, 2.13, 2.14, 2.15, 2.12 Tuần tự (trợ lý, định giá, KiGi, ghép đôi, kiểm duyệt) | 3.2 | Hình 3.x | Trọng tâm, giữ trong thân bài |
| Hình 2.15a–f Tuần tự phụ | Phụ lục B | Hình B.x | Đủ chi tiết nhưng không cần trong thân bài |
| Hình 2.18, 2.19 Lớp thiết kế Tin đăng, AI | 3.3 | Hình 3.x | Khớp code [TT] |
| Hình 2.19a–e Lớp thiết kế 5 phân hệ | 3.3 (2.19a) + Phụ lục (còn lại) | | **2.19c ghi `MarketplaceEngagementController` — không có lớp này**; tệp đó chứa `SavedListingsController`, `InquiriesController`, `PropertyInquiryController` [TT] → cần sửa |
| Hình 2.20a Khái niệm, 2.20 ERD | 3.4 | Hình 3.x | 22 bảng trong snapshot — cần đếm lại khớp ERD |
| Bảng 2.y1 Lược đồ quan hệ, 2.y6 Chỉ mục | 3.4 | Bảng 3.x | |
| Bảng 2.y2–2.y5 Từ điển dữ liệu | Phụ lục C | Bảng C.x | Quá chi tiết cho thân bài |
| Hình 2.21 Sitemap | 3.7 | Hình 3.x | Kiểm lại với 32 route thật |
| Hình 2.23 Triển khai AWS | 3.8 | Hình 3.x | **Mô tả kiến trúc CloudFront đã bỏ → thay bằng sơ đồ ALB mới** |
| Bảng 2.x Ma trận truy vết | 6.6 | Bảng 6.x | Mở rộng thêm cột FR và test |

Ngoài drawio: `deploy/kien-truc-aws.drawio` (kiến trúc AWS mới) → 3.8; 9 biểu đồ trong 2 notebook → 4.4,
4.5 (ghi nguồn "lần chạy Colab"); `eval/assistant/results*.md` → bảng ở 4.2.

**Đánh số [ĐX]:** "Hình C.N" / "Bảng C.N" theo chương (C = số chương), phụ lục dùng chữ cái (A, B, C).
Chờ quy định trường [CXN].

---

## G. Còn thiếu — sơ đồ, số liệu, minh chứng

**Sơ đồ cần bổ sung (mỗi cái có mục đích rõ):**
1. Sơ đồ quy trình dữ liệu → huấn luyện → phục vụ của AVM (4.4) — hiện chỉ có văn bản.
2. Sơ đồ luồng dựng chỉ số hedonic (4.5) — có thể dùng biểu đồ notebook thay.
3. Sơ đồ luồng tìm kiếm hợp nhất: một bộ lọc dùng cho 5 nơi (4.1) — sơ đồ "luận điểm" của báo cáo.
4. Deployment diagram UML (3.8) — sơ đồ AWS hiện là sơ đồ kiến trúc hạ tầng, không phải UML deployment.
5. Sơ đồ pipeline CI/CD (5.4).

**Sơ đồ cần sửa:** đổi tên hệ thống KGS → BigFortune trên mọi trang; 2.19c (tên controller); 2.23
(kiến trúc cũ); 2.16 (nếu thiếu Mapbox).

**Số liệu / minh chứng cần thu thập:**
- Ảnh chụp giao diện chọn lọc (theo hai trụ cột).
- Kết quả chạy test có thời điểm (backend/frontend/ML) và log CI — **CI trên `main` đang đỏ** do lockfile (đã sửa ở PR #81, chưa merge).
- NFR có số đo: thời gian phản hồi tìm kiếm (`EXPLAIN ANALYZE`, đo p50/p95), có dùng index — **hiện chưa có số đo nào**.
- Bộ dữ liệu chạy thật trên nền tảng (bao nhiêu tin seed/thật) — [CXN].
- Tài liệu tham khảo: tài liệu chính thức PostGIS, LightGBM, conformal prediction, hedonic index, UML… — chưa có danh mục.

---

## H. Lý do chọn cấu trúc đề xuất

1. Giữ trình tự kinh điển KTPM (yêu cầu → thiết kế → hiện thực → kiểm thử) để chuỗi truy vết hiện rõ.
2. Chương 4 gom phần **"nghiên cứu"** (giải pháp + thực nghiệm) thành một khối liền mạch, mỗi giải pháp
   gắn nhãn trụ cột nó phục vụ — đáp ứng yêu cầu "không trình bày tính năng như công trình rời rạc".
3. Chương 3 trở về đúng vai trò thiết kế hệ thống, không phình to.
4. Chương 6 đánh giá hệ thống tích hợp, tham chiếu Ch4 thay vì lặp.
5. Sơ đồ chi tiết vào phụ lục giúp thân bài tập trung mà không mất công sức đã làm.

---

## Quyết định đã chốt

**QĐ-1 (03/12/2026) — Hướng A:** báo cáo mô tả sản phẩm hiện tại; `VoHoangTuan_De_Cuong_Tot_Nghiep_CNTT.docx`
là đề cương chính thức (đã kiểm: bản đính kèm trùng hoàn toàn bản đã đọc). Phần điều chỉnh phạm vi được
giải trình ở Mở đầu (đối tượng – phạm vi) và Kết luận (mức độ đáp ứng mục tiêu, hướng phát triển).

Ánh xạ mục tiêu đề cương → nội dung báo cáo [ĐX]:

| Mục tiêu đề cương | Mức đáp ứng | Căn cứ trong sản phẩm | Cách trình bày |
|---|---|---|---|
| 1. Hạ tầng thu thập – xử lý – tổ chức dữ liệu | Một phần | Pipeline dữ liệu thị trường cho ML: tải ~1,05 triệu dòng, chuẩn hoá địa danh, làm sạch, khử trùng → 637.598 tin; thống kê khu vực; chỉ số giá (`training/`) | Trình bày như tầng dữ liệu phân tích ở quy mô đề tài; kho dữ liệu nhiều tầng + điều phối pipeline → hướng phát triển |
| 2. Tìm kiếm theo yếu tố không gian nâng cao | Đáp ứng (tính năng) | Isochrone + PostGIS, bán kính, lớp giá, ranh giới phường | Cần **một thực nghiệm so sánh isochrone vs bán kính** để khớp chữ "so sánh" trong đề cương (thu thập ở Giai đoạn 3) |
| 3a. Định giá tham khảo | Đáp ứng | AVM LightGBM (mua bán) | Chương giải pháp + đánh giá |
| 3b. Độ tin cậy thông tin tin đăng | Một phần, **không dùng ML** | Cảnh báo giá chào lệch khoảng AVM khi đăng tin (`PriceSuggestion.tsx`), so giá ước tính ở trang So sánh, kiểm duyệt 100% tin, sàng lọc nhu cầu bằng luật, báo vi phạm, nhãn chính chủ/môi giới, minh bạch tổng chi phí | Trình bày thành "cơ chế bảo đảm chất lượng và minh bạch thông tin"; phát hiện bất thường/trùng lặp bằng ML và điểm tin cậy tổng hợp → hướng phát triển, nói rõ lý do |
| Phân hệ Đối tác & Giao dịch, Tài chính, Vận hành | Đã loại khỏi phạm vi | Gỡ 09/10/2026 | Giải trình: tập trung vào bài toán tìm kiếm & kết nối; hướng phát triển |
| (Ngoài đề cương) Trợ lý AI, KiGi, ghép đôi 2 chiều, 3D, hedonic | Làm thêm | — | Trình bày như phần mở rộng phục vụ đúng mục tiêu chung |

**QĐ-2 (03/12/2026) — Cấu trúc 6 chương** như mục E. Hệ quả: kết quả thực nghiệm của từng giải pháp
(AVM, hedonic, trợ lý AI 43 câu, so sánh isochrone/bán kính) nằm ở Chương 4; Chương 6 chỉ đánh giá hệ
thống tích hợp và tổng hợp, tham chiếu Chương 4 (giải quyết quyết định số 4).

**QĐ-3 (03/12/2026) — Triển khai AWS thật trước khi nộp.** Mục 5.5 trình bày hệ thống đang vận hành,
kèm minh chứng (URL, ALB/ASG, log instance refresh, thử tắt một máy để chứng minh HA, Multi-AZ khi
demo). Việc triển khai là công việc riêng (merge PR #81 → Terraform) — làm trong Giai đoạn 3, có xác
nhận chi phí trước khi `apply`.

**Mặc định đã nêu, người dùng không phản đối:** số liệu ML chính lấy từ `avm.report.json` (notebook là
minh hoạ, ghi chú độ lệch); không có mục riêng về đơn vị thực tập; sửa sơ đồ trên bản sao
`SoDo_BigFortune_VoHoangTuan_v5.drawio`.

**QĐ-4 (03/12/2026) — Quy ước trình bày:** Times New Roman, cỡ 13, giãn dòng 1,3–1,5, Justify, thụt đầu
dòng 1,27 cm, Before 0 pt / After 6 pt (người dùng quy định); bảng, hình, đề mục, lề, trích dẫn do người
soạn đề xuất — chi tiết ở mục 7 của đề cương chi tiết
(`docs/superpowers/specs/2026-12-03-de-cuong-bao-cao-bigfortune-design.md`).

## I. Các quyết định bạn cần đưa ra trước khi chốt đề cương

1. **Xử lý lệch đề cương đã đăng ký** (phân hệ đã gỡ, độ tin cậy tin đăng, hạ tầng dữ liệu): báo cáo
   theo sản phẩm hiện tại và giải trình điều chỉnh, hay bổ sung tính năng trước khi viết? — *ảnh hưởng lớn nhất*.
2. **Mốc "đóng băng" phạm vi**: báo cáo mô tả sản phẩm hiện tại, hay sau khi làm xong lộ trình còn lại
   (triển khai AWS, Data Engineering, Flutter, làm lại ML/DL)?
3. **5 chương hay 6 chương** (D3, E).
4. **Kết quả thực nghiệm ML đặt ở Ch4 hay Ch6.**
5. **Nguồn số liệu ML chính**: mô hình đang phục vụ hay notebook — hay chạy lại để thống nhất.
6. **Có triển khai AWS thật trước khi nộp không** (quyết định trạng thái ghi trong 5.5).
7. **Có giới thiệu đơn vị thực tập không** (D7).
8. **Quy định trình bày của trường**: lề, phông, cỡ chữ thân bài, giãn dòng, kiểu trích dẫn (IEEE/APA?),
   giới hạn số trang — cần văn bản quy định hoặc ý kiến GVHD.
9. **Cập nhật tên BigFortune trong drawio**: tạo bản sao v5 để sửa hay sửa trực tiếp v4.
