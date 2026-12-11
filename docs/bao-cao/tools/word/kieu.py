"""Khổ giấy, kiểu đoạn và đánh số trang theo quy định của trường (quy-dinh-truong.md, mục 2 đến 5)."""
from __future__ import annotations

from docx import Document
from docx.enum.section import WD_ORIENT, WD_SECTION
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.text import WD_ALIGN_PARAGRAPH as CAN
from docx.enum.text import WD_TAB_ALIGNMENT, WD_TAB_LEADER
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Emu, Pt, RGBColor

TNR, CONSOLAS = "Times New Roman", "Consolas"
RONG_CHU, CAO_HINH = Cm(15.5), Cm(22.5)
RONG_CHU_NGANG, CAO_HINH_NGANG = Cm(24.2), Cm(14)

# tên: (cỡ, đậm, nghiêng, căn, trước pt, sau pt, giãn dòng, thụt đầu dòng cm, dính đoạn sau)
_KIEU = {
    "Heading 1": (14, True, False, CAN.CENTER, 0, 12, 1.2, 0, True),
    "Heading 2": (13, True, False, CAN.LEFT, 12, 6, 1.2, 0, True),
    "Heading 3": (13, True, False, CAN.LEFT, 6, 6, 1.2, 0, True),
    "Heading 4": (13, False, True, CAN.LEFT, 6, 6, 1.2, 0, True),
    "PhanDau": (14, True, False, CAN.CENTER, 0, 12, 1.2, 0, True),
    "TenPhuLuc": (14, True, False, CAN.CENTER, 0, 12, 1.2, 0, True),
    "DeMucPL": (13, True, False, CAN.LEFT, 6, 6, 1.2, 0, True),
    "DoanMa": (10, False, False, CAN.LEFT, 0, 0, 1.0, 0, False),
    "TenMa": (12, True, False, CAN.CENTER, 3, 12, 1.0, 0, False),
    "TenBang": (12, True, False, CAN.LEFT, 12, 4, 1.0, 0, True),
    "TenBangPL": (12, True, False, CAN.LEFT, 12, 4, 1.0, 0, True),
    "OBang": (12, False, False, CAN.LEFT, 2, 2, 1.0, 0, False),
    "SauBang": (6, False, False, CAN.LEFT, 0, 0, 1.0, 0, False),
    "NguonBang": (10, False, True, CAN.LEFT, 4, 8, 1.0, 0, False),
    "Hinh": (12, False, False, CAN.CENTER, 8, 0, 1.0, 0, True),
    "TenHinh": (12, True, False, CAN.CENTER, 4, 10, 1.0, 0, False),
    "TenHinhPL": (12, True, False, CAN.CENTER, 4, 10, 1.0, 0, False),
    "CongThuc": (13, False, False, CAN.LEFT, 6, 6, 1.2, 0, False),
    "GachDau": (13, False, False, CAN.JUSTIFY, 3, 3, 1.2, None, False),
    "SoDau": (13, False, False, CAN.JUSTIFY, 3, 3, 1.2, None, False),
    "TaiLieu": (12, False, False, CAN.LEFT, 3, 3, 1.2, None, False),
    "ChuChanTrang": (10, False, False, CAN.JUSTIFY, 0, 0, 1.0, 0, False),
    "SoTrang": (13, False, False, CAN.CENTER, 0, 0, 1.0, 0, False),
}
KIEU_DUNG = ["Normal", *_KIEU]


def _dat_phong(style, phong: str) -> None:
    rpr = style.element.get_or_add_rPr()
    cu = rpr.find(qn("w:rFonts"))
    if cu is not None:
        rpr.remove(cu)
    style.font.name = phong
    f = rpr.find(qn("w:rFonts"))
    for a in ("ascii", "hAnsi", "cs", "eastAsia"):
        f.set(qn(f"w:{a}"), phong)


def _dat_co(style, co: float) -> None:
    style.font.size = Pt(co)
    rpr = style.element.get_or_add_rPr()
    cs = rpr.find(qn("w:szCs"))
    if cs is None:
        cs = OxmlElement("w:szCs")
        rpr.find(qn("w:sz")).addnext(cs)
    cs.set(qn("w:val"), str(int(co * 2)))


def _lay_kieu(d, ten: str, san_co: bool = False):
    if ten in d.styles:
        return d.styles[ten]
    return d.styles.add_style(ten, WD_STYLE_TYPE.PARAGRAPH, builtin=san_co)


def tao_tai_lieu():
    d = Document()
    n = d.styles["Normal"]
    _dat_phong(n, TNR)
    _dat_co(n, 13)
    p = n.paragraph_format
    p.alignment, p.line_spacing = CAN.JUSTIFY, 1.2
    p.space_before = p.space_after = Pt(6)
    p.first_line_indent = Cm(1.27)
    p.widow_control = True
    lang = OxmlElement("w:lang")
    lang.set(qn("w:val"), "vi-VN")
    n.element.rPr.append(lang)
    for ten, (co, dam, nghieng, can, truoc, sau, gian, thut, dinh) in _KIEU.items():
        s = _lay_kieu(d, ten)
        s.base_style = n
        _dat_phong(s, CONSOLAS if ten == "DoanMa" else TNR)
        _dat_co(s, co)
        s.font.bold, s.font.italic = dam, nghieng
        s.font.color.rgb = RGBColor(0, 0, 0)
        p = s.paragraph_format
        p.alignment, p.space_before, p.space_after, p.line_spacing = can, Pt(truoc), Pt(sau), gian
        p.keep_with_next = dinh
        p.first_line_indent = Cm(thut) if thut is not None else None
    for ten in ("Heading 1", "PhanDau", "TenPhuLuc"):
        d.styles[ten].paragraph_format.page_break_before = True
    for ten, cap in (("TenPhuLuc", 4), ("DeMucPL", 5)):   # cấp 4 vào mục lục, cấp 5 chỉ để dò trong Word
        o = OxmlElement("w:outlineLvl")
        o.set(qn("w:val"), str(cap - 1))
        d.styles[ten].element.pPr.append(o)
    tl = d.styles["TaiLieu"].paragraph_format
    tl.left_indent, tl.first_line_indent = Cm(1.27), Cm(-1.27)
    ct = d.styles["CongThuc"].paragraph_format
    ct.left_indent = Cm(2)
    ct.tab_stops.add_tab_stop(RONG_CHU, WD_TAB_ALIGNMENT.RIGHT)
    for cap, trai in ((1, 0), (2, 0.5), (3, 1.0), (4, 0)):
        _kieu_danh_muc(d, f"toc {cap}", trai, dam=cap in (1, 4))
    _kieu_danh_muc(d, "table of figures", 0, dam=False)
    _dat_section(d.sections[0], None, None, False, False)
    return d


def _kieu_danh_muc(d, ten: str, trai: float, dam: bool) -> None:
    s = _lay_kieu(d, ten, san_co=True)
    s.base_style = d.styles["Normal"]
    _dat_phong(s, TNR)
    _dat_co(s, 13)
    s.font.bold = dam
    p = s.paragraph_format
    p.alignment, p.line_spacing = CAN.LEFT, 1.2
    p.space_before = p.space_after = Pt(2)
    p.left_indent, p.right_indent, p.first_line_indent = Cm(trai), Cm(1), Cm(0)
    p.tab_stops.add_tab_stop(RONG_CHU, WD_TAB_ALIGNMENT.RIGHT, WD_TAB_LEADER.DOTS)


def truong(p, ma: str, hien: str = "") -> None:
    """Chèn một trường Word (PAGE, TOC…) vào đoạn p."""
    def ky(loai):
        f = OxmlElement("w:fldChar")
        f.set(qn("w:fldCharType"), loai)
        p.add_run()._r.append(f)

    ky("begin")
    t = OxmlElement("w:instrText")
    t.set(qn("xml:space"), "preserve")
    t.text = f" {ma} "
    p.add_run()._r.append(t)
    ky("separate")
    p.add_run(hien)
    ky("end")


def _dat_section(s, loai_so, bat_dau, ngang, le_bia) -> None:
    s.orientation = WD_ORIENT.LANDSCAPE if ngang else WD_ORIENT.PORTRAIT
    s.page_width, s.page_height = (Cm(29.7), Cm(21)) if ngang else (Cm(21), Cm(29.7))
    if ngang:   # xoay trang thì cạnh trên là cạnh đóng gáy, nên lề trên mới là lề 3,5 cm
        s.top_margin, s.bottom_margin, s.left_margin, s.right_margin = Cm(3.5), Cm(2), Cm(2.75), Cm(2.75)
    else:
        s.top_margin = s.bottom_margin = s.right_margin = Cm(2)
        s.left_margin = Cm(3) if le_bia else Cm(3.5)
    s.header_distance = s.footer_distance = Cm(1)
    s.gutter = Emu(0)
    cu = s._sectPr.find(qn("w:pgNumType"))
    if cu is not None:
        s._sectPr.remove(cu)
    if loai_so:
        pg = OxmlElement("w:pgNumType")
        pg.set(qn("w:fmt"), loai_so)
        if bat_dau is not None:
            pg.set(qn("w:start"), str(bat_dau))
        s._sectPr.find(qn("w:pgMar")).addnext(pg)
    s.footer.is_linked_to_previous = False
    s.header.is_linked_to_previous = False
    p = s.footer.paragraphs[0]
    for con in list(p._p):
        p._p.remove(con)
    p.style = "SoTrang"
    if loai_so:
        truong(p, "PAGE", "1")


def _trong(d) -> bool:
    return all(x.tag == qn("w:sectPr") for x in d.element.body)


def them_section(d, *, loai_so: str | None, bat_dau: int | None, ngang: bool = False, le_bia: bool = False):
    """Mở vùng trang mới. loai_so None: không in số trang; bat_dau None: đánh tiếp số của vùng trước."""
    s = d.sections[-1] if _trong(d) else d.add_section(WD_SECTION.NEW_PAGE)
    _dat_section(s, loai_so, bat_dau, ngang, le_bia)
    return s


def loai_so_hien_tai(d) -> str | None:
    pg = d.sections[-1]._sectPr.find(qn("w:pgNumType"))
    return None if pg is None else pg.get(qn("w:fmt"))
