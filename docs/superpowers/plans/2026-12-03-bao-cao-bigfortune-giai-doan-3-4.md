# Báo cáo tốt nghiệp BigFortune — Giai đoạn 3 (minh chứng) & Giai đoạn 4 (viết chương) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Thu thập đủ minh chứng có nguồn (số liệu, sơ đồ v5, ảnh, tài liệu tham khảo) rồi viết bản thảo Markdown từng chương của báo cáo, mỗi chương dừng chờ người dùng duyệt.

**Architecture:** Mọi sản phẩm nằm trong `docs/bao-cao/` trên nhánh `final_bctn_bigfortune`. Một công cụ kiểm tra tự động (`docs/bao-cao/tools/kiem_tra.py`, có pytest) gác các nguyên tắc của đề cương (tên BigFortune, điều cấm khẳng định, tham chiếu hình/bảng, mọi con số có nguồn). Số liệu đi qua một sổ đăng ký nguồn duy nhất (`so-lieu/NGUON.md`); chương chỉ được dùng con số đã có trong sổ.

**Tech Stack:** Markdown, Python 3.12 (pytest), draw.io XML (chỉnh bằng script ElementTree), trình duyệt nội bộ (chụp giao diện, xuất hình draw.io qua viewer), PostgreSQL 18 + PostGIS cục bộ, .NET 8 API chạy cục bộ.

**Spec:** `docs/superpowers/specs/2026-12-03-de-cuong-bao-cao-bigfortune-design.md` (đã duyệt 03/12/2026). Tài liệu làm việc: `docs/bao-cao/2026-12-03-brainstorm-de-cuong.md`.

## Global Constraints

- Tên sản phẩm **BigFortune** trong văn bản, chú thích, sơ đồ; định danh mã (`kgs-api`, `kgs_api`, `quanly-tai-san`, `KGS_MODELS_BUCKET`…) giữ nguyên, chỉ xuất hiện trong `` `backtick` `` hoặc đường dẫn; lần đầu kèm chú thích "KGS là tên nội bộ trước đây của dự án, còn giữ trong định danh mã nguồn".
- **Không khẳng định:** tìm kiếm vector/ngữ nghĩa; phát hiện tin bất thường/trùng bằng ML; điểm tin cậy tổng hợp cho tin đăng; kho dữ liệu nhiều tầng / Data Engineering; học sâu đa phương thức; ứng dụng di động; định giá thuê.
- **AWS (QĐ-3):** chỉ kiến trúc, mã hạ tầng, quy trình; **không** ghi trạng thái vận hành và **không** ngụ ý đã chạy trên AWS (không URL, không "đang vận hành", không số đo từ môi trường AWS). Trạng thái thật chỉ ở mục 12 của spec.
- LLM (Groq, Gemini) là **dịch vụ bên thứ ba**; mô hình **tự huấn luyện** chỉ có AVM LightGBM và hồi quy hedonic. Giá trong dữ liệu là **giá rao bán**.
- Số liệu ML chính lấy từ `ml-service/models/avm.report.json`; số/biểu đồ từ notebook ghi "lần chạy Colab đã lưu" và độ lệch.
- Không bí mật trong báo cáo, log, ảnh chụp (khoá, mật khẩu, chuỗi kết nối, token, email cá nhân khác ngoài thông tin bìa).
- **Không đụng nhánh `main`**; không sửa `SoDo_KGS_VoHoangTuan_v4.drawio` (chỉ sửa bản sao v5); không sửa mã nguồn sản phẩm.
- Không triển khai AWS, không thao tác phát sinh chi phí.
- Không dừng hoặc khởi động lại máy chủ của người dùng ở cổng 7129, 8081.
- Văn phong: tiếng Việt học thuật, không biểu tượng cảm xúc, không văn phong quảng cáo; thuật ngữ: tiếng Việt trước, tiếng Anh trong ngoặc ở lần đầu; viết tắt giải thích ở lần đầu và ghi vào `thuat-ngu.md`.
- Đánh số **Hình C.N / Bảng C.N / Đoạn mã C.N** theo chương; phụ lục dùng chữ cái. Hình/bảng phải được nhắc trong văn bản **trước** khi xuất hiện.
- Dung lượng: Mở đầu + 6 chương + Kết luận 90–110 trang (quy đổi **350 từ/trang** khi kiểm), toàn báo cáo ≤ ~150 trang.
- Commit cuối mỗi task, footer `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`; không push trừ khi người dùng yêu cầu.

## Review Focus

1. Một con số trong chương không có dòng tương ứng trong `so-lieu/NGUON.md` (hoặc khác giá trị) — phải bị `kiem_tra.py` báo lỗi (test `test_so_khong_co_nguon`, Task 1).
2. Văn bản ngụ ý tính năng không tồn tại hoặc AWS đang chạy bằng cách diễn đạt khác cụm cấm (ví dụ "tìm theo ngữ nghĩa", "hệ thống đã được triển khai trên AWS") — danh sách cụm cấm phải gồm biến thể (test `test_cum_cam_bien_the`, Task 1), cộng rà soát thủ công ở bước duyệt mỗi chương.
3. Sau khi đánh số lại, tham chiếu "Hình 2.19c" kiểu cũ còn sót trong chương — phải bị báo (test `test_tham_chieu_kieu_cu`, Task 1).
4. Ảnh chụp giao diện/ log lộ email, token, khoá (thanh địa chỉ, DevTools, toast lỗi) — bước kiểm tra ảnh ở Task 7 và quét log ở Task 3.
5. Đo hiệu năng chạy nhầm trên CSDL dev của người dùng làm bẩn dữ liệu — Task 6 tạo CSDL riêng `bigfortune_eval` và kiểm tên CSDL trước khi sinh dữ liệu.

---

## Cấu trúc tệp

```
docs/bao-cao/
  README.md                 # cách dùng thư mục, quy ước, trạng thái từng chương
  tools/kiem_tra.py         # công cụ kiểm tra; tools/test_kiem_tra.py
  so-lieu/NGUON.md          # sổ đăng ký nguồn: mỗi con số → giá trị, nguồn, ngày
  so-lieu/*.log|*.md|*.json # log test, kết quả đo, khảo sát, kiểm thử chức năng
  hinh/                     # PNG ≥ 200 dpi: sơ đồ (so-do-*), giao diện (gd-*), notebook (nb01-*, nb02-*)
  anh-xa-hinh-bang.md       # trang drawio v5 → số Hình/Bảng mới → mục
  tham-khao.md              # tài liệu tham khảo IEEE, đã kiểm
  thuat-ngu.md              # danh mục viết tắt
  mo-dau.md, chuong-1.md … chuong-6.md, ket-luan.md, phu-luc.md, tom-tat.md, cam-doan-cam-on.md
```

Bản sơ đồ v5: `C:\Users\Hoang Tuan\OneDrive\Máy tính\BaoCaoTotNghiep\SoDo_BigFortune_VoHoangTuan_v5.drawio` (ngoài repo, theo vị trí bộ hồ sơ của người dùng). Script chỉnh sơ đồ để trong scratchpad, không vào repo.

---

# GIAI ĐOẠN 3 — THU THẬP MINH CHỨNG

### Task 1: Khung thư mục và công cụ kiểm tra `kiem_tra.py`

**Files:**
- Create: `docs/bao-cao/README.md`, `docs/bao-cao/so-lieu/NGUON.md`, `docs/bao-cao/thuat-ngu.md`, `docs/bao-cao/tham-khao.md`, `docs/bao-cao/anh-xa-hinh-bang.md`
- Create: `docs/bao-cao/tools/kiem_tra.py`, `docs/bao-cao/tools/test_kiem_tra.py`

**Interfaces:**
- Produces: CLI `python docs/bao-cao/tools/kiem_tra.py <tệp.md ...>` → in danh sách lỗi `tệp:dòng: [MÃ] thông điệp`, mã thoát 1 nếu có lỗi, 0 nếu sạch; in thêm `~N trang` (số từ / 350).
- Produces: `NGUON.md` là bảng Markdown cột `| Mã | Giá trị | Mô tả | Nguồn | Ngày |`; chương trích dẫn số bằng giá trị y nguyên, kèm chú `<!-- nguon: MÃ -->` ngay sau câu chứa số.
- Produces: hàm `kiem_tra_van_ban(text: str, ten_tep: str, nguon: dict[str, str]) -> list[Loi]` với `Loi = (dong: int, ma: str, thong_diep: str)`.

Các mã lỗi:
| Mã | Quy tắc |
|---|---|
| `TEN` | chữ `KGS` ngoài backtick/đường dẫn |
| `CAM` | cụm cấm (bảng dưới) |
| `NGUON` | chú `<!-- nguon: X -->` mà `X` không có trong `NGUON.md`, hoặc giá trị trong câu không chứa giá trị đăng ký |
| `HINH` | "Hình C.N"/"Bảng C.N" được nhắc nhưng không có chú thích định nghĩa trong cùng tệp, hoặc định nghĩa trước khi được nhắc |
| `CU` | tham chiếu số kiểu cũ có hậu tố chữ (`Hình 2.19c`, `Bảng 2.y3`) |
| `BIMAT` | mẫu khoá: `sk-…`, `gsk_…`, `AIza…`, `AKIA…`, `Password=`, `pk.eyJ…`, `BEGIN … PRIVATE KEY` |

Cụm cấm (không phân biệt hoa thường; có thể bổ sung): `tìm kiếm ngữ nghĩa`, `tìm theo ngữ nghĩa`, `semantic search`, `vector search`, `tìm kiếm vector`, `điểm tin cậy tin đăng`, `chấm điểm độ tin cậy`, `phát hiện tin trùng`, `phát hiện bất thường`, `kho dữ liệu`, `data warehouse`, `data engineering`, `airflow`, `ứng dụng di động`, `flutter`, `định giá thuê`, `đang vận hành trên aws`, `đã triển khai lên aws`, `đã được triển khai trên aws`, `chưa vận hành`, `amazonaws.com`, `giá giao dịch thực tế`. Ngoại lệ: dòng nằm trong mục có tiêu đề chứa "Hướng phát triển", "Hạn chế" hoặc "phạm vi" (đoạn giải trình điều chỉnh phạm vi ở Mở đầu) chỉ bỏ qua các cụm thuộc nhóm tính năng chưa có (không bỏ qua cụm AWS và `BIMAT`).

- [ ] **Step 1: Viết test**

```python
# docs/bao-cao/tools/test_kiem_tra.py
from kiem_tra import kiem_tra_van_ban
NG = {"AVM_MDAPE": "17,44%"}
def ma(text): return [l[1] for l in kiem_tra_van_ban(text, "x.md", NG)]

def test_ten_kgs_ngoai_backtick(): assert "TEN" in ma("Hệ thống KGS cho phép…")
def test_ten_kgs_trong_backtick_hop_le(): assert ma("Thư mục `kgs-api/` chứa API.") == []
def test_cum_cam(): assert "CAM" in ma("Hệ thống hỗ trợ tìm kiếm ngữ nghĩa.")
def test_cum_cam_bien_the(): assert "CAM" in ma("BigFortune đã được triển khai trên AWS.")
def test_cum_cam_duoc_phep_o_huong_phat_trien():
    assert ma("## Hướng phát triển\nBổ sung tìm kiếm vector.") == []
def test_aws_khong_mien_tru_o_huong_phat_trien():
    assert "CAM" in ma("## Hướng phát triển\nHệ thống đang vận hành trên AWS.")
def test_so_co_nguon(): assert ma("MdAPE đạt 17,44% <!-- nguon: AVM_MDAPE -->") == []
def test_so_khong_co_nguon(): assert "NGUON" in ma("MdAPE đạt 17,5% <!-- nguon: AVM_MDAPE -->")
def test_ma_nguon_la(): assert "NGUON" in ma("Con số 3 <!-- nguon: KHONG_CO -->")
def test_hinh_nhac_truoc_dinh_nghia():
    assert ma("Như Hình 2.1 cho thấy.\n\n**Hình 2.1.** Ca sử dụng tổng quát") == []
def test_hinh_khong_duoc_nhac(): assert "HINH" in ma("**Hình 2.1.** Ca sử dụng tổng quát")
def test_tham_chieu_kieu_cu(): assert "CU" in ma("Xem Hình 2.19c.")
def test_bi_mat(): assert "BIMAT" in ma("key = gsk_ABCDEFGHIJKLMNOPQRSTUV")
```

- [ ] **Step 2:** Run `cd docs/bao-cao/tools && python -m pytest -q` — Expected: FAIL (`ModuleNotFoundError: kiem_tra`).
- [ ] **Step 3:** Implement `kiem_tra.py`: `kiem_tra_van_ban(...)` theo bảng mã; `doc_nguon(path) -> dict[str,str]` đọc cột Mã/Giá trị của `NGUON.md`; `main(argv)` cho CLI. Backtick/đường dẫn bỏ qua cho `TEN` bằng cách xoá đoạn trong `` `…` `` trước khi dò.
- [ ] **Step 4:** Run `python -m pytest -q` — Expected: 13 passed.
- [ ] **Step 5:** Tạo các tệp khung; `NGUON.md` khởi tạo với các số đã kiểm trong spec: `AVM_ROWS_TOTAL=637.598`, `AVM_TEST=95.532`, `AVM_MDAPE=17,44%`, `AVM_PPE10=31,11%`, `AVM_PPE20=55,46%`, `AVM_BASE_QUOC=56,71%`, `AVM_BASE_QUAN=33,71%`, `AVM_BASE_RIDGE=26,83%`, `AVM_GAIN_DISTRICT=40,47%`, `AVM_COVER_CAO=78,7%`, `AVM_COVER_TB=79,3%`, `AVM_COVER_THAP=75,2%`, `AVM_BEST_ITER=3.000`, `API_CONTROLLERS=24`, `API_ENDPOINTS=118`, `WEB_ROUTES=32`, `DB_TABLES=22` (nguồn: `avm.report.json`, đếm mã ngày 02–03/12/2026). Định dạng số kiểu Việt (dấu phẩy thập phân, dấu chấm nghìn).
- [ ] **Step 6:** Commit `docs(bao-cao): khung thư mục và công cụ kiểm tra bản thảo`.

### Task 2: CỔNG — merge PR #81 vào `final_bctn_bigfortune`

Mọi số liệu và trích mã lấy từ nhánh này **sau khi** PR #81 (Terraform, Dockerfile web, khoá khởi động, Data Protection, lockfile) được merge.

- [ ] **Step 1:** `gh pr view 81 --json state,mergeable,statusCheckRollup` — báo người dùng trạng thái CI.
- [ ] **Step 2:** **DỪNG — hỏi người dùng cho phép merge PR #81** (hành động ra bên ngoài). Chỉ merge khi có "đồng ý" trong chat.
- [ ] **Step 3:** Sau khi merge: `git checkout final_bctn_bigfortune && git pull`; xác nhận `deploy/terraform/` và `Migrations/*AddDataProtectionKeys*` có mặt. Cập nhật `NGUON.md`: `DB_TABLES` → đếm lại `ToTable(` trong snapshot (kỳ vọng 23).

### Task 3: Minh chứng kiểm thử tự động

**Files:** Create `docs/bao-cao/so-lieu/test-backend.log`, `test-frontend.log`, `test-ml.log`, `ci-final.md`; Modify `so-lieu/NGUON.md`.

- [ ] **Step 1:** Chạy và lưu log (đầu log ghi ngày giờ và commit SHA):
  - `dotnet test kgs-api/kgs-api.sln -c Release --logger "console;verbosity=normal"`
  - `cd quanly-tai-san && npx vitest run --reporter=verbose`
  - `cd ml-service && python -m pytest -v` (venv của ml-service; nếu thiếu thì tạo theo `ml-service/README.md`)
- [ ] **Step 2:** Quét bí mật trên 3 log bằng `kiem_tra.py` (mã `BIMAT`) — Expected: không lỗi.
- [ ] **Step 3:** Ghi vào `NGUON.md`: `TEST_BE_TONG`, `TEST_BE_DAT`, `TEST_FE_TONG`, `TEST_FE_DAT`, `TEST_ML_TONG`, `TEST_ML_DAT`, `TEST_NGAY`. Kỳ vọng tham khảo: backend 253/253 (02/12/2026) — ghi đúng số thật nếu khác.
- [ ] **Step 4:** `gh run list --branch final_bctn_bigfortune --limit 3` → ghi trạng thái các job CI vào `ci-final.md`. CI đỏ → báo người dùng, không tự sửa mã sản phẩm.
- [ ] **Step 5:** Commit `docs(bao-cao): minh chứng kiểm thử tự động`.

### Task 4: Sơ đồ v5 — đổi tên, sửa sai lệch, đánh số lại

**Files:** Create `SoDo_BigFortune_VoHoangTuan_v5.drawio` (sao chép v4); Modify `docs/bao-cao/anh-xa-hinh-bang.md`.

- [ ] **Step 1:** Sao chép v4 → v5 (v4 giữ nguyên; kiểm bằng so sánh hash v4 trước/sau).
- [ ] **Step 2:** Script ElementTree trên v5: thay `KGS` → `BigFortune` trong `value` của ô nhãn/tiêu đề **trừ** chuỗi là định danh mã (khớp `kgs[-_]`, `KGS_[A-Z]`); in danh sách ô đã đổi để đối chiếu.
- [ ] **Step 3:** Trang *Hình 2.19c*: thay lớp `MarketplaceEngagementController` bằng ba lớp `SavedListingsController`, `InquiriesController`, `PropertyInquiryController` (thuộc tính/phương thức lấy từ `kgs-api/kgs-api/Controllers/MarketplaceEngagementController.cs`).
- [ ] **Step 4:** Trang *Hình 2.23*: thay nội dung bằng sơ đồ kiến trúc AWS mới (copy các ô từ `deploy/kien-truc-aws.drawio`), đổi tên trang.
- [ ] **Step 5:** Đối chiếu, sửa nếu lệch (ghi mỗi thay đổi vào `anh-xa-hinh-bang.md` cột "Đã sửa"): *Hình 2.16* có khối Mapbox (Isochrone, Tilequery, Directions); *Hình 2.20* đủ bảng như snapshot (Task 2 Step 3); *Hình 2.21* khớp 32 route trong `quanly-tai-san/src/routes/`.
- [ ] **Step 6:** Đổi tên trang theo số mới (bảng ánh xạ ở brainstorm mục F, cập nhật theo đề cương đã duyệt) và điền `anh-xa-hinh-bang.md`: `| Trang v4 | Tên trang v5 | Số mới | Mục | Thân bài/Phụ lục |`.
- [ ] **Step 7:** Kiểm tra bằng script: (a) không còn `KGS` ngoài định danh mã trên toàn v5; (b) mọi tên lớp trên trang lớp/BCE/lớp thiết kế tồn tại trong mã (dùng lại phép đối chiếu đã chạy ngày 03/12); (c) số trang v5 = 49. Expected: 0 vi phạm.
- [ ] **Step 8:** Commit `anh-xa-hinh-bang.md` — `docs(bao-cao): bản sơ đồ v5 và bảng ánh xạ hình/bảng`.

### Task 5: Sơ đồ mới và xuất hình

**Files:** Modify v5 (thêm 4 trang); Create `docs/bao-cao/hinh/so-do-*.png`.

Bốn trang mới (ký pháp ghi trong ngoặc):
1. **"Một bộ lọc – năm nơi dùng"** (sơ đồ luồng dữ liệu/thành phần): `ListingSearchFilter.Apply` ở giữa; năm nơi gọi — `ListingService.SearchPublicAsync`, `ListingService.GetPriceGridAsync`, `MatchmakingService` (qua `SavedSearchService.BuildMatchQuery`), `SavedSearchAlertJob`, trợ lý AI/KiGi (qua `/api/listings/search` từ SPA) — đầu ra truy vấn PostGIS.
2. **Quy trình AVM** (sơ đồ hoạt động UML): tải dữ liệu → chuẩn hoá địa danh → làm sạch/khử trùng → đặc trưng → chia theo thời gian → baseline + LightGBM → conformal → lưu `avm.txt`/`avm.meta.joblib`/`avm.report.json` → phục vụ FastAPI → `ValuationService` (circuit breaker).
3. **Pipeline CI/CD** (sơ đồ hoạt động): `ci.yml` jobs (api, web, ml, infra, web-image) → `deploy.yml` (test → build 3 ảnh → ECR → tag → instance refresh). Không vẽ trạng thái vận hành.
4. **UML Deployment**: node `Trình duyệt`, `EC2 (Auto Scaling group)` chứa artifact container `web`, `api`, `ml`; node `RDS PostgreSQL + PostGIS`; `ALB`; dịch vụ ngoài làm node «external». Đúng ký pháp node/artifact/communication path.

- [ ] **Step 1:** Vẽ 4 trang bằng script (dùng lại `aws_lib.py` phong cách đã dùng cho `deploy/kien-truc-aws.drawio`).
- [ ] **Step 2:** Xem trực quan từng trang qua viewer (server xem trước cục bộ như đã làm với sơ đồ AWS); sửa chồng chữ.
- [ ] **Step 3:** Xuất PNG ≥ 200 dpi mọi trang dùng trong thân bài và phụ lục: mở viewer trong trình duyệt nội bộ, xuất qua `GraphViewer`/export SVG→PNG; tên tệp `hinh/so-do-<số-mới>.png` (ví dụ `so-do-2-1.png`). Kiểm kích thước ảnh ≥ 1600 px chiều ngang với sơ đồ rộng.
- [ ] **Step 4:** Bổ sung 4 trang mới vào `anh-xa-hinh-bang.md`. Commit `docs(bao-cao): sơ đồ bổ sung và ảnh xuất từ draw.io`.

### Task 6: Dữ liệu mô phỏng và đo cho mục 4.1 / 6.4

**Files:** Create `docs/bao-cao/so-lieu/do-truy-van.md`, `so-sanh-isochrone.md`, `so-sanh-isochrone.json`, `docs/bao-cao/tools/do_truy_van.py`.

- [ ] **Step 1:** Tạo CSDL riêng `bigfortune_eval` (PostgreSQL cục bộ, PostGIS) — chuỗi kết nối truyền qua biến môi trường, không ghi vào tệp. Chạy API trên cổng tạm 5298 với `ASPNETCORE_ENVIRONMENT=Development`, `RunMigrations=true`, `ConnectionStrings__PostgresDb` trỏ `bigfortune_eval`. **Trước khi sinh dữ liệu, kiểm `SELECT current_database()` = `bigfortune_eval`.**
- [ ] **Step 2:** Đăng ký một tài khoản thử nghiệm trên API cổng 5298 (thông tin thử nghiệm tự sinh, ghi vào `so-lieu/` không kèm mật khẩu), gọi `POST /api/dev/corpus?houses=200&seed=<s>` với 20 seed liên tiếp từ 20260903; đếm `Listings` (kỳ vọng ~20–26 nghìn); duyệt hàng loạt bằng SQL `UPDATE "Listings" SET "Status"=2` **chỉ trên `bigfortune_eval`**. Ghi `EVAL_SO_TIN` vào `NGUON.md`, nêu rõ "dữ liệu mô phỏng".
- [ ] **Step 3:** `do_truy_van.py`: với 3 truy vấn đại diện (bán kính 2 km; vùng isochrone; lớp giá/m² một khung nhìn) chạy `EXPLAIN (ANALYZE, BUFFERS)` câu SQL do EF sinh (lấy từ log `Microsoft.EntityFrameworkCore.Database.Command`), ghi kế hoạch thực thi (có `Index Scan using IX_Assets_Location` hay không); đo 50 lần gọi HTTP mỗi endpoint, ghi p50/p95 ms. Lưu `do-truy-van.md` + `NGUON.md` (`DO_BANKINH_P50`, `DO_BANKINH_P95`, …, kèm cấu hình máy).
- [ ] **Step 4:** So sánh isochrone/bán kính: 3 điểm gốc (trung tâm Q1, Bình Thạnh, Thủ Đức), mỗi điểm: vùng Mapbox Isochrone 15 phút xe máy (`profile=driving`, lưu GeoJSON vào `so-sanh-isochrone.json`, token đọc từ `quanly-tai-san/.env`, không in ra) và vòng tròn bán kính bằng khoảng cách tương đương (r = bán kính trung bình của đa giác isochrone). Đếm: tin trong cả hai, chỉ trong bán kính, chỉ trong isochrone. Ghi bảng + nhận xét vào `so-sanh-isochrone.md`. Không suy diễn ngoài số đếm.
- [ ] **Step 5:** Dừng API cổng 5298 (chỉ tiến trình đã tạo ở Step 1); giữ CSDL `bigfortune_eval` cho lần đo lại. Commit `docs(bao-cao): số đo truy vấn và so sánh isochrone trên dữ liệu mô phỏng`.

### Task 7: Ảnh giao diện, ảnh 3D, biểu đồ notebook

**Files:** Create `docs/bao-cao/hinh/gd-*.png`, `hinh/nb01-*.png`, `hinh/nb02-*.png`, `docs/bao-cao/so-lieu/anh-chup.md`.

- [ ] **Step 1:** Kiểm cổng 7129/8081: nếu máy chủ người dùng đang chạy thì dùng nguyên; nếu không, khởi động qua `.claude/launch.json` (`kgs-api`, `kgs-web`). Không dừng máy chủ của người dùng.
- [ ] **Step 2:** Chụp ~14 màn hình theo hai trụ cột + hỗ trợ quyết định (danh sách và FR tương ứng ghi trong `anh-chup.md`): trang chủ; tìm kiếm bộ lọc; bản đồ + bán kính; vùng isochrone; lớp giá/m²; trợ lý AI gõ; KiGi; so sánh; chi tiết tin (tổng chi phí, tiện ích xung quanh); toà nhà 3D; đăng tin + gợi ý giá AVM; đăng nhu cầu; ghép đôi/lời mời; định giá; chỉ số giá; hàng đợi kiểm duyệt quản trị. Khổ 1440×900.
- [ ] **Step 3:** Kiểm từng ảnh trước khi lưu: không có email thật/khoá/token trên màn hình, không mở DevTools, không thanh địa chỉ. Ảnh vi phạm → chụp lại.
- [ ] **Step 4:** Trích 9 ảnh `image/png` đã lưu trong hai notebook thành `hinh/nb01-<n>.png`, `hinh/nb02-<n>.png`; ghi vào `anh-chup.md` ô mã nguồn tạo ra và chú "lần chạy Colab đã lưu"; số liệu trong bảng tổng kết notebook ghi vào `NGUON.md` với tiền tố `NB01_`, `NB02_`.
- [ ] **Step 5:** Commit `docs(bao-cao): ảnh giao diện và biểu đồ thực nghiệm`.

### Task 8: Khảo sát nền tảng hiện có (mục 1.2)

**Files:** Create `docs/bao-cao/so-lieu/khao-sat-nen-tang.md`.

- [ ] **Step 1:** Duyệt bằng trình duyệt nội bộ: batdongsan.com.vn, nhatot.com, alonhadat.com.vn (trong nước); zillow.com, rightmove.co.uk (quốc tế). Mỗi nền tảng ghi **tính năng quan sát được** theo 8 tiêu chí: lọc đa tiêu chí, tìm trên bản đồ, tìm theo vùng/thời gian di chuyển, định giá tự động, trợ lý AI/hội thoại, đăng nhu cầu cho chủ nhà tiếp cận, minh bạch tổng chi phí thuê, xem toà nhà 3D. Giá trị: `Có` / `Không thấy` / `Không truy cập được`; kèm URL trang quan sát và **ngày truy cập**. Không ghi số liệu thị phần/người dùng trừ khi trang chính thức công bố (kèm nguồn).
- [ ] **Step 2:** Từ chối cookie không cần thiết; không đăng nhập, không điền biểu mẫu. Trang chặn truy cập → ghi `Không truy cập được`.
- [ ] **Step 3:** Commit `docs(bao-cao): khảo sát tính năng các nền tảng bất động sản`.

### Task 9: Tài liệu tham khảo đã kiểm

**Files:** Modify `docs/bao-cao/tham-khao.md`.

- [ ] **Step 1:** Lập danh mục IEEE cho các chủ đề: LightGBM (Ke và cộng sự, NeurIPS 2017); conformal prediction (Vovk, Gammerman, Shafer 2005; Lei và cộng sự, JASA 2018; Angelopoulos & Bates 2021); hedonic (Rosen 1974, JPE; Eurostat *Handbook on Residential Property Price Indices* 2013); AVM (IAAO *Standard on Automated Valuation Models*); UML (OMG UML 2.5.1); OOAD (Larman, *Applying UML and Patterns*); kỹ thuật phần mềm (Sommerville); mẫu thiết kế (Gamma và cộng sự); kiến trúc ứng dụng doanh nghiệp (Fowler, PoEAA); SOLID (Martin); Sutherland–Hodgman (1974, CACM); tài liệu chính thức: PostGIS, PostgreSQL, ASP.NET Core, EF Core, SignalR, Mapbox (Isochrone, Tilequery, GL JS), Gemini Live API, Groq API, Terraform AWS provider, AWS (ALB, Auto Scaling, RDS), Docker, GitHub Actions.
- [ ] **Step 2:** Kiểm từng mục có DOI bằng công cụ Scholar Sidekick (`verifyCitation`/`resolveIdentifier`); mục không có DOI kiểm bằng trang chính thức (ghi ngày truy cập). Mục không xác minh được → **loại**, không giữ.
- [ ] **Step 3:** Mỗi mục có cột "Dùng ở mục" (để chương trích đúng). Commit `docs(bao-cao): danh mục tài liệu tham khảo đã kiểm`.

### Task 10: Kiểm thử chức năng theo ca sử dụng (mục 6.3)

**Files:** Create `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md`.

- [ ] **Step 1:** Soạn 16–20 test case cho các UC trọng tâm của đề cương (tìm kiếm bản đồ/isochrone, tìm bằng ngôn ngữ tự nhiên, KiGi, đăng tin, kiểm duyệt, đăng nhu cầu, mời & phản hồi lời mời, yêu cầu xem nhà, định giá, báo vi phạm): `| Mã TC | UC/FR | Tiền điều kiện | Bước | Kết quả mong đợi |`.
- [ ] **Step 2:** Thực hiện thật trên môi trường dev (trình duyệt nội bộ); ghi cột `Kết quả thực tế`, `Đạt/Không đạt`, ngày. Ca không đạt ghi đúng hiện tượng — không sửa mã sản phẩm trong plan này, báo người dùng.
- [ ] **Step 3:** Commit `docs(bao-cao): kết quả kiểm thử chức năng`.

### Task 11: CỔNG — người dùng duyệt bộ minh chứng

- [ ] **Step 1:** Tóm tắt cho người dùng: số liệu mới trong `NGUON.md`, ảnh, sơ đồ đã sửa/thêm, ca kiểm thử không đạt, nguồn không xác minh được. **DỪNG** chờ phản hồi trước Giai đoạn 4.

---

# GIAI ĐOẠN 4 — VIẾT TỪNG CHƯƠNG

**Quy trình chung cho Task 12–18** (mỗi chương một task, theo thứ tự đã thống nhất):
1. Đọc mục tương ứng của spec (mục 4) và các nguồn ghi trong bảng của chương; đọc lại `anh-xa-hinh-bang.md`, `NGUON.md`, `tham-khao.md`, `thuat-ngu.md`.
2. Viết `docs/bao-cao/<tệp>.md`: đề mục đúng số của spec; mỗi hình/bảng có chú thích `**Hình C.N.** …` (dưới hình) / `**Bảng C.N.** …` (trên bảng) và chèn ảnh `![](hinh/…)`; mỗi số kèm `<!-- nguon: MÃ -->`; trích dẫn `[n]` theo `tham-khao.md`; đoạn mã ≤ 25 dòng, chú thích `**Đoạn mã C.N.** … (đường dẫn tệp)`.
3. Mục **Tiểu kết** cuối chương: 1 đoạn, nối sang chương sau.
4. Kiểm tra: `python docs/bao-cao/tools/kiem_tra.py docs/bao-cao/<tệp>.md` → 0 lỗi; số trang ước tính nằm trong khung của spec mục 2 (±15%).
5. Cập nhật `README.md` (trạng thái chương) và `thuat-ngu.md`; commit `docs(bao-cao): bản thảo <chương>`.
6. **DỪNG — trình người dùng xem xét.** Nhận phản hồi, sửa, kiểm lại bước 4, commit `docs(bao-cao): sửa <chương> theo góp ý`. Chỉ sang task kế tiếp khi người dùng đồng ý.

### Task 12: Chương 2 — Phân tích yêu cầu hệ thống (`chuong-2.md`, 18–22 trang)
- Nội dung theo spec 2.1–2.8. FR/NFR/BR đánh mã `FR-01…`, `NFR-01…`, `BR-01…`; mỗi NFR có cột "Tiêu chí đo" để Chương 6 đo; BR lấy từ `docs/thiet-ke-he-thong.md` Phụ lục A và `Domain/Rules`.
- Đặc tả 8 UC trọng tâm (bảng: tên, tác nhân, tiền/hậu điều kiện, luồng chính, luồng thay thế, quy tắc liên quan); đặc tả còn lại chuyển `phu-luc.md` Phụ lục A.
- Sinh kèm bảng truy vết khung `FR → UC` (dùng lại ở Task 16).

### Task 13: Chương 3 — Thiết kế hệ thống (`chuong-3.md`, 19–23 trang)
- Theo spec 3.1–3.9; bảng quyết định kiến trúc (vấn đề – lựa chọn – phương án khác – đánh đổi) ≥ 8 dòng, gồm: ba dịch vụ độc lập; `geography` vs `geometry`; LLM chỉ sinh bộ lọc; ML-service tách riêng + circuit breaker; token tạm cho giọng nói; Repository/UoW mỏng; ALB + ASG thay CloudFront; Terraform hai phần.
- 3.8 chỉ mức thiết kế (Global Constraints về AWS). Sơ đồ phụ lục ghi vào `phu-luc.md` Phụ lục B, C.

### Task 14: Chương 4 — Các giải pháp kỹ thuật trọng tâm (`chuong-4.md`, 21–25 trang)
- Mỗi mục 4.1–4.7 đúng khung (a)→(e) của spec. 4.1 dùng `do-truy-van.md`, `so-sanh-isochrone.md`; 4.2 dùng `kgs-api/eval/assistant/results.md` và `results_v1_truoc_khi_sua.md` (ghi rõ bộ 43 câu tự gán nhãn); 4.4 dùng `avm.report.json` làm số chính, biểu đồ `nb01-*` kèm chú lần chạy Colab và bảng so sánh độ lệch; 4.5 dùng notebook 02 + `price_index.json`; 4.7 trình bày mức đáp ứng một phần mục tiêu 3b, không dùng cụm cấm.

### Task 15: Chương 5 — Xây dựng và triển khai (`chuong-5.md`, 8–10 trang)
- Theo spec 5.1–5.6; ảnh `gd-*` gắn FR; 5.4 dùng sơ đồ CI/CD (Task 5); 5.5 viết theo giọng thiết kế/quy trình, tuyệt đối theo Global Constraints AWS. Hướng dẫn cài đặt chuyển `phu-luc.md` Phụ lục E.

### Task 16: Chương 6 — Kiểm thử và đánh giá (`chuong-6.md`, 7–9 trang)
- 6.2 từ log Task 3; 6.3 từ Task 10; 6.4 chỉ các NFR có số đo (Task 6, rate limit, circuit breaker qua test); 6.5 bảng tổng hợp tham chiếu Chương 4, không lặp số chi tiết; 6.6 ma trận `FR/UC → thiết kế → mã → test → trạng thái` mở rộng từ Task 12, kèm đối chiếu mục tiêu đề cương (spec mục 6).

### Task 17: Chương 1 — Tổng quan và cơ sở lý thuyết (`chuong-1.md`, 11–13 trang)
- Viết sau cùng: mỗi tiểu mục lý thuyết chỉ chứa khái niệm đã được dùng ở Ch2–Ch6 và kết bằng "được áp dụng ở mục X.Y"; 1.2 lấy từ `khao-sat-nen-tang.md`; mọi khái niệm có trích dẫn `tham-khao.md`.

### Task 18: Mở đầu, Kết luận, Tóm tắt, phụ lục, khung cam đoan/cảm ơn
- `mo-dau.md` (4–5 trang) theo spec mục 3, gồm đoạn giải trình điều chỉnh phạm vi (QĐ-1) — không nhắc trạng thái AWS, không nhắc Data Engineering như việc đang làm.
- `ket-luan.md` (3–4 trang) theo spec mục 5, bảng đối chiếu mục tiêu (spec mục 6, dòng AWS giữ đúng câu chữ đã duyệt).
- `tom-tat.md` (~1 trang, có số liệu chính có nguồn); `phu-luc.md` A–E hoàn chỉnh; `cam-doan-cam-on.md` khung để người dùng tự viết phần cá nhân.
- Kiểm toàn bộ: `python docs/bao-cao/tools/kiem_tra.py docs/bao-cao/*.md` → 0 lỗi; tổng ước tính trang nằm trong 90–110 (Mở đầu + chương + Kết luận). **DỪNG** trình người dùng.

*Giai đoạn 5 (dựng `.docx` theo quy ước spec mục 7, mục lục, danh mục tự động, bìa BM09, rà soát cuối) lập kế hoạch riêng sau khi Task 18 được duyệt.*
