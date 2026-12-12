import io
import re
import zipfile

import pytest
from docx.oxml.ns import qn
from PIL import Image

import khoi
from doc_md import LoiCuPhap, doc_chuoi, doc_tep
from khoi import them_khoi
from kieu import KIEU_DUNG, tao_tai_lieu, them_section


def dung(md, **kw):
    d = tao_tai_lieu()
    them_khoi(d, doc_chuoi(md), **kw)
    return d


def xml(d, phan="word/document.xml"):
    b = io.BytesIO()
    d.save(b)
    return zipfile.ZipFile(b).read(phan).decode("utf-8")


def phong(d, ten):
    f = d.styles[ten].element.rPr.find(qn("w:rFonts"))
    assert not [a for a in f.attrib if "Theme" in a]
    return {f.get(qn(f"w:{a}")) for a in ("ascii", "hAnsi", "cs", "eastAsia")}


def dung_hinh(tmp_path, monkeypatch, rong_px, cao_px, ten="so-do-x.png", ngang=False):
    (tmp_path / "hinh" / "in").mkdir(parents=True)
    Image.new("RGB", (rong_px, cao_px), "white").save(tmp_path / "hinh" / ten)
    if ngang:
        (tmp_path / "hinh" / "in" / "ngang.txt").write_text(ten + "\n", encoding="utf-8")
    monkeypatch.setattr(khoi, "BAO_CAO", tmp_path)
    return dung(f"Trước\n\n![x](hinh/{ten})\n\n**Hình 1.1.** Tên\n\nSau")


def test_kieu_than_bai():
    n = tao_tai_lieu().styles["Normal"]
    p = n.paragraph_format
    assert (n.font.name, n.font.size.pt, p.line_spacing, p.space_before.pt, p.space_after.pt) == (
        "Times New Roman", 13, 1.2, 6, 6)
    assert round(p.first_line_indent.cm, 2) == 1.27


def test_phong_chu_ap_dung_cho_tieng_viet():
    d = tao_tai_lieu()
    for s in KIEU_DUNG:
        assert phong(d, s) == ({"Consolas"} if s == "DoanMa" else {"Times New Roman"}), s


def test_bang_lap_tieu_de_va_khong_cat_hang():
    t = dung("| a | b |\n|---|---|\n| 1 | 2 |").tables[0]
    assert t.rows[0]._tr.trPr.find(qn("w:tblHeader")) is not None
    assert all(r._tr.trPr.find(qn("w:cantSplit")) is not None for r in t.rows)
    v = t._tbl.tblPr.find(qn("w:tblBorders"))
    assert [v.find(qn(f"w:{c}")).get(qn("w:sz")) for c in ("top", "bottom")] == ["12", "12"]


def test_do_rong_bang_bang_vung_chu():
    t = dung("| a | b |\n|---|---|\n| " + "dài " * 80 + "| 2 |").tables[0]
    rong = [int(c.get(qn("w:w"))) for c in t._tbl.tblGrid.findall(qn("w:gridCol"))]
    assert abs(sum(rong) - 15.5 / 2.54 * 1440) < 5 and min(rong) >= 1.5 / 2.54 * 1440 - 2


def test_ten_bang_dinh_voi_bang_va_hinh_dinh_voi_ten(tmp_path, monkeypatch):
    d = dung("**Bảng 1.1.** T\n\n| a |\n|---|\n| 1 |")
    assert d.paragraphs[0].style.paragraph_format.keep_with_next
    h = dung_hinh(tmp_path, monkeypatch, 400, 300)
    assert h.paragraphs[1].style.paragraph_format.keep_with_next


def test_ten_chuong_dang_truong():
    p = dung("# CHƯƠNG 1. TỔNG QUAN").paragraphs[0]
    assert (p.text, p.style.name) == ("CHƯƠNG 1: TỔNG QUAN", "Heading 1")


def test_chu_thich_theo_vung():
    md = "**Bảng A.1.** T\n\n**Hình A.1.** H"
    assert [p.style.name for p in dung(md).paragraphs] == ["TenBang", "TenHinh"]
    p = dung(md, phu_luc=True).paragraphs
    assert [x.style.name for x in p] == ["TenBangPL", "TenHinhPL"]
    assert p[0].text == "Bảng A.1. T"


def test_cong_thuc_la_omml_va_co_so():
    x = xml(dung("$$\\hat q = r_{\\lceil (n+1)(1-\\alpha) \\rceil}, \\qquad [\\,\\hat y\\, e^{-\\hat q},\\ "
                 "\\hat y\\, e^{\\hat q}\\,] \\qquad (4.1)$$"))
    assert "m:oMath" in x and "(4.1)" in x and "\\hat" not in x


def test_latex_la_thi_bao_loi():
    with pytest.raises(LoiCuPhap):
        dung("$\\khongco{x}$")


def test_hinh_khong_vuot_vung_chu(tmp_path, monkeypatch):
    i = dung_hinh(tmp_path, monkeypatch, 3605, 1924).inline_shapes[0]
    assert i.width.cm <= 15.51 and i.height.cm <= 21
    assert abs(i.width / i.height - 3605 / 1924) < 0.01


def test_hinh_ngang_nam_rieng_trong_section_ngang(tmp_path, monkeypatch):
    d = dung_hinh(tmp_path, monkeypatch, 3605, 1924, ngang=True)
    assert [s.page_width > s.page_height for s in d.sections] == [False, True, False]
    assert d.inline_shapes[0].width.cm > 20


def test_phu_luc_dua_de_muc_va_loi_dan_sang_trang_ngang_va_gom_hinh_ngang_lien_nhau(tmp_path, monkeypatch):
    (tmp_path / "hinh" / "in").mkdir(parents=True)
    for t in ("pl-a.png", "pl-b.png"):
        Image.new("RGB", (2600, 1500), "white").save(tmp_path / "hinh" / t)
    (tmp_path / "hinh" / "in" / "ngang.txt").write_text("pl-a.png pl-b.png", encoding="utf-8")
    monkeypatch.setattr(khoi, "BAO_CAO", tmp_path)
    d = tao_tai_lieu()
    them_khoi(d, doc_chuoi("Đầu\n\n### A.1. Mục\n\nDẫn a\n\n![x](hinh/pl-a.png)\n\n**Hình A.1.** Một\n\n"
                        "Dẫn b\n\n![x](hinh/pl-b.png)\n\n**Hình A.2.** Hai\n\nCuối"), phu_luc=True)
    assert [s.page_width > s.page_height for s in d.sections] == [False, True, False]
    muc = next(p for p in d.paragraphs if p.text.startswith("A.1"))
    dan_b = next(p for p in d.paragraphs if p.text == "Dẫn b")
    assert not muc.paragraph_format.page_break_before and dan_b.paragraph_format.page_break_before
    assert d.inline_shapes[0].height.cm <= 12.1   # chừa chỗ cho đề mục và lời dẫn


def test_ghi_chu_nghieng_ngay_sau_bang_la_chu_thich_bang():
    d = dung("| a |\n|---|\n| 1 |\n\n*(a) Một. (b) Hai.*\n\n*Đoạn nghiêng khác.*")
    assert [p.style.name for p in d.paragraphs if p.text] == ["NguonBang", "Normal"]


def test_hang_cuoi_di_cung_dong_nguon():
    hang = "".join(f"| {i} | x |\n" for i in range(40))
    co = dung("| a | b |\n|---|---|\n" + hang + "\n*(Nguồn: Tác giả, 2026)*").tables[0]
    khong = dung("| a | b |\n|---|---|\n" + hang + "\nĐoạn").tables[0]
    giu = lambda t, i: bool(t.rows[i].cells[0].paragraphs[0].paragraph_format.keep_with_next)
    assert giu(co, -1) and not giu(co, 5) and not giu(khong, -1)


def test_ghi_chu_bang_di_lien_dong_nguon():
    d = dung("| a | b |\n|---|---|\n| 1 | 2 |\n\n*(a) Ghi chú.*\n\n*(Nguồn: Tác giả, 2026)*")
    chu, nguon = d.paragraphs[-2], d.paragraphs[-1]
    assert chu.style.name == nguon.style.name == "NguonBang"
    assert chu.paragraph_format.keep_with_next and chu.paragraph_format.space_after == 0
    assert nguon.paragraph_format.space_before == 0 and not nguon.paragraph_format.keep_with_next


def test_ten_lop_va_ten_mien_trong_doan_van_ngat_duoc():
    t = dung("Lớp `ListingSearchFilter` và zillow.com (Groq, n.d.).").paragraphs[0].text
    assert f"Listing{khoi.ZWSP}Search{khoi.ZWSP}Filter" in t and f"zillow.{khoi.ZWSP}com" in t and "n.d." in t


def test_bang_thang_le_trai():
    t = dung("| a | b |\n|---|---|\n| 1 | 2 |").tables[0]
    ind = t._tbl.tblPr.find(qn("w:tblInd"))
    assert ind.get(qn("w:w")) == t._tbl.tblPr.find(qn("w:tblCellMar")).find(qn("w:left")).get(qn("w:w"))


def test_ten_mien_ngat_duoc_o_dau_cham_trong_bang():
    d = dung("| batdongsan.com.vn | b |\n|---|---|\n| 1.5 | 2 |\n\nXem batdongsan.com.vn.")
    assert d.tables[0].rows[0].cells[0].text == "batdongsan.​com.​vn"
    assert d.tables[0].rows[1].cells[0].text == "1.5"


def test_doi_hinh_xuong_sau_doan_ke_tiep(tmp_path, monkeypatch):
    (tmp_path / "hinh" / "in").mkdir(parents=True)
    (tmp_path / "hinh" / "in" / "doi.txt").write_text("a.png 1\n", encoding="utf-8")
    monkeypatch.setattr(khoi, "BAO_CAO", tmp_path)
    ds = khoi.doi_hinh(doc_chuoi("Dẫn\n\n![x](hinh/a.png)\n\n**Hình 1.1.** Tên\n\nMột\n\nHai\n\n![x](hinh/b.png)"))
    assert [k.loai for k in ds] == ["doan", "doan", "hinh", "chu_thich", "doan", "hinh"]


def test_so_dong_tinh_theo_tu_khong_theo_tong_be_rong():
    o = doc_chuoi("| a |\n|---|\n| Không thấy (f) |")[0].hang[0][0]
    assert khoi.so_dong(khoi._tu_o(o, 12, False), 200) == 1
    assert khoi.so_dong(khoi._tu_o(o, 12, False), 60) == 2
    # tổng bề rộng vừa hai dòng nhưng từ dài không chia được, nên phải ba dòng
    assert khoi.so_dong([(50, 3), (50, 3), (50, 3)], 80) == 3


def test_bang_khao_sat_khong_hang_nao_qua_ba_dong():
    bang = [k for k in doc_tep(khoi.BAO_CAO / "chuong-1.md") if k.loai == "bang"][0]
    cot, vua = khoi.tinh_cot(bang, 439, 12)
    assert vua and abs(sum(cot) - 439) < 1
    for h in bang.hang:
        for o, c in zip(h, cot):
            assert khoi.so_dong(khoi._tu_o(o, 12, False), c - 2 * khoi.LE_O) <= 3


def test_thieu_hinh_thi_bao_loi():
    with pytest.raises(LoiCuPhap, match="khong-co.png"):
        dung("![x](hinh/khong-co.png)")


def test_ma_dai_co_diem_ngat():
    t = dung("`kgs-api/kgs-api/Domain/Rules/ListingSearchFilter.cs`").paragraphs[0].text
    assert "​" in t and t.replace("​", "") == "kgs-api/kgs-api/Domain/Rules/ListingSearchFilter.cs"
    assert "​" not in dung("`GET /x`").paragraphs[0].text


def test_chan_trang_that():
    d = dung("kho `kgs/`[^k].\n\n[^k]: Tên `KGS` cũ.")
    assert "w:footnoteReference" in xml(d)
    assert "cũ." in xml(d, "word/footnotes.xml")
    assert len([p for p in d.paragraphs if "cũ" in p.text]) == 0


def test_chan_trang_thieu_thi_bao_loi():
    with pytest.raises(LoiCuPhap, match="k"):
        dung("kho[^k]")


def test_danh_sach_so_dem_lai_tu_dau():
    d = dung("1. a\n2. b\n\nchữ\n\n1. c")
    so = [p._p.pPr.numPr.numId.val for p in d.paragraphs if p._p.pPr is not None and p._p.pPr.numPr is not None]
    assert so[0] == so[1] != so[2]


def test_cho_trong_to_vang():
    p = dung("A [SINH VIÊN BỔ SUNG: ngày] b").paragraphs[0]
    assert [(r.text, r.font.highlight_color is not None) for r in p.runs] == [
        ("A ", False), ("[SINH VIÊN BỔ SUNG: ngày]", True), (" b", False)]


def test_section_noi_tiep_so_trang():
    d = tao_tai_lieu()
    them_section(d, loai_so="lowerRoman", bat_dau=1)
    d.add_paragraph("a")
    them_section(d, loai_so="decimal", bat_dau=1)
    d.add_paragraph("b")
    them_section(d, loai_so="decimal", bat_dau=None, ngang=True)
    pg = [s._sectPr.find(qn("w:pgNumType")) for s in d.sections]
    assert [(p.get(qn("w:fmt")), p.get(qn("w:start"))) for p in pg] == [
        ("lowerRoman", "1"), ("decimal", "1"), ("decimal", None)]
    assert all(re.search("PAGE", s.footer._element.xml) for s in d.sections)
    s = d.sections[0]
    assert [round(x.cm, 1) for x in (s.left_margin, s.right_margin, s.top_margin, s.bottom_margin)] == [3.5, 2, 2, 2]
