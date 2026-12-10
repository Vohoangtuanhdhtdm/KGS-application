# Giai đoạn 5 — Dựng báo cáo Word BigFortune Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Từ bản thảo Markdown đã duyệt, dựng một tệp Word đúng quy định trình bày của trường, có mục lục và danh mục tự động, 50–70 trang tính từ Mở đầu đến hết Tài liệu tham khảo, sơ đồ đọc được khi in.

**Architecture:** Script Python đọc Markdown thành danh sách khối, dựng `.docx` bằng python-docx với bộ kiểu (style) theo quy định trường. Microsoft Word trên máy (qua COM) cập nhật mục lục, đếm trang thật và xuất PDF. Script kiểm tra so nội dung Word với Markdown và soát ký hiệu thừa. Markdown là bản gốc cho tới khi người dùng chốt; sau đó người dùng sửa thẳng trên Word.

**Tech Stack:** Python 3.12, python-docx, PyMuPDF (xem trang PDF), Pillow, pytest, PowerShell + Word COM (Office 16), draw.io CLI.

**Spec:** `docs/superpowers/specs/2026-12-03-de-cuong-bao-cao-bigfortune-design.md` (mục "## 0A" thắng mục 7); `docs/bao-cao/quy-dinh-truong.md` (mục 2, 3, 4, 5, 7); mẫu bìa BM07 trong `Downloads/BIỂU MẪU SINH VIÊN NỘP-20261210T041359Z-1-001.zip`.

## Global Constraints

- Khổ A4 đứng; lề trái 3,5 cm, phải/trên/dưới 2 cm. Riêng bìa theo BM07: trái 3 cm, các lề khác 2 cm.
- Times New Roman 13, căn đều, giãn dòng 1,2 lines, đoạn trên 6 pt, dưới 6 pt, thụt đầu dòng 1,27 cm.
- Tên chương: cỡ 14, in hoa, đậm, giữa, sang trang mới, dạng `CHƯƠNG 1: TÊN` (quy định p10). Mức 1: 13, in hoa, đậm, trái. Mức 2: 13, đậm. Mức 3: 13, nghiêng.
- Tên bảng: 12, đậm, trái, **trên** bảng. Nội dung bảng 12; tiêu đề cột đậm; chú thích cuối bảng 10 nghiêng. Kẻ 3 đường 1,5 pt, đường phụ 1 pt. Tên hình: 12, đậm, giữa, **dưới** hình.
- Công thức: lùi 2 cm, số `(4.1)` bên phải. Tài liệu tham khảo: cỡ 12, dòng sau lùi 0,5 inch, không đánh số, tiếng Việt trước.
- Số trang cỡ 13, giữa chân trang: La Mã thường từ bìa phụ đến hết các danh mục; Ả Rập bắt đầu từ 1 ở Mở đầu đến hết TLTK; bìa ngoài và phụ lục không có số.
- 50–70 trang từ Mở đầu đến hết TLTK, đo bằng Word.
- Không đổi câu chữ, số liệu của C1–C5 trong lúc dựng. Lỗi nội dung phát hiện được thì ghi vào báo cáo task và hỏi người dùng.
- Không in: ghi chú `<!-- … -->`, mã `nguon:`, phần nằm trong dấu `KHÔNG IN`.
- Không tự viết nội dung hành chính, lời cảm ơn; giữ nguyên `[SINH VIÊN BỔ SUNG: …]`, tô vàng để dễ thấy.
- Không ngụ ý hệ thống đang chạy trên AWS và không viết "chưa vận hành thực tế".
- Không sửa sơ đồ v4, v5; không đụng `deploy/kien-truc-aws.drawio`, `deploy/.$kien-truc-aws.drawio.bkp`, `docs/chuan-bi-bao-ve.md`.
- Không bao giờ ghi đè tệp Word đã giao: mỗi lần dựng để giao là một số phiên bản mới.
- Làm trên nhánh `final_bctn_bigfortune`, commit bằng `git add <tệp>` tường minh, không push. Cuối commit: `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Review Focus

- Người dùng đang mở Word với tài liệu khác khi script chạy COM: không tài liệu nào bị đóng hay sửa.
- Tệp Word đã giao đang mở hoặc đã được sửa tay: dựng lại phải tạo phiên bản mới, không ghi đè.
- Cú pháp Markdown mà bộ đọc không biết: phải dừng và báo tệp, dòng; không được âm thầm bỏ chữ.
- Bảng dài qua trang: tiêu đề cột lặp lại, hàng không bị cắt đôi, tên bảng không nằm lại cuối trang trước.
- Đường dẫn mã dài trong đoạn căn đều: không tràn lề, không kéo giãn khoảng trắng bất thường.

## Cấu trúc tệp

| Tệp | Trách nhiệm |
|---|---|
| `docs/bao-cao/tools/word/requirements.txt` | Ghim phiên bản python-docx, PyMuPDF, Pillow, pytest |
| `docs/bao-cao/tools/word/doc_md.py` | Markdown → danh sách khối |
| `docs/bao-cao/tools/word/kieu.py` | Khổ giấy, kiểu đoạn, section, số trang |
| `docs/bao-cao/tools/word/khoi.py` | Khối → phần tử Word (đoạn, bảng, hình, công thức, mã, chú thích chân trang) |
| `docs/bao-cao/tools/word/dung_word.py` | CLI: ghép các phần theo thứ tự in |
| `docs/bao-cao/tools/word/cap_nhat.ps1` | Word COM: cập nhật trường, xuất PDF, đếm trang |
| `docs/bao-cao/tools/word/kiem_tra_word.py` | Cổng kiểm tra tệp Word và PDF |
| `docs/bao-cao/tools/word/tests/` | pytest cho các tệp trên |
| `docs/bao-cao/tools/word/tai-nguyen/logo-tdmu-1976.png` | Logo lấy từ BM07 |
| `docs/bao-cao/hinh/in/` | Bản in của sơ đồ thân bài (Task 5) |
| `docs/bao-cao/word/` | Kết quả dựng; không đưa vào git |

---

### Task 1: Bộ đọc Markdown

**Files:**
- Create: `docs/bao-cao/tools/word/requirements.txt`, `docs/bao-cao/tools/word/doc_md.py`
- Modify: `.gitignore` (thêm `docs/bao-cao/word/`, `docs/bao-cao/tools/word/.venv/`)
- Test: `docs/bao-cao/tools/word/tests/test_doc_md.py`

**Interfaces:**
- Produces: `doc_tep(path: Path) -> list[Khoi]`, `doc_chuoi(s: str) -> list[Khoi]`, `class LoiCuPhap(ValueError)` (thông điệp `tệp:dòng: …`).
- `Khoi` là dataclass `loai: str, dong: int`, cộng các trường theo `loai`: `de_muc(cap, chu)`, `doan(chu)`, `gach(chu, bac)`, `so(chu, so)`, `bang(cot, hang)`, `hinh(duong_dan)`, `chu_thich(kieu, so, chu)` với `kieu ∈ {"Bảng","Hình","Đoạn mã"}`, `nguon_bang(chu)`, `ma(ngon_ngu, dong_ma)`, `cong_thuc(latex, so)`, `chan_trang(khoa, chu)`.
- `chu` là `list[Run]`, `Run(text, dam, nghieng, ma, latex, chan)`.

- [ ] **Step 1: Tạo môi trường riêng** `docs/bao-cao/tools/word/.venv`, cài `requirements.txt`. Run: `.venv/Scripts/python -c "import docx, fitz, PIL, pytest"`. Expected: không lỗi.
- [ ] **Step 2: Viết test hỏng**

```python
def test_bo_ghi_chu_va_phan_khong_in():
    k = doc_chuoi("A <!-- nguon: X --> b.\n\n<!-- KHÔNG IN: BẮT ĐẦU (x) -->\n\nBí mật\n\n<!-- KHÔNG IN: KẾT THÚC -->\n\nCuối")
    assert ["".join(r.text for r in x.chu) for x in k] == ["A b.", "Cuối"]

def test_chu_thich_bang_hinh():
    k = doc_chuoi("**Bảng 4.3.** So sánh\n\n**Hình A.12.** Sơ đồ")
    assert [(x.kieu, x.so) for x in k] == [("Bảng", "4.3"), ("Hình", "A.12")]

def test_run_long_nhau():
    r = doc_chuoi("Một **đậm `ma_x`** và *nghiêng*")[0].chu
    assert [(x.text, x.dam, x.nghieng, x.ma) for x in r] == [
        ("Một ", False, False, False), ("đậm ", True, False, False), ("ma_x", True, False, True),
        (" và ", False, False, False), ("nghiêng", False, True, False)]

def test_o_bang_co_ky_tu_dung_trong_ma():
    b = doc_chuoi("| a | b |\n|---|---|\n| `x \\| y` | 2 |")[0]
    assert len(b.hang[0]) == 2

def test_cu_phap_la_thi_bao_loi():
    with pytest.raises(LoiCuPhap, match=":1:"):
        doc_chuoi("<div>la</div>")

@pytest.mark.parametrize("ten", TEP_BAO_CAO)   # 11 tệp in ra, theo thứ tự ở Task 3
def test_doc_duoc_moi_tep_that(ten):
    assert doc_tep(BAO_CAO / ten)
```

- [ ] **Step 3: Chạy để thấy hỏng.** Run: `.venv/Scripts/python -m pytest tests/test_doc_md.py -q`. Expected: FAIL, `No module named 'doc_md'`.
- [ ] **Step 4: Hiện thực `doc_md.py`.** Đọc theo dòng, không dùng thư viện Markdown ngoài. Mọi cấu trúc ngoài danh sách ở Interfaces ném `LoiCuPhap`.
- [ ] **Step 5: Chạy lại.** Expected: tất cả PASS.
- [ ] **Step 6: Commit** `feat(bao-cao): bộ đọc Markdown cho bản Word`.

---

### Task 2: Kiểu trình bày và các khối nội dung

**Files:**
- Create: `docs/bao-cao/tools/word/kieu.py`, `docs/bao-cao/tools/word/khoi.py`
- Test: `docs/bao-cao/tools/word/tests/test_khoi.py`

**Interfaces:**
- Consumes: `Khoi`, `Run` của Task 1.
- Produces: `tao_tai_lieu() -> Document` (đã có kiểu); `them_section(doc, *, loai_so: str | None, bat_dau: int | None, ngang: bool = False, le_bia: bool = False)` với `loai_so ∈ {"lowerRoman","decimal",None}`; `them_khoi(doc, khoi_list, *, phu_luc: bool = False)`.
- Kiểu: `Heading 1..3`, `Normal`, `DoanMa`, `TenBang`, `TenHinh`, `TenBangPL`, `TenHinhPL`, `TenPhuLuc`, `NguonBang`, `TaiLieu`, `PhanDau` (đề mục phần đầu, không vào mục lục).

- [ ] **Step 1: Viết test hỏng**

```python
def test_kieu_than_bai():
    n = tao_tai_lieu().styles["Normal"]; p = n.paragraph_format
    assert (n.font.name, n.font.size.pt, p.line_spacing, p.space_before.pt, p.space_after.pt) == ("Times New Roman", 13, 1.2, 6, 6)
    assert round(p.first_line_indent.cm, 2) == 1.27

def test_phong_chu_ap_dung_cho_tieng_viet():   # mọi kiểu đặt đủ ascii, hAnsi, cs, eastAsia
    for s in KIEU_DUNG: assert phong(s) == {"Times New Roman"} or s in ("DoanMa",)

def test_bang_lap_tieu_de_va_khong_cat_hang():
    t = dung("| a | b |\n|---|---|\n| 1 | 2 |").tables[0]
    assert co(t.rows[0], "w:tblHeader") and all(co(r, "w:cantSplit") for r in t.rows)
    assert vien(t, "top") == vien(t, "bottom") == 12        # 1,5 pt tính theo 1/8 pt

def test_ten_bang_dinh_voi_bang_va_hinh_dinh_voi_ten():
    d = dung("**Bảng 1.1.** T\n\n| a |\n|---|\n| 1 |")
    assert d.paragraphs[0].paragraph_format.keep_with_next

def test_ten_chuong_dang_truong():
    assert dung("# CHƯƠNG 1. TỔNG QUAN").paragraphs[0].text == "CHƯƠNG 1: TỔNG QUAN"

def test_cong_thuc_la_omml_va_co_so():
    x = xml(dung("$$\\hat q = r_{\\lceil (n+1)(1-\\alpha) \\rceil}, \\qquad [\\,\\hat y\\, e^{-\\hat q},\\ \\hat y\\, e^{\\hat q}\\,] \\qquad (4.1)$$"))
    assert "m:oMath" in x and "(4.1)" in x and "\\hat" not in x

def test_latex_la_thi_bao_loi():
    with pytest.raises(LoiCuPhap): dung("$\\khongco{x}$")

def test_hinh_khong_vuot_vung_chu():
    i = dung_hinh(rong_px=3605, cao_px=1924); assert i.width.cm <= 15.5 and i.height.cm <= 21

def test_ma_dai_co_diem_ngat():   # U+200B sau / . _ khi mã dài hơn 20 ký tự
    assert "\u200b" in dung("`kgs-api/kgs-api/Domain/Rules/ListingSearchFilter.cs`").paragraphs[0].text
```

- [ ] **Step 2: Chạy để thấy hỏng.** Expected: FAIL, thiếu `kieu`, `khoi`.
- [ ] **Step 3: Hiện thực `kieu.py`, `khoi.py`.**
  - Mã trong dòng: Consolas 11. Khối mã: Consolas 10, giãn dòng 1,0, nền xám nhạt, tên "Đoạn mã 4.1" dưới khối như bản Markdown.
  - Công thức: bảng tra cố định cho 6 biểu thức LaTeX có trong bản thảo (`$$…(4.1)$$`, `r_1 \le \dots \le r_n`, `|\log y - \log \hat y|`, `1-\alpha`, `t`, `100 \cdot e^{\beta_t - \beta_0}`) sang OMML; biểu thức khác ném `LoiCuPhap`.
  - Chú thích chân trang `[^kgs]`: tự thêm phần `footnotes.xml`, vì python-docx không hỗ trợ.
  - Độ rộng cột bảng: chia theo độ dài chữ, mỗi cột tối thiểu 1,5 cm, tổng bằng vùng chữ; ô toàn số căn phải.
  - Ảnh: thu về tối đa 220 dpi tại kích thước in bằng Pillow trước khi chèn. Tệp trong `hinh/in/` cùng tên được ưu tiên hơn `hinh/`.
- [ ] **Step 4: Chạy lại.** Expected: PASS.
- [ ] **Step 5: Commit** `feat(bao-cao): kiểu trình bày và khối nội dung Word`.

---

### Task 3: Ghép trọn báo cáo

**Files:**
- Create: `docs/bao-cao/tools/word/dung_word.py`, `docs/bao-cao/tools/word/tai-nguyen/logo-tdmu-1976.png`
- Modify: `docs/bao-cao/phan-dau.md` (bìa theo BM07)
- Test: `docs/bao-cao/tools/word/tests/test_dung_word.py`

**Interfaces:**
- Consumes: Task 1, Task 2.
- Produces: CLI `python dung_word.py [--nhap]`. Mặc định ghi `docs/bao-cao/word/BaoCao_BigFortune_v<N>.docx` với N = số lớn nhất đang có + 1; `--nhap` ghi `docs/bao-cao/word/nhap/nhap.docx` (được ghi đè). Hàm `dung(ra: Path) -> Path`. Bookmark `BM_PhanDau`, `BM_MoDau`, `BM_PhuLuc`, `BM_Het`.

**Thứ tự in:** `phan-dau.md` (bìa ngoài, bìa phụ, quyết định giao đề tài, theo dõi tiến độ, phiếu nhận xét và chấm, xác nhận GVHD, BM11, cam đoan, cảm ơn), `tom-tat.md`, mục lục, từ viết tắt, danh mục bảng, danh mục hình, `mo-dau.md`, `chuong-1.md` … `chuong-5.md`, `ket-luan.md`, `tham-khao.md`, `phu-luc.md`.

- [ ] **Step 1: Sửa bìa trong `phan-dau.md` cho khớp BM07.** Thứ tự: TRƯỜNG ĐẠI HỌC THỦ DẦU MỘT (16) / VIỆN CÔNG NGHỆ SỐ (16) / `***********` / logo 1976 / ĐỒ ÁN TỐT NGHIỆP (20) / ĐỀ TÀI: + tên đề tài (14) / Sinh viên thực hiện, Lớp, Khoá, Ngành, Giảng viên hướng dẫn (13 đậm) / Thành phố Hồ Chí Minh, tháng 12 năm 2026 (13 đậm). Bỏ dòng tên sinh viên ở đầu bìa và dòng Mã số sinh viên vì mẫu không có. Không in khung chữ "BM07".
- [ ] **Step 2: Viết test hỏng**

```python
def test_bon_vung_so_trang(tai_lieu):
    assert vung_so(tai_lieu) == [None, ("lowerRoman", 1), ("decimal", 1), None]   # gộp các section ngang cùng vùng

def test_muc_luc_va_danh_muc_la_truong_word(tai_lieu):
    m = ma_truong(tai_lieu)
    assert any(x.startswith('TOC \\o "1-3"') for x in m)
    assert any('"TenBang,1"' in x for x in m) and any('"TenHinh,1"' in x for x in m)

def test_du_hinh_bang_than_bai(tai_lieu):
    assert (dem(tai_lieu, "TenBang"), dem(tai_lieu, "TenHinh")) == (22, 23)

def test_khong_ghi_de_ban_da_giao(tmp_path):
    (tmp_path / "BaoCao_BigFortune_v1.docx").write_bytes(b"x")
    assert ten_moi(tmp_path).name == "BaoCao_BigFortune_v2.docx"

def test_cho_trong_to_vang(tai_lieu):
    assert all(r.font.highlight_color for r in run_chua(tai_lieu, "[SINH VIÊN BỔ SUNG"))
```

- [ ] **Step 3: Chạy để thấy hỏng.** Expected: FAIL.
- [ ] **Step 4: Hiện thực `dung_word.py`.** Mục lục `TOC \o "1-3" \h \z`, thêm tên phụ lục qua `\t "TenPhuLuc,4"` và `\n 4-4` để không in số trang của phụ lục. Danh mục bảng, hình là trường Word lấy từ kiểu `TenBang`, `TenHinh`; hai bảng liệt kê tay trong `phan-dau.md` không in. Bìa ngoài, bìa phụ dàn cả trang, địa danh ở cuối trang.
- [ ] **Step 5: Chạy lại, chạy `kiem_tra.py` cho `phan-dau.md`.** Expected: PASS, exit 0.
- [ ] **Step 6: Commit** `feat(bao-cao): ghép báo cáo Word theo thứ tự của trường`.

---

### Task 4: Cập nhật bằng Word và cổng kiểm tra

**Files:**
- Create: `docs/bao-cao/tools/word/cap_nhat.ps1`, `docs/bao-cao/tools/word/kiem_tra_word.py`
- Test: `docs/bao-cao/tools/word/tests/test_kiem_tra_word.py`

**Interfaces:**
- Consumes: bookmark của Task 3, `doc_tep` của Task 1.
- Produces: `cap_nhat.ps1 -Docx <đường dẫn tuyệt đối>` cập nhật mọi trường (hai lượt), lưu, xuất PDF cùng tên, in JSON `{"tong":…, "mo_dau":…, "phu_luc":…, "than_bai":…}` với `than_bai` = số trang từ `BM_MoDau` tới ngay trước `BM_PhuLuc`. `kiem_tra_word.py <docx> <pdf>`: mã thoát 1 nếu có lỗi.

- [ ] **Step 1: Viết test hỏng** cho `kiem_tra_word.py`, mỗi test dựng một docx nhỏ có lỗi cài sẵn:

```python
@pytest.mark.parametrize("chu", ["<!-- nguon: X -->", "**đậm**", "](hinh/a.png)", "KHÔNG IN", "$$", "[^kgs]",
                                 "Error! Bookmark not defined.", "Lỗi! Thẻ đánh dấu không được xác định."])
def test_bat_ky_hieu_thua(chu): assert "KY_HIEU" in ma_loi(docx_co(chu))

def test_bat_thieu_chu(): assert "THIEU_CHU" in ma_loi(docx_bo_mot_doan())
def test_bat_so_trang_ngoai_khoang(): assert "SO_TRANG" in ma_loi(than_bai=71) and "SO_TRANG" in ma_loi(than_bai=49)
def test_bat_phong_la(): assert "PHONG" in ma_loi(docx_phong("Calibri"))
def test_cho_trong_chi_canh_bao(): assert ma_loi(docx_co("[SINH VIÊN BỔ SUNG: x]")) == []
```

- [ ] **Step 2: Chạy để thấy hỏng.** Expected: FAIL.
- [ ] **Step 3: Hiện thực hai tệp.** `THIEU_CHU` so chuỗi từ của từng tệp Markdown (qua `doc_tep`) với chữ trong Word theo thứ tự, báo đoạn lệch đầu tiên. Danh sách chỗ trống in ra dạng cảnh báo. `cap_nhat.ps1` tạo phiên Word riêng bằng `New-Object -ComObject Word.Application`, `Visible = $false`, `DisplayAlerts = 0`, chỉ mở đúng tệp được truyền, và `Quit` đúng đối tượng đó trong `finally`; không dùng `GetActiveObject`, không `Stop-Process`.
- [ ] **Step 4: Chạy test.** Expected: PASS.
- [ ] **Step 5: Thử khi Word đang mở.** Nếu có tiến trình `WINWORD` của người dùng, ghi PID trước; sau khi chạy script, PID đó phải còn. Expected: các PID cũ còn nguyên, không còn tiến trình Word do script tạo.
- [ ] **Step 6: Chạy trọn chuỗi trên bản nháp.** Run: `dung_word.py --nhap`, `cap_nhat.ps1`, `kiem_tra_word.py`. Expected: PDF mở được, mục lục có số trang; ghi số trang thật vào báo cáo task.
- [ ] **Step 7: Commit** `feat(bao-cao): cập nhật trường và kiểm tra tệp Word`.

---

### Task 5: Bản in của sơ đồ thân bài

**Vì sao:** đo trên v5 ngày 11/12/2026, chữ 13 px trong sơ đồ thân bài chỉ còn khoảng 3 đến 6 pt khi thu vào trang A4 đứng. Ví dụ Hình 3.9 và Hình 2.1 khoảng 3,2 pt, Hình 3.1 khoảng 5,3 pt. In ra rất khó đọc. Người dùng đồng ý bước này khi duyệt kế hoạch.

**Files:**
- Create: `C:/Users/Hoang Tuan/OneDrive/Máy tính/BaoCaoTotNghiep/SoDo_BigFortune_VoHoangTuan_v6_ban-in.drawio` (sao từ v5), `docs/bao-cao/hinh/in/so-do-*.png`
- Create: `docs/bao-cao/tools/word/co_chu_so_do.py`; Test: `docs/bao-cao/tools/word/tests/test_co_chu_so_do.py`

**Interfaces:**
- Produces: `co_chu_in(co_px: float, rong_px: float, cao_px: float, ngang: bool) -> float` (pt; vùng in đứng 15,5 × 21 cm, ngang 24,2 × 14 cm; ảnh xuất tỷ lệ 2, kích thước px tính ở tỷ lệ 1). Tệp `docs/bao-cao/hinh/in/ngang.txt` liệt kê tên ảnh cần trang ngang; `khoi.py` đọc tệp này để mở và đóng section ngang.

**Phạm vi:** Hình 2.1–2.4, 3.1–3.10, 4.1, 4.2, 4.9. Ảnh giao diện, biểu đồ và sơ đồ phụ lục giữ nguyên; sơ đồ phụ lục dưới 6 pt được đưa sang trang ngang.

- [ ] **Step 1: Viết test hỏng**

```python
def test_co_chu_in():
    assert round(co_chu_in(13, 1802, 962, ngang=False), 1) == 3.2
    assert round(co_chu_in(13, 1082, 511, ngang=True), 1) == 8.2
```

- [ ] **Step 2: Chạy để thấy hỏng, hiện thực `co_chu_so_do.py`, chạy lại.** Expected: FAIL rồi PASS.
- [ ] **Step 3: Làm hai sơ đồ mẫu trong v6:** Hình 2.1 (dọc) và Hình 3.9 (ngang). Chỉ đổi cỡ chữ, kích thước ô, vị trí và cách ngắt dòng; giữ nguyên mọi nhãn, quan hệ và chiều mũi tên. Mục tiêu chữ nhỏ nhất ≥ 7 pt khi in.
- [ ] **Step 4: DỪNG, gửi người dùng hai ảnh mẫu trước/sau.** Chỉ làm tiếp khi được duyệt.
- [ ] **Step 5: Làm các sơ đồ còn lại.** Kiểm tra tự động: tập nhãn và tập cạnh (nguồn, đích) của mỗi trang trong v6 bằng đúng v5. Expected: khác biệt rỗng, trừ ngắt dòng.
- [ ] **Step 6: Xuất PNG tỷ lệ 2 bằng draw.io CLI, mở xem từng ảnh,** không còn chữ bị che hay mũi tên đè nhãn. Ghi bảng cỡ chữ in trước/sau vào báo cáo task.
- [ ] **Step 7: Dựng lại bản nháp, đo số trang.** Expected: `than_bai` ≤ 70. Nếu vượt, đưa sơ đồ lớn nhất ít được dẫn nhất ra phương án chuyển phụ lục và hỏi người dùng, không tự cắt.
- [ ] **Step 8: Commit** ảnh và công cụ: `docs(bao-cao): bản in của sơ đồ thân bài`.

---

### Task 6: Soát từng trang và giao bản v1

**Files:**
- Create: `docs/bao-cao/word/BaoCao_BigFortune_v1.docx`, `.pdf` (không vào git)
- Modify: `docs/bao-cao/README.md` (cách dựng lại, quy tắc phiên bản, việc còn lại của sinh viên)

- [ ] **Step 1: Dựng v1, cập nhật, kiểm tra.** Expected: `kiem_tra_word.py` exit 0, toàn bộ pytest PASS, `than_bai` trong 50–70.
- [ ] **Step 2: Xuất từng trang PDF thành ảnh (PyMuPDF, 90 dpi) và xem hết phần đầu, thân bài; phụ lục xem mọi trang có bảng hoặc hình.** Ghi lỗi theo số trang: đề mục nằm cuối trang, bảng tràn, hình mờ, khoảng trắng lớn, dòng giãn bất thường, số trang sai vùng.
- [ ] **Step 3: Sửa trong script hoặc kiểu,** thêm test cho lỗi thuộc về code, dựng lại bản nháp, xem lại các trang bị lỗi. Lặp đến khi sạch rồi mới dựng v1 cuối.
- [ ] **Step 4: Review độc lập.** Reviewer mới đối chiếu PDF với từng dòng của Global Constraints và `quy-dinh-truong.md`, kèm Review Focus.
- [ ] **Step 5: Đối chiếu bìa với BM07** bằng hai ảnh cạnh nhau.
- [ ] **Step 6: Commit README** `docs(bao-cao): hướng dẫn dựng bản Word`. Gửi người dùng docx, PDF, số trang thật và danh sách chỗ trống. DỪNG chờ duyệt.

**Sau khi người dùng chốt v1:** Word là bản chính, mọi sửa đổi làm trực tiếp trên Word. Không dựng lại từ Markdown nữa, trừ khi người dùng yêu cầu.
