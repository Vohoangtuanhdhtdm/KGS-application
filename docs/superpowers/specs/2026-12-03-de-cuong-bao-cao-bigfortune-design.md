# Đề cương chi tiết Báo cáo tốt nghiệp — BigFortune

> **Trạng thái:** **đã phê duyệt** (03/12/2026); **sửa đổi 10/12/2026 — xem mục 0A, ưu tiên hơn mọi mục bên dưới khi mâu thuẫn.**
> **Tài liệu làm việc liên quan:** [`docs/bao-cao/2026-12-03-brainstorm-de-cuong.md`](../../bao-cao/2026-12-03-brainstorm-de-cuong.md)
> (kiểm kê, phản biện, các quyết định QĐ-1 → QĐ-4).
> Ký hiệu: **[TT]** đã kiểm trong mã/tệp · **[ĐX]** đề xuất của người soạn đề cương · **[CXN]** cần xác nhận.

---

## 0A. Sửa đổi 10/12/2026 — theo quy định của trường (thay QĐ-2, QĐ-4, QĐ-6)

**Căn cứ:** lưu ý của trường gửi người dùng ngày 10/12/2026 (50–70 trang; tập trung bài toán – giải pháp –
công nghệ – triển khai – kết quả; hạn chế lý thuyết và tổng quan); quy định "QUY ĐỊNH LÀM BCTN" (tóm tắt
có số trang tại [`docs/bao-cao/quy-dinh-truong.md`](../../bao-cao/quy-dinh-truong.md)); mẫu bìa BM07 và
"Thứ tự trong Báo cáo/Đồ án tốt nghiệp". **Người dùng chọn (10/12/2026):** 5 chương; chuyển nhiều nội dung
sang phụ lục; sửa lỗi khôi phục tin (BR-12) bằng PR riêng.

**QĐ-6 (thay thế):** **50–70 trang** tính từ Mở đầu đến hết Tài liệu tham khảo; mục tiêu **~62 trang**.
Phụ lục không tính, không đánh số trang. Khung ~150 trang cũ hết hiệu lực.

**QĐ-2 (thay thế) — 5 chương:**

| Phần | Trang | Nội dung giữ trong thân bài | Chuyển phụ lục |
|---|---|---|---|
| Mở đầu | ~3 | Lý do; mục tiêu; đối tượng – phạm vi (gồm giải trình điều chỉnh phạm vi); phương pháp; bố cục 5 chương | — |
| **C1. Tổng quan bài toán và công nghệ sử dụng** | ~6 | 1.1 Bài toán tìm kiếm – kết nối BĐS trực tuyến (ngắn); 1.2 Khảo sát nền tảng hiện có + bảng so sánh → khoảng trống; 1.3 Hướng tiếp cận của BigFortune (hai trụ cột + hỗ trợ quyết định); 1.4 Công nghệ sử dụng và cơ sở lựa chọn (một bảng). **Bỏ** các mục lý thuyết cũ 1.3–1.6; khái niệm cần thiết (PostGIS, isochrone, LightGBM, conformal, hedonic, structured output) giải thích 1–3 câu ngay chỗ dùng ở C4 | — |
| **C2. Phân tích yêu cầu** | ~11 | 2.1 Nghiệp vụ và quy trình đề xuất (Hình 2.1); 2.2 Tác nhân, FR (bảng gọn), NFR có tiêu chí đo, BR (chỉ các quy tắc chính, bảng gọn); 2.3 Use case tổng quát + **4 đặc tả**: tìm kiếm bản đồ/isochrone; tìm bằng ngôn ngữ tự nhiên (KiGi là luồng thay thế); đăng nhu cầu – mời – phản hồi; kiểm duyệt tin; 2.4 Mô hình lớp lĩnh vực (1 hình); 2.5 Vòng đời tin đăng (1 hình) | UC phân hệ, các đặc tả còn lại, BR đầy đủ + truy vết mã, BCE, sơ đồ hoạt động, trạng thái nhu cầu/lời mời/yêu cầu xem nhà |
| **C3. Thiết kế hệ thống** | ~13 | 3.1 Kiến trúc tổng thể, thành phần, phân tầng, bảng quyết định kiến trúc; 3.2 Thiết kế tương tác: 3–4 tuần tự (trợ lý AI, ghép đôi, kiểm duyệt thời gian thực, định giá); 3.3 Lớp thiết kế (1 hình tiêu biểu); 3.4 CSDL: ERD + thiết kế vật lý dữ liệu không gian; 3.5 API và bảo mật (ngắn); 3.6 Kiến trúc triển khai: UML deployment + AWS (chỉ thiết kế) | Tuần tự và lớp còn lại, mô hình khái niệm, lược đồ quan hệ, từ điển dữ liệu, sitemap |
| **C4. Hiện thực giải pháp và triển khai** | ~16 | Mỗi mục: vấn đề → giải pháp → mã cốt lõi ngắn → kết quả → hạn chế. 4.1 Tìm kiếm hợp nhất và không gian + thực nghiệm isochrone/bán kính, thời gian truy vấn; 4.2 Ngôn ngữ tự nhiên + KiGi + đánh giá 43 câu; 4.3 Ghép đôi hai chiều và sàng lọc nhu cầu; 4.4 AVM (~3,5 trang); 4.5 Chỉ số giá hedonic (~1,5); 4.6 Toà nhà 3D (~1); 4.7 Kiểm soát chất lượng thông tin (~1); 4.8 Sản phẩm: ~6 ảnh giao diện tiêu biểu; 4.9 Đóng gói, CI/CD, mã hạ tầng AWS (QĐ-3 giữ nguyên) | Ảnh giao diện còn lại, biểu đồ notebook phụ, hướng dẫn cài đặt |
| **C5. Kiểm thử và đánh giá** | ~8 | Phương pháp & môi trường; kiểm thử tự động (số liệu); kiểm thử chức năng (bảng tóm tắt); đánh giá NFR; tổng hợp kết quả giải pháp; mức độ hoàn thành mục tiêu đề cương | Bảng test case đầy đủ, ma trận truy vết đầy đủ, bộ 43 câu |
| Kết luận và kiến nghị | ~2 | Kết quả; đóng góp; hạn chế; hướng phát triển và kiến nghị | — |
| Tài liệu tham khảo | ~3 | APA | — |

Mục 6 (ánh xạ mục tiêu) giữ nguyên ý, đổi vị trí theo chương mới. Tiểu kết mỗi chương ≤ 1 đoạn.

**QĐ-4 (thay thế) — trình bày theo quy định trường (p09–p12, p22):** A4 đứng; lề **trái 3,5 cm, phải/trên/dưới
2 cm**; Times New Roman 13, căn đều; **giãn dòng 1,2 lines; đoạn trên 6 pt, dưới 6 pt**; thụt đầu dòng 1,27 cm
(trường không quy định, giữ). Tên chương cỡ 14–16 in hoa đậm căn giữa; mức 1 (1.1) cỡ 13 in hoa đậm căn trái;
mức 2 (1.1.1) thường đậm; mức 3 (1.1.1.1) thường nghiêng; tối đa 4 cấp; mỗi nhóm ≥ 2 tiểu mục; không dấu câu
cuối đề mục. Tên bảng cỡ 12 đậm, căn trái, **trên** bảng; nội dung bảng 12; tiêu đề cột 12 đậm; chú thích cuối
bảng 10 nghiêng; tên hình cỡ 12 đậm, **dưới** hình; hình/bảng không tự vẽ ghi "(Nguồn: Tác giả, năm)". Công
thức đánh số (C.N), lùi 2 cm. Trang i, ii… từ phụ bìa đến hết danh mục; số Ả Rập từ Mở đầu đến hết TLTK, giữa
chân trang; bìa và phụ lục không đánh số. **Trích dẫn APA (bản 6) tác giả – năm**; danh mục: tài liệu tiếng Việt
trước, nước ngoài sau; xếp theo tên (người Việt) / họ (người nước ngoài); dòng thứ hai lùi 0,5 inch. Tóm tắt
tiếng Việt ≤ 500 từ. Thứ tự phần đầu theo tệp "Thứ tự trong Báo cáo/Đồ án": bìa ngoài, bìa phụ, quyết định giao
đề tài, theo dõi tiến độ (BM05), các phiếu chấm, (BM11 nếu có), cam đoan, cảm ơn, tóm tắt, mục lục, DM viết tắt,
DM bảng, DM hình. **Bìa BM07:** "ĐỒ ÁN TỐT NGHIỆP" (khoá D22), "VIỆN CÔNG NGHỆ SỐ", "Thành phố Hồ Chí Minh,
tháng 12 năm 2026". Văn bản tự gọi là **"đồ án"**.

**Hệ quả:** đánh số hình/bảng trong `anh-xa-hinh-bang.md` phải làm lại theo cấu trúc mới; `tham-khao.md` chuyển
sang APA; Chương 2 bản thảo (a02f4f9 + sửa vòng 1) được rút gọn theo bảng trên, nội dung thừa chuyển phụ lục.

---

## 0. Mục đích, phạm vi và nguyên tắc

**Đề tài:** XÂY DỰNG NỀN TẢNG HỖ TRỢ TÌM KIẾM VÀ KẾT NỐI BẤT ĐỘNG SẢN BIGFORTUNE.
**Sinh viên:** Võ Hoàng Tuấn · Lớp D22KTPM03 · Khoá D22 · **Ngành: Kỹ thuật phần mềm** · GVHD: ThS. Trần
Bá Minh Sơn (người dùng xác nhận 03/12/2026).

**Mục đích của tài liệu này:** chốt cấu trúc mục 15 (Nội dung các chương) đến mức tiểu mục, xác định
nội dung, sơ đồ, bảng, số liệu và nguồn minh chứng cho từng mục, để Giai đoạn 3 (thu thập minh chứng) và
Giai đoạn 4 (viết từng chương) thực hiện được mà không phải quyết định lại cấu trúc.

**Các quyết định nền (đã chốt):**
- **QĐ-1 — Hướng A:** mô tả sản phẩm hiện tại; đề cương `VoHoangTuan_De_Cuong_Tot_Nghiep_CNTT.docx` là
  đề cương chính thức; điều chỉnh phạm vi giải trình ở Mở đầu và Kết luận (bảng ánh xạ mục tiêu ở mục 6).
- **QĐ-2 — 6 chương;** kết quả thực nghiệm từng giải pháp ở Chương 4, Chương 6 đánh giá hệ thống tích hợp.
- **QĐ-3 (sửa 03/12/2026) — AWS:** phiên bản báo cáo này trình bày **kiến trúc, mã hạ tầng và quy trình
  triển khai**; phần vận hành thực tế bổ sung ở phiên bản sau. **Không ghi trạng thái vận hành vào báo
  cáo** — trạng thái theo dõi nội bộ ở mục 12; đồng thời không viết câu nào ngụ ý hệ thống đang chạy
  trên AWS (URL, "đang vận hành", số đo từ môi trường thật).
- **QĐ-5 — Lộ trình còn lại:** **bỏ** app Flutter; **không** làm lại ML/DL (giữ AVM LightGBM và hedonic hiện
  tại); **Data Engineering: bỏ khỏi phiên bản báo cáo này** (không thiết kế, không vẽ sơ đồ) — khi thực hiện
  sẽ brainstorming riêng. Mục tiêu 1 trình bày ở mức đáp ứng một phần (quy trình dữ liệu phục vụ ML); kho
  dữ liệu nhiều tầng thuộc Hướng phát triển.
- **QĐ-6 — Dung lượng:** toàn bộ báo cáo tối đa khoảng **150 trang**; cân đối lại khi cần.
- **QĐ-4 — Quy ước trình bày** (mục 7).
- **Mặc định đã thống nhất:** số liệu ML chính từ `ml-service/models/avm.report.json` (mô hình đang phục
  vụ), notebook là minh hoạ quy trình kèm ghi chú độ lệch; không có mục riêng về đơn vị thực tập; sơ đồ
  sửa trên bản sao `SoDo_BigFortune_VoHoangTuan_v5.drawio`.

**Nguyên tắc bắt buộc khi viết:**
1. Tên sản phẩm là **BigFortune** trong mọi phần văn bản, chú thích, sơ đồ. Định danh kỹ thuật trong mã
   (`kgs-api`, `kgs_api`, `quanly-tai-san`, `KGS_MODELS_BUCKET`…) giữ nguyên khi trích dẫn, kèm một chú
   thích ở lần đầu: "*KGS là tên nội bộ trước đây của dự án, còn giữ trong định danh mã nguồn*".
2. Không khẳng định điều chưa có trong mã. Danh sách **không được khẳng định** [TT]: tìm kiếm vector/ngữ
   nghĩa (nhánh Vector/Hybrid tự lùi về Keyword); phát hiện tin bất thường/trùng bằng ML; điểm tin cậy
   tổng hợp cho tin đăng; kho dữ liệu nhiều tầng/điều phối pipeline; học sâu đa phương thức; ứng dụng di
   động (đã bỏ — QĐ-5); định giá thuê; hạ tầng Data Engineering / kho dữ liệu nhiều tầng (không có trong phiên bản này — QĐ-5).
3. Mô hình LLM (Groq, Gemini) là **dịch vụ bên thứ ba được tích hợp**; mô hình **tự huấn luyện** của đề
   tài chỉ có AVM (LightGBM) và mô hình hồi quy hedonic.
4. Giá trong dữ liệu là **giá rao bán**, không phải giá giao dịch.
5. Mọi con số ghi nguồn (tệp, lần chạy, ngày). Không tạo số liệu khảo sát, kết quả kiểm thử, thực nghiệm
   hay tài liệu tham khảo.
6. Không đưa bí mật (khoá, mật khẩu, chuỗi kết nối, token) vào báo cáo.
7. Mỗi kỹ thuật chỉ được giải thích **một lần** ở vị trí chính của nó; các chương khác tham chiếu
   ("xem mục 4.4.3"). Quy tắc phân vai: Ch1 *khái niệm* → Ch3 *cái gì và vì sao* → Ch4 *giải pháp + thực
   nghiệm* → Ch5 *hiện thực, đóng gói, vận hành* → Ch6 *kết quả đo được*.

---

## 1. Toàn bộ thành phần báo cáo (theo thứ tự trường quy định)

| # | Thành phần | Người thực hiện | Ghi chú |
|---|---|---|---|
| 1 | Bìa ngoài | Soạn theo mẫu BM09 | In giấy bìa xanh dương, ép kiếng |
| 2 | Bìa phụ | Soạn theo mẫu BM09 | [CXN: bìa phụ có khác bìa ngoài không — mặc định giống nội dung bìa ngoài] |
| 3–6 | Quyết định giao đề tài, nhận xét GVHD, nhận xét GVPB/thư ký/chủ tịch, biên bản & phiếu chấm | **Sinh viên tự bổ sung** | Không soạn, không giả lập; chỉ chừa vị trí |
| 7 | Lời cam đoan | Soạn khung | Sinh viên đọc lại, ký |
| 8 | Lời cảm ơn | Soạn khung | Sinh viên tự viết phần cá nhân |
| 9 | Tóm tắt | Viết sau cùng | ~1 trang; bối cảnh – mục tiêu – phương pháp – kết quả chính (có số) – kết luận |
| 10 | Mục lục | Tự động (Word) | Đến cấp 3 |
| 11 | Danh mục thuật ngữ viết tắt | Tổng hợp khi viết | Sắp xếp A→Z |
| 12–13 | Danh mục bảng, danh mục hình | Tự động (Word caption) | |
| 14 | **Mở đầu** (độc lập, không đánh số chương) | Viết | Mục 3 dưới đây |
| 15 | **Nội dung 6 chương** | Viết | Mục 4 |
| 16 | **Kết luận và kiến nghị** (độc lập) | Viết | Mục 5 |
| 17 | Tài liệu tham khảo | Tổng hợp | Chuẩn IEEE [ĐX], mục 7 |
| 18 | Phụ lục | Tổng hợp | Mục 4.7 |

---

## 2. Dung lượng dự kiến [ĐX]

Mục tiêu khoảng **90–110 trang** phần Mở đầu + nội dung + Kết luận (không gồm phần hành chính, danh mục,
phụ lục), để toàn bộ báo cáo không vượt ~150 trang (QĐ-6).

| Phần | Tỷ trọng | Trang (ước) |
|---|---|---|
| Mở đầu | 4% | 4–5 |
| Ch1 Tổng quan và cơ sở lý thuyết | 12% | 11–13 |
| Ch2 Phân tích yêu cầu | 20% | 18–22 |
| Ch3 Thiết kế hệ thống | 21% | 19–23 |
| Ch4 Các giải pháp kỹ thuật trọng tâm | 23% | 21–25 |
| Ch5 Xây dựng và triển khai | 9% | 8–10 |
| Ch6 Kiểm thử và đánh giá | 8% | 7–9 |
| Kết luận và kiến nghị | 3% | 3–4 |

---

## 3. MỞ ĐẦU (độc lập)

1. **Lý do chọn đề tài** — vấn đề tìm kiếm & kết nối BĐS trực tuyến (không nêu công nghệ).
2. **Mục tiêu đề tài** — chép đúng 3 nhóm mục tiêu của đề cương đăng ký, diễn đạt lại gọn.
3. **Đối tượng và phạm vi nghiên cứu** — gồm **đoạn giải trình điều chỉnh phạm vi** (QĐ-1): giữ trọng tâm
   tìm kiếm và kết nối; loại ba phân hệ Đối tác & Giao dịch, Tài chính, Vận hành; phần độ tin cậy tin đăng
   thực hiện bằng cơ chế kiểm soát chất lượng thông tin chứ chưa dùng ML; bổ sung trợ lý AI, KiGi, ghép
   đôi hai chiều, toà nhà 3D, chỉ số hedonic. Phạm vi dữ liệu: định giá chỉ mảng mua bán.
4. **Phương pháp nghiên cứu** — nghiên cứu tài liệu, OOAD, phát triển lặp – tăng dần, thực nghiệm có
   baseline (đúng như đề cương).
5. **Ý nghĩa khoa học và thực tiễn** — ngắn, không quảng cáo.
6. **Bố cục báo cáo** — một đoạn mô tả 6 chương.

*Không có trong Mở đầu:* mô tả công nghệ, khảo sát nền tảng, chi tiết nghiệp vụ (thuộc Ch1, Ch2).

---

## 4. NỘI DUNG CÁC CHƯƠNG

Ký hiệu nguồn: **drawio:** trang trong `SoDo_KGS_VoHoangTuan_v4.drawio` (tên trang hiện tại) ·
**md:** `docs/thiet-ke-he-thong.md` / `docs/thiet-ke-co-so-du-lieu.md` · **mới:** cần vẽ/thu thập.
Số hình/bảng ghi ở dạng "H2.x"/"B2.x" — đánh số chính thức khi viết.

### CHƯƠNG 1. TỔNG QUAN VÀ CƠ SỞ LÝ THUYẾT

**Vai trò:** xác lập bài toán, khoảng trống của các giải pháp hiện có, và chỉ những kiến thức nền được
dùng ở Ch2–Ch6.

| Mục | Nội dung | Hình/bảng | Nguồn |
|---|---|---|---|
| 1.1 Bài toán tìm kiếm và kết nối BĐS trực tuyến | 1.1.1 Đặc điểm thị trường, hành vi tìm kiếm theo vị trí, theo tổng chi phí. 1.1.2 Ba vấn đề: thông tin thiếu minh bạch; tìm theo vị trí chỉ dừng ở quận/phường hoặc bán kính; kết nối một chiều (người tìm phải tự tìm). | — | Tài liệu tham khảo [cần tìm]; không dùng số liệu khảo sát tự tạo |
| 1.2 Khảo sát các nền tảng hiện có | 1.2.1 Nền tảng trong nước (batdongsan.com.vn, Nhà Tốt/Chợ Tốt, …). 1.2.2 Tham chiếu quốc tế (Zillow – Zestimate, Rightmove, …). 1.2.3 Bảng so sánh tính năng quan sát được (tìm bản đồ, isochrone, định giá, trợ lý AI, đăng nhu cầu, minh bạch chi phí) → khoảng trống → hướng tiếp cận của BigFortune. | B1.1 so sánh tính năng | **mới** — khảo sát trực tiếp trang web, ghi ngày truy cập |
| 1.3 Cơ sở kỹ thuật phần mềm | Quy trình lặp – tăng dần; OOAD và UML (các loại sơ đồ được dùng); kiến trúc phân tầng; nguyên lý SOLID và các mẫu thiết kế được dùng (Repository, Unit of Work, Strategy/Adapter, Composite, Specification, Interceptor). Mỗi khái niệm kết bằng "áp dụng ở mục …". | — | Tài liệu chuẩn |
| 1.4 Cơ sở dữ liệu quan hệ và dữ liệu không gian | Chuẩn hoá (1NF–3NF); PostGIS; SRID 4326; `geography` vs `geometry`; chỉ mục GiST/R-tree; vị từ không gian (`ST_DWithin`, `ST_Intersects`); isochrone; point-in-polygon; trích xuất đặc trưng 3D từ footprint (extrusion) — gộp ngắn ở đây. | H1.1 minh hoạ bán kính vs isochrone [ĐX] | Tài liệu PostGIS chính thức |
| 1.5 Học máy cho dữ liệu dạng bảng và định giá | AVM; gradient boosting, LightGBM (leaf-wise, categorical native); biến đổi log giá; độ đo MdAPE, PPE10/PPE20, RMSLE; split conformal prediction; phương pháp hedonic và chỉ số giá time-dummy; mix shift. | — | Bài báo gốc LightGBM, tài liệu conformal, hedonic index |
| 1.6 Mô hình ngôn ngữ lớn và hội thoại giọng nói | Structured output, function calling, hội thoại audio thời gian thực, token tạm. **Nêu rõ: đề tài tích hợp mô hình của bên thứ ba, không huấn luyện LLM.** | — | Tài liệu nhà cung cấp |
| 1.7 Công nghệ sử dụng và cơ sở lựa chọn | Bảng: thành phần – công nghệ – tiêu chí chọn – phương án đã cân nhắc (ASP.NET Core 8, EF Core + Npgsql, PostgreSQL/PostGIS, React + TanStack, Mapbox GL/Leaflet, FastAPI, LightGBM, Hangfire, SignalR, Docker, GitHub Actions, AWS, Terraform). | B1.2 | `package.json`, `.csproj`, `requirements.txt` |
| 1.8 Tiểu kết | | | |

### CHƯƠNG 2. PHÂN TÍCH YÊU CẦU HỆ THỐNG

**Vai trò:** chuyển bài toán thành yêu cầu có mã định danh và mô hình phân tích (chưa có quyết định công nghệ).

| Mục | Nội dung | Hình/bảng | Nguồn |
|---|---|---|---|
| 2.1 Khảo sát và phân tích nghiệp vụ | 2.1.1 Các bên liên quan và tác nhân. 2.1.2 Quy trình hiện tại của người tìm nhà và người đăng tin (as-is) và điểm nghẽn. 2.1.3 Quy trình đề xuất theo hai trụ cột (to-be): tìm kiếm; kết nối hai chiều. | H2.1 quy trình to-be [ĐX — có thể dùng Activity tổng quát] | md Phần 0, 2 |
| 2.2 Xác định yêu cầu | 2.2.1 Phạm vi và ranh giới hệ thống (những gì nằm ngoài: dịch vụ bên thứ ba, thanh toán, hợp đồng). 2.2.2 Tác nhân (4 vai + bộ hẹn giờ). 2.2.3 **Yêu cầu chức năng FR-01…** nhóm theo 2 trụ cột + hỗ trợ quyết định + nền tảng. 2.2.4 **Yêu cầu phi chức năng NFR-01…** mỗi NFR có **tiêu chí đo** (để Ch6 đo). 2.2.5 **Quy tắc nghiệp vụ BR-01…** (md Phụ lục A). 2.2.6 Ràng buộc và giả định (dữ liệu chỉ có tin bán; hạn mức dịch vụ miễn phí; tài khoản AWS gói Free). | B2.1 FR · B2.2 NFR · B2.3 BR | md Phụ lục A; mã `Domain/Rules`, `RateLimitingExtensions.cs` |
| 2.3 Mô hình hoá ca sử dụng | 2.3.1 Use case tổng quát. 2.3.2–2.3.7 Use case theo phân hệ: tài khoản; tìm kiếm & AI; đăng tin & quản lý BĐS; nhu cầu & ghép đôi; tương tác & toà nhà; quản trị & kiểm duyệt. 2.3.8 **Đặc tả 6–8 ca trọng tâm** (UC tìm kiếm bản đồ/isochrone, UC tìm bằng ngôn ngữ tự nhiên, UC trò chuyện KiGi, UC đăng tin, UC đăng nhu cầu, UC mời & phản hồi lời mời, UC kiểm duyệt tin, UC định giá); các đặc tả còn lại → Phụ lục A. | H2.2–H2.8; B2.4… đặc tả | drawio: *Hình 2.3, 2.4d, 2.4a, 2.4, 2.4b, 2.4e, 2.4c* |
| 2.4 Mô hình lớp lĩnh vực | Khái niệm và quan hệ: người dùng – tài sản – căn – tin đăng; tương tác quanh tin đăng; nhu cầu và lời mời. | H2.9–H2.10 | drawio: *Hình 2.5, 2.6* |
| 2.5 Mô hình phân tích Boundary – Control – Entity | Hiện thực ca sử dụng bằng lớp phân tích: đăng tin & kiểm duyệt; nhu cầu & ghép đôi. | H2.11–H2.12 | drawio: *Hình 2.6a, 2.6b* |
| 2.6 Luồng hoạt động nghiệp vụ | Đăng tin; đăng nhu cầu & sàng lọc; xử lý báo vi phạm; tác vụ định kỳ. | H2.13–H2.16 | drawio: *Hình 2.9, 2.9a, 2.9b, 2.9c* |
| 2.7 Vòng đời đối tượng | Trạng thái tin đăng; trạng thái nhu cầu, lời mời, yêu cầu xem nhà, báo vi phạm. | H2.17–H2.18 | drawio: *Hình 2.7, 2.8* |
| 2.8 Tiểu kết | | | |

### CHƯƠNG 3. THIẾT KẾ HỆ THỐNG

**Vai trò:** chuyển mô hình phân tích thành thiết kế có thể hiện thực; mỗi quyết định có lý do và đánh đổi.

| Mục | Nội dung | Hình/bảng | Nguồn |
|---|---|---|---|
| 3.1 Kiến trúc tổng thể | 3.1.1 Kiến trúc mức cao: ba dịch vụ độc lập (SPA, API, ML-service) + dịch vụ bên ngoài. 3.1.2 Sơ đồ thành phần. 3.1.3 Kiến trúc phân tầng backend. 3.1.4 Kiến trúc frontend (route theo vai trò, TanStack Query, chọn động cơ bản đồ). 3.1.5 Kiến trúc ML-service (huấn luyện offline / phục vụ online). 3.1.6 Tích hợp dịch vụ bên ngoài (Groq, Gemini, Mapbox, Cloudinary, SMTP, Google). 3.1.7 **Bảng quyết định kiến trúc** (vấn đề – lựa chọn – phương án khác – đánh đổi). | H3.1–H3.3; B3.1 | drawio: *Hình 2.16, 2.17*; md Phần 6 |
| 3.2 Thiết kế tương tác | 6 luồng trọng tâm trong thân bài: kiểm duyệt thời gian thực; trợ lý AI (gõ); KiGi; định giá; ghép đôi; đăng nhập & làm mới phiên (đặt tại 3.6 nếu gọn hơn). Các luồng còn lại → Phụ lục B. | H3.4–H3.9 | drawio: *Hình 2.12, 2.11, 2.14, 2.13, 2.15, 2.10*; Phụ lục: *2.15a–f* |
| 3.3 Thiết kế lớp chi tiết | Nhóm Tin đăng; nhóm AI; nhóm Nhu cầu & ghép đôi (thân bài). Xác thực, Tương tác & báo vi phạm, Quản trị & tác vụ nền, Toà nhà 3D & thống kê → Phụ lục B. Thuyết minh mẫu thiết kế + SOLID kèm vị trí mã. | H3.10–H3.12 | drawio: *Hình 2.18, 2.19, 2.19a*; Phụ lục: *2.19b–e* (**sửa 2.19c**) |
| 3.4 Thiết kế cơ sở dữ liệu | 3.4.1 Mô hình khái niệm. 3.4.2 Mô hình logic: ERD, lược đồ quan hệ, chuẩn hoá. 3.4.3 Mô hình vật lý: kiểu dữ liệu đặc thù (`geography(point,4326)`, `text[]`, `tsvector` sinh tự động, owned types), chỉ mục (GiST, GIN, unique, composite) và ràng buộc. 3.4.4 Lưu trữ và truy vấn dữ liệu không gian. Từ điển dữ liệu → Phụ lục C. | H3.13–H3.14; B3.2–B3.3 | drawio: *Hình 2.20a, 2.20, Bảng 2.y1, 2.y6*; Phụ lục: *Bảng 2.y2–2.y5*; md CSDL; `ApplicationDbContextModelSnapshot.cs` (22 bảng) |
| 3.5 Thiết kế API và cơ chế giao tiếp | REST (quy ước tài nguyên, DTO, phân trang, ProblemDetails); SignalR; HTTP nội bộ tới ML-service (timeout, circuit breaker); WebSocket trình duyệt ↔ Gemini bằng token tạm. Bảng nhóm endpoint (không liệt kê đủ 118). | B3.4 | `Controllers/`, `Program.cs` |
| 3.6 Thiết kế bảo mật và toàn vẹn | JWT + refresh token xoay vòng; phân quyền theo vai trò và chủ sở hữu; rate limiting sliding window; quản lý bí mật; kiểm tra đầu vào; kiểm toán (audit) và nhật ký kiểm duyệt; quyền riêng tư nhu cầu ẩn danh. | (H3.9 đăng nhập) | `AuthService`, `OwnerPolicy`, `RateLimitingExtensions` |
| 3.7 Thiết kế giao diện và sitemap | Ba không gian theo vai trò; sitemap; nguyên tắc giao diện (không chụp màn hình ở đây). | H3.15 | drawio: *Hình 2.21* (đối chiếu 32 route) |
| 3.8 Thiết kế kiến trúc triển khai | 3.8.1 Deployment diagram (UML). 3.8.2 Kiến trúc AWS (Route 53, ALB, ASG 2 AZ, RDS, ECR, S3, Parameter Store, CloudWatch…) và **lý do chọn** (ALB thay CloudFront bị từ chối; phạm vi HA). 3.8.3 Kiểm tra tình trạng, tự phục hồi, quay lui. *Chỉ ở mức thiết kế; vận hành thực tế ở 5.5.* | H3.16–H3.17 | **mới** (UML deployment); `deploy/kien-truc-aws.drawio`, `kien-truc-aws.md`; **thay** *Hình 2.23* |
| 3.9 Tiểu kết | | | |

### CHƯƠNG 4. CÁC GIẢI PHÁP KỸ THUẬT TRỌNG TÂM

**Vai trò:** phần nghiên cứu của đề tài. Mỗi mục theo khung **(a) vấn đề và trụ cột phục vụ → (b) thiết
kế/thuật toán → (c) hiện thực cốt lõi (trích mã ngắn) → (d) kết quả thực nghiệm/đánh giá → (e) hạn chế.**

| Mục | Nội dung | Hình/bảng | Nguồn |
|---|---|---|---|
| 4.1 Tìm kiếm hợp nhất và truy vấn không gian *(Trụ cột 1, phục vụ cả Trụ cột 2)* | Bộ lọc dùng chung `ListingSearchFilter` cho 5 nơi (tìm kiếm, bản đồ, ghép đôi, báo tin, trợ lý AI); lọc theo tổng chi phí; bán kính (`ST_DWithin`) và vùng tiếp cận isochrone (`ST_Intersects`, sửa đa giác `Buffer(0)`); sắp xếp gần nhất; lớp giá/m² theo khung nhìn; ranh giới phường 2025 (STRtree, point-in-polygon); tiện ích xung quanh (Mapbox Tilequery + tile). **Thực nghiệm:** so sánh tìm theo isochrone với bán kính (theo yêu cầu đề cương) + đo thời gian truy vấn và kế hoạch thực thi có dùng chỉ mục. | H4.1 luồng "một bộ lọc – năm nơi dùng" (**mới**); B4.1 kết quả so sánh (**mới**) | `ListingSearchFilter.cs`, `TravelArea.cs`, `WardBoundaries.cs`, `PriceGrid.cs`, `mapboxNearby.ts` |
| 4.2 Tìm kiếm bằng ngôn ngữ tự nhiên và trợ lý giọng nói KiGi *(Trụ cột 1)* | Pipeline: LLM → JSON schema → `Validate()` → bộ lọc → truy vấn CSDL (AI không sinh dữ liệu tin đăng); chuỗi mô hình dự phòng; KiGi: token tạm khoá cấu hình, audio PCM 16/24 kHz trực tiếp trình duyệt ↔ Gemini, chạm để nói + VAD, function calling tái dùng pipeline gõ, tính "còn thiếu" và "nới điều kiện" bằng mã. **Thực nghiệm:** bộ 43 câu, so 3 mô hình, trước/sau khi sửa (khớp hoàn toàn, precision, recall, độ trễ p50/p95). | H4.2 pipeline (từ md Hình 2.11/2.14); B4.2 kết quả 43 câu | `Services/Assistant/*`, `Services/Voice/*`, `lib/voice/*`, `kgs-api/eval/assistant/results*.md` |
| 4.3 Ghép đôi cung – cầu hai chiều và sàng lọc nhu cầu *(Trụ cột 2)* | Nhu cầu là bộ lọc đã lưu + ẩn danh; khớp bằng chính bộ lọc tìm kiếm (4.1); giới hạn 300 nhu cầu/lần, 30 lời mời/ngày, hết hạn 14 ngày; sàng lọc spam bằng luật (`DemandScreening`, `DemandPulse`); lộ danh tính khi người tìm nhận lời; báo tin mới định kỳ. Đánh giá: kiểm thử đơn vị các luật (số test). | (tham chiếu H3.8, H2.12) | `MatchmakingService`, `SavedSearchService`, `Domain/Rules/Demand*` |
| 4.4 Mô hình định giá bất động sản tự động (AVM) *(Hỗ trợ quyết định; một phần mục tiêu 3b)* | 4.4.1 Bài toán và phạm vi (chỉ mua bán; giá rao). 4.4.2 Dữ liệu: nguồn `tinixai/vietnam-real-estates`, 3 shard ≈ 1,05 triệu dòng, 06–09/2025. 4.4.3 Tiền xử lý: chuẩn hoá địa danh hành chính, làm sạch, khử trùng → 637.598 tin. 4.4.4 Đặc trưng (15; 5 hạng mục). 4.4.5 Chia tập theo thời gian (test 15% mới nhất; valid 10% cuối phần huấn luyện). 4.4.6 Ba mô hình nền. 4.4.7 LightGBM (log giá, siêu tham số, early stopping, không điền khuyết). 4.4.8 Kết quả và so sánh (MdAPE, PPE10, PPE20, RMSLE, MAE, median AE). 4.4.9 Mức đóng góp đặc trưng. 4.4.10 Khoảng dự đoán bằng split conformal theo mức tin cậy (độ phủ trước/sau). 4.4.11 Phân tích sai số và luật độ tin cậy. 4.4.12 Tích hợp: dịch vụ riêng, circuit breaker, gợi ý giá khi đăng tin (`PriceSuggestion.tsx`), so sánh giá (`so-sanh.tsx`). 4.4.13 Hạn chế (giá rao ≠ giá giao dịch; 4 tháng; best_iteration chạm trần 3.000). | B4.3 so sánh mô hình; B4.4 hiệu chỉnh khoảng; H4.3 pipeline AVM (**mới**); H4.4–H4.x biểu đồ notebook 01 | `avm.report.json` (**nguồn số chính**); notebook 01 (biểu đồ, ghi rõ lần chạy Colab và độ lệch); `training/*.py`, `app/predict.py` |
| 4.5 Chỉ số giá theo phương pháp hedonic *(Hỗ trợ quyết định)* | Hạn chế của trung vị giá/m² thô; thay đổi cơ cấu (bằng chứng tương quan 0,81 trong notebook); hồi quy Ridge time-dummy trên ma trận thưa (biến kiểm soát + cờ thiếu + biến giả tuần); chuẩn hoá tuần gốc = 100; chọn tuần đủ mẫu (17/19); chỉ số 20 quận; so hedonic vs thô; dự báo ngắn hạn 3 phương pháp và kiểm tra lùi, cờ `reliable`; giới hạn dữ liệu 19 tuần. Tích hợp: trang `chi-so-gia`. | H4.x biểu đồ notebook 02; B4.5 | notebook 02 (**ghi rõ là kết quả lần chạy đã lưu**), `training/build_index.py`, `app/price_index.py`, `models/price_index.json` |
| 4.6 Trực quan hoá toà nhà và căn/phòng 3D *(Hỗ trợ quyết định, minh bạch)* | Dữ liệu chủ nhà khai (footprint, tầng, căn); chiếu phẳng cục bộ; xoay theo trục dài; chia hai dãy căn; cắt Sutherland–Hodgman; `fill-extrusion` theo tầng, tô trạng thái căn; mô phỏng nắng. Không dùng tệp mô hình 3D — lý do. | H4.x ảnh kết quả 3D | `buildingGeometry.ts`, `BuildingScene.tsx`, `BuildingModelService.cs` |
| 4.7 Cơ chế bảo đảm chất lượng và minh bạch thông tin *(mục tiêu 3b — mức đáp ứng một phần)* | Kiểm duyệt 100% tin (thời gian thực), nhật ký kiểm duyệt; báo vi phạm và `ReportOutcomes`; nhãn chính chủ/môi giới; minh bạch tổng chi phí (`ListingTerms`); cảnh báo giá lệch khoảng AVM; nêu rõ phần chưa làm (phát hiện bất thường bằng ML, điểm tin cậy tổng hợp). | — | `AdminListingsController`, `ListingReportService`, `PriceSuggestion.tsx` |
| 4.8 Tiểu kết | | | |

### CHƯƠNG 5. XÂY DỰNG VÀ TRIỂN KHAI HỆ THỐNG

**Vai trò:** chứng minh thiết kế đã thành mã chạy được và đã vận hành.

| Mục | Nội dung | Hình/bảng | Nguồn |
|---|---|---|---|
| 5.1 Môi trường và công cụ phát triển | Phần cứng/OS, IDE, phiên bản SDK, công cụ (bảng). | B5.1 | |
| 5.2 Tổ chức mã nguồn và quy trình phát triển | Cấu trúc 3 dự án; quy trình nhánh tính năng → Pull Request → CI; tài liệu thiết kế trước khi làm (`docs/superpowers/specs`). | H5.1 cây thư mục rút gọn | repo, lịch sử PR |
| 5.3 Kết quả xây dựng các phân hệ | Ảnh giao diện **chọn lọc** theo hai trụ cột và hỗ trợ quyết định (~10–14 ảnh), mỗi ảnh gắn FR tương ứng. | H5.2–H5.x | **mới** — chụp màn hình |
| 5.4 Đóng gói và tích hợp liên tục | 3 Dockerfile (multi-stage, user không phải root, healthcheck); docker-compose; pipeline CI (build, test, kiểm Terraform, dựng thử ảnh web). | H5.x pipeline CI/CD (**mới**) | `Dockerfile`s, `ci.yml`, `deploy.yml` |
| 5.5 Mã hạ tầng và quy trình triển khai lên AWS | Hạ tầng bằng mã (Terraform bootstrap/app, lý do tách hai phần); kịch bản khởi động máy (`user-data`, `start.sh`); triển khai liên tục bằng instance refresh; cơ chế quay lui; kiểm tra mã hạ tầng (`terraform fmt/validate` trong CI). Viết theo giọng mô tả thiết kế và quy trình; **không ghi trạng thái vận hành, không ngụ ý đã chạy trên AWS** (QĐ-3, mục 12). | H5.x luồng triển khai (**mới**) | `deploy/`, `.github/workflows/deploy.yml` (PR #81) |
| 5.6 Tiểu kết | | | |

### CHƯƠNG 6. KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG

**Vai trò:** kết quả đo được của hệ thống tích hợp; truy vết yêu cầu → kết quả.

| Mục | Nội dung | Hình/bảng | Nguồn |
|---|---|---|---|
| 6.1 Mục tiêu, phạm vi, phương pháp, môi trường | Các mức kiểm thử; kỹ thuật (hộp đen theo UC, kiểm thử đơn vị hàm thuần). | — | |
| 6.2 Kiểm thử tự động | Số test và kết quả chạy thật (có ngày): backend xUnit, frontend Vitest, ML pytest; CI. | B6.1 | **thu thập** — chạy lại, lưu log |
| 6.3 Kiểm thử chức năng theo ca sử dụng | Bảng test case cho các UC trọng tâm (đầu vào – mong đợi – thực tế – đạt). | B6.2 | **thu thập** — thực hiện thật |
| 6.4 Đánh giá yêu cầu phi chức năng | Chỉ những NFR có số đo: thời gian phản hồi tìm kiếm, dùng chỉ mục, giới hạn tốc độ, khả năng chịu lỗi (ML down, mất một máy trên AWS), bảo mật. | B6.3 | **thu thập** |
| 6.5 Tổng hợp kết quả các giải pháp trọng tâm | Bảng tóm tắt, tham chiếu 4.1–4.6 (không lặp số liệu chi tiết). | B6.4 | Ch4 |
| 6.6 Ma trận truy vết và mức độ hoàn thành | FR/UC → thành phần thiết kế → mã → test → trạng thái; đối chiếu mục tiêu đề cương. | B6.5 | drawio: *Bảng 2.x* (mở rộng) |
| 6.7 Tiểu kết | | | |

### 4.7. PHỤ LỤC

- **Phụ lục A** — Đặc tả các ca sử dụng còn lại.
- **Phụ lục B** — Sơ đồ tuần tự và sơ đồ lớp thiết kế bổ sung (drawio *2.15a–f*, *2.19b–e*).
- **Phụ lục C** — Từ điển dữ liệu (drawio *Bảng 2.y2–2.y5*).
- **Phụ lục D** — Bộ 43 câu đánh giá trợ lý AI (rút gọn) và cách chạy lại.
- **Phụ lục E** — Hướng dẫn cài đặt và triển khai (rút từ `deploy/README.md`, không có bí mật).

---

## 5. KẾT LUẬN VÀ KIẾN NGHỊ (độc lập)

1. **Kết quả đạt được** — đối chiếu từng mục tiêu đề cương: đạt / đạt một phần / điều chỉnh (dùng bảng ở mục 6).
2. **Đóng góp chính** — một định nghĩa "khớp" xuyên suốt; AI không sinh dữ liệu tin đăng; AVM có khoảng
   dự đoán được hiệu chỉnh; ghép đôi hai chiều; kiến trúc triển khai HA.
3. **Hạn chế** — trung thực (giá rao; định giá chỉ mua bán; best_iteration chạm trần; tìm kiếm ngữ nghĩa
   chưa có; điểm tin cậy tin đăng bằng ML chưa có; realtime nhiều máy chưa có backplane; RDS Single-AZ
   ngày thường).
4. **Hướng phát triển và kiến nghị** — kho dữ liệu nhiều tầng; phát hiện tin bất thường/trùng và điểm tin
   cậy; tìm kiếm vector; định giá thuê; ứng dụng di động; các phân hệ đã loại khỏi phạm vi.

---

## 6. Ánh xạ mục tiêu đề cương → báo cáo

| Mục tiêu đề cương | Mức đáp ứng | Vị trí trong báo cáo |
|---|---|---|
| 1. Hạ tầng thu thập – xử lý – tổ chức dữ liệu | Một phần (pipeline dữ liệu phục vụ ML; chưa có kho dữ liệu nhiều tầng) | 4.4.2–4.4.3, 4.5; Kết luận |
| 2. Tìm kiếm theo yếu tố không gian nâng cao, so với tìm theo khoảng cách | Đạt (cần thực nghiệm so sánh ở 4.1) | 4.1 |
| 3a. Định giá tham khảo | Đạt (mảng mua bán) | 4.4 |
| 3b. Độ tin cậy thông tin tin đăng | Một phần, không dùng ML | 4.7; Kết luận |
| Phân hệ Đối tác & Giao dịch, Tài chính, Vận hành | Điều chỉnh — loại khỏi phạm vi | Mở đầu (phạm vi), Kết luận |
| Sản phẩm có khả năng vận hành thực tế | Kiến trúc triển khai + mã hạ tầng (phần vận hành: mục 12, nội bộ) | 3.8, 5.5 |

---

## 7. Quy ước trình bày (QĐ-4)

**Do người dùng quy định:** phông Times New Roman; thân bài cỡ 13; giãn dòng 1,3–1,5 → **chọn 1,5 lines**
[ĐX, đổi được]; căn đều hai bên (Justify); thụt đầu dòng 1,27 cm; khoảng cách đoạn Before 0 pt / After 6 pt.

**Đề xuất cho phần còn lại [ĐX]:**
- Khổ A4; lề trên 2 cm, dưới 2 cm, trái 3 cm, phải 2 cm; số trang giữa chân trang; phần trước Mở đầu
  đánh số La Mã thường (i, ii, …), từ Mở đầu đánh số Ả Rập.
- Đề mục: **CHƯƠNG N. TÊN CHƯƠNG** — cỡ 14, in đậm, in hoa, căn giữa, bắt đầu trang mới; cấp 2 (1.1) — cỡ
  13, đậm; cấp 3 (1.1.1) — cỡ 13, đậm nghiêng; cấp 4 — cỡ 13, nghiêng, không đánh số. Không thụt đầu dòng
  ở đề mục. Tối đa 3 cấp đánh số.
- **Hình:** căn giữa, rộng tối đa 16 cm (bằng vùng chữ), sơ đồ xuất từ draw.io dạng PNG ≥ 200 dpi hoặc
  SVG; chú thích **dưới** hình, căn giữa, cỡ 12: "**Hình 2.1.** Sơ đồ ca sử dụng tổng quát của BigFortune";
  nguồn (nếu không tự vẽ) ghi dưới chú thích, cỡ 11 nghiêng.
- **Bảng:** chú thích **trên** bảng, căn giữa, cỡ 12: "**Bảng 4.3.** So sánh độ chính xác các mô hình định
  giá"; nội dung bảng cỡ 12 (bảng nhiều cột cho phép 11), giãn dòng 1,0, không thụt đầu dòng; hàng tiêu
  đề in đậm, nền xám nhạt, lặp lại khi bảng sang trang; số căn phải, chữ căn trái; độ rộng bảng = vùng chữ.
- **Đánh số hình/bảng theo chương** (Hình C.N, Bảng C.N); phụ lục dùng chữ cái (Hình A.1, Bảng C.2).
  Mọi hình/bảng phải được nhắc trong văn bản **trước** khi xuất hiện.
- **Đoạn mã:** Consolas cỡ 10–11, giãn dòng 1,0, khung nền xám nhạt, tối đa ~25 dòng; chú thích "**Đoạn mã
  4.1.** …" dưới khung; luôn ghi đường dẫn tệp nguồn.
- **Công thức:** căn giữa, đánh số (C.N) căn phải.
- **Trích dẫn:** chuẩn **IEEE** (số trong ngoặc vuông [1], danh mục theo thứ tự xuất hiện) — thông dụng
  với ngành CNTT; nguồn web ghi ngày truy cập. [CXN với GVHD.]
- **Thuật ngữ:** tiếng Việt trước, tiếng Anh trong ngoặc ở lần đầu, ví dụ "ca sử dụng (use case)"; viết tắt
  giải thích ở lần đầu và đưa vào Danh mục thuật ngữ viết tắt.

---

## 8. Sơ đồ — danh sách hành động (thực hiện ở Giai đoạn 3, trên bản v5)

| Loại | Việc | Lý do |
|---|---|---|
| Sửa tất cả | Đổi tên hệ thống KGS → BigFortune trong nhãn, tiêu đề, khung hệ thống | Tên sản phẩm chính thức |
| Sửa | *Hình 2.19c*: thay `MarketplaceEngagementController` bằng `SavedListingsController`, `InquiriesController`, `PropertyInquiryController` | Lớp không tồn tại [TT] |
| Thay | *Hình 2.23*: bỏ kiến trúc CloudFront; dùng sơ đồ AWS mới + vẽ UML deployment | Kiến trúc cũ đã bỏ [TT] |
| Kiểm | *Hình 2.16*: có khối Mapbox (Isochrone, Tilequery, Directions) chưa | Thành phần tích hợp thật |
| Kiểm | *Hình 2.20*: số bảng so với 22 bảng trong snapshot (gồm `DataProtectionKeys` mới nếu PR #81 được merge) | Đồng bộ CSDL |
| Kiểm | *Hình 2.21*: so với 32 route | Đồng bộ giao diện |
| Vẽ mới | Luồng "một bộ lọc – năm nơi dùng" (4.1); pipeline AVM (4.4); pipeline CI/CD (5.4); UML deployment (3.8) | Mục đích nêu ở từng mục |
| Đánh số lại | Theo chương mới (bảng ánh xạ ở tài liệu brainstorm mục F) và cập nhật tham chiếu chéo | Sau khi đề cương được duyệt |

---

## 9. Minh chứng cần thu thập (đầu vào Giai đoạn 3)

1. Triển khai AWS và minh chứng vận hành (QĐ-3) — **có xác nhận chi phí trước khi `terraform apply`**.
2. Thực nghiệm so sánh isochrone vs bán kính + đo thời gian truy vấn/EXPLAIN (4.1, 6.4).
3. Chạy lại toàn bộ test, lưu log có ngày (6.2); làm CI trên nhánh chính chuyển xanh.
4. Thực hiện kiểm thử chức năng theo UC (6.3).
5. Ảnh chụp giao diện chọn lọc (5.3) và ảnh 3D (4.6).
6. Xuất biểu đồ từ notebook (4.4, 4.5), ghi nguồn lần chạy.
7. Khảo sát tính năng các nền tảng hiện có, ghi ngày truy cập (1.2).
8. Danh mục tài liệu tham khảo có thể xác minh (PostGIS, LightGBM, conformal prediction, hedonic index,
   UML/OOAD, kiến trúc phần mềm, tài liệu chính thức các dịch vụ).

---

## 10. Quy ước làm việc (quyết định của người soạn đề cương, sau vòng đọc thử)

- **Dạng sản phẩm:** viết bản thảo **Markdown từng chương** trong `docs/bao-cao/` (mỗi chương một tệp) để
  duyệt và sửa nhanh; ở Giai đoạn 5 dựng tệp `.docx` hoàn chỉnh bằng script (python-docx) theo đúng quy ước
  mục 7, bìa theo mẫu BM09; mục lục và danh mục hình/bảng dùng trường tự động của Word. Hình draw.io xuất
  PNG ≥ 200 dpi vào `docs/bao-cao/hinh/`.
- **Nhánh nguồn của mọi số liệu và trích mã:** `final_bctn_bigfortune` (sau khi PR #81 được merge vào nhánh
  này). **Không đụng `main`** (đang phục vụ bản demo thực tập). "CI xanh" ở mục 9.3 nghĩa là CI xanh trên
  `final_bctn_bigfortune`.
- **Dữ liệu cho thực nghiệm 4.1 và số đo 6.4:** CSDL phát triển chỉ có 169 tin (64 đã duyệt, dữ liệu mẫu)
  [TT, 03/12/2026] — không đủ để đo chỉ mục và độ trễ. Dùng bộ dữ liệu mô phỏng sinh bởi
  `SeedCorpusController` (khu trọ nhiều phòng) ở quy mô vài chục nghìn tin, **ghi rõ là dữ liệu mô phỏng**
  trong báo cáo; so sánh isochrone/bán kính trình bày bằng các tình huống cụ thể (cùng điểm gốc, cùng thời
  gian/khoảng cách) với số tin trả về và tin bị bỏ sót/thừa.
- **Phân công Giai đoạn 3:** người soạn tự làm — chạy test và lưu log, sinh dữ liệu mô phỏng và đo, chụp giao
  diện qua trình duyệt nội bộ, xuất biểu đồ từ notebook đã lưu, khảo sát trang web các nền tảng (ghi ngày
  truy cập), sửa sơ đồ trên bản v5, viết Terraform/triển khai **đến bước trước `apply`**. Người dùng —
  xác nhận chi phí và cho phép `terraform apply`, thao tác cần tài khoản (DNS ở PA Việt Nam, GitHub
  secrets), kiểm thử chức năng thủ công nếu muốn tự thực hiện, hỏi GVHD các điểm [CXN].
- **AWS:** theo QĐ-3 sửa đổi, Giai đoạn 3 không triển khai; 5.5 viết ngay ở mức kiến trúc + mã hạ tầng +
  quy trình.

## 11. Phần để người viết tự quyết

Cách diễn đạt, thứ tự đoạn trong một mục, chọn đoạn mã minh hoạ, chọn ảnh giao diện cụ thể, độ dài từng
tiểu mục trong khung dung lượng ở mục 2 — miễn tuân thủ nguyên tắc ở mục 0 và quy ước ở mục 7.

---

## 12. Ghi chú nội bộ — KHÔNG đưa vào báo cáo

| Hạng mục | Trạng thái (03/12/2026) | Việc khi bổ sung ở phiên bản sau |
|---|---|---|
| Triển khai AWS | Chưa vận hành. Mã hạ tầng ở PR #81 (chưa merge), mới `terraform validate`; CloudFront bị AWS từ chối; ALB chỉ tạo thử rồi xoá | Merge PR #81 → bootstrap → NS ở PA Việt Nam → bí mật → ảnh → `terraform apply` (xác nhận chi phí) → minh chứng: URL, ALB/ASG, log instance refresh, thử tắt một máy, Multi-AZ → bổ sung 5.5 và 6.4 |
| Data Engineering | Bỏ khỏi phiên bản này (QĐ-5); spec cũ `market-intel` ở nhánh `feat/quan-sat-thi-truong` | **Làm sau khi hoàn thành báo cáo**; brainstorming riêng trước khi làm; khi xong cập nhật mục tiêu 1 (mục 6) |
