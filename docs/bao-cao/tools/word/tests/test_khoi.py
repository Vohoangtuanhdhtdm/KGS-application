import io
import re
import zipfile

import pytest
from docx.oxml.ns import qn
from PIL import Image

import khoi
from doc_md import LoiCuPhap, doc_chuoi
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
