"""Chuyển các khối của doc_md thành phần tử Word."""
from __future__ import annotations

import copy
import io
import re
from functools import lru_cache
from pathlib import Path

from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH as CAN
from docx.enum.text import WD_COLOR_INDEX
from docx.opc.constants import RELATIONSHIP_TYPE as RT
from docx.opc.packuri import PackURI
from docx.opc.part import XmlPart
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn
from docx.shared import Cm, Emu, Pt
from PIL import Image, ImageFont

from doc_md import Khoi, LoiCuPhap, Run
from kieu import CAO_HINH, CAO_HINH_NGANG, CONSOLAS, RONG_CHU, RONG_CHU_NGANG, loai_so_hien_tai, them_section, truong

BAO_CAO = Path(__file__).resolve().parents[2]
ZWSP = "\u200b"
RE_CHO_TRONG = re.compile(r"(\[SINH VIÊN BỔ SUNG[^\]]*\])")


# ---------- chữ ----------

def cho_ngat(t: str, nguong: int = 20) -> str:
    """Thêm điểm ngắt dòng vào từ dài (đường dẫn, tên hàm) để không tràn lề."""
    def tu(m):
        w = m.group(0)
        if len(w) <= nguong:
            return w
        w = re.sub(r"(?<=[/._\-=?&])(?=[^/._\-=?&\s])", ZWSP, w)
        return re.sub(r"(?<=[a-z0-9])(?=[A-Z])", ZWSP, w)
    return re.sub(r"\S+", tu, t)


RE_TEN_MIEN = re.compile(r"\b[a-z][a-z0-9-]*(?:\.[a-z][a-z0-9-]*)+\b")
NGUONG_O = 12


def _ngat(t: str, ma: bool, nguong: int) -> str:
    if nguong == NGUONG_O and not ma:   # cột bảng hẹp: tên miền xuống dòng được sau dấu chấm
        t = RE_TEN_MIEN.sub(lambda m: m[0].replace(".", "." + ZWSP), t)
    return cho_ngat(t, nguong) if ma or "/" in t or "_" in t else t


def them_run(d, p, runs: list[Run], *, co: float | None = None, dam: bool | None = None, nguong: int = 20,
             chan: dict | None = None) -> None:
    for r in runs:
        if r.chan:
            _tham_chieu_chan(d, p, r.chan, chan or {})
            continue
        if r.latex:
            p._p.append(_omath(r.text))
            continue
        for manh in RE_CHO_TRONG.split(r.text):
            if not manh:
                continue
            x = p.add_run(_ngat(manh, r.ma, nguong))
            if r.ma:
                x.font.name = CONSOLAS
                f = x._r.rPr.find(qn("w:rFonts"))
                f.set(qn("w:cs"), CONSOLAS)
                f.set(qn("w:eastAsia"), CONSOLAS)
                x.font.size = Pt((co or p.style.font.size.pt) - 2)
            elif co:
                x.font.size = Pt(co)
            if r.dam or dam:
                x.font.bold = True
            if r.nghieng:
                x.font.italic = True
            if RE_CHO_TRONG.fullmatch(manh):
                x.font.highlight_color = WD_COLOR_INDEX.YELLOW


# ---------- công thức ----------

def _m(ten, *con):
    e = OxmlElement(f"m:{ten}")
    for c in con:
        e.append(c)
    return e


def _mr(t: str, thang: bool = False):
    r = _m("r")
    if thang:
        sty = _m("sty")
        sty.set(qn("m:val"), "p")
        r.append(_m("rPr", sty))
    r.append(parse_xml(f'<w:rPr {nsdecls("w")}><w:rFonts w:ascii="Cambria Math" w:hAnsi="Cambria Math"/></w:rPr>'))
    x = _m("t")
    x.set(qn("xml:space"), "preserve")
    x.text = t
    r.append(x)
    return r


def _sub(a, b):
    return _m("sSub", _m("e", *a), _m("sub", *b))


def _sup(a, b):
    return _m("sSup", _m("e", *a), _m("sup", *b))


def _hat(t):
    ch = _m("chr")
    ch.set(qn("m:val"), "\u0302")
    return _m("acc", _m("accPr", ch), _m("e", _mr(t)))


def _log():
    return _mr("log", thang=True)


r_ = _mr
# Bảng chuyển đổi cố định: đúng các biểu thức có trong bản thảo, biểu thức lạ thì báo lỗi.
CONG_THUC = {
    r"\hat q = r_{\lceil (n+1)(1-\alpha) \rceil}, \qquad [\,\hat y\, e^{-\hat q},\ \hat y\, e^{\hat q}\,]": lambda: [
        _hat("q"), r_(" = "), _sub([r_("r")], [r_("⌈(n+1)(1−α)⌉")]), r_(",\u2003\u2003["), _hat("y"), r_("\u2009"),
        _sup([r_("e")], [r_("−"), _hat("q")]), r_(", "), _hat("y"), r_("\u2009"), _sup([r_("e")], [_hat("q")]),
        r_("]")],
    r"r_1 \le \dots \le r_n": lambda: [
        _sub([r_("r")], [r_("1")]), r_(" ≤ … ≤ "), _sub([r_("r")], [r_("n")])],
    r"|\log y - \log \hat y|": lambda: [
        r_("|"), _log(), r_("\u2009y − "), _log(), r_("\u2009"), _hat("y"), r_("|")],
    r"1-\alpha": lambda: [r_("1 − α")],
    "t": lambda: [r_("t")],
    r"100 \cdot e^{\beta_t - \beta_0}": lambda: [
        r_("100 ⋅ "), _sup([r_("e")], [_sub([r_("β")], [r_("t")]), r_(" − "), _sub([r_("β")], [r_("0")])])],
}


def _omath(latex: str):
    if latex not in CONG_THUC:
        raise LoiCuPhap(f"công thức chưa có trong bảng chuyển đổi: {latex}")
    return _m("oMath", *CONG_THUC[latex]())


# ---------- chú thích chân trang ----------

def _phan_chan_trang(d):
    for rel in d.part.rels.values():
        if rel.reltype == RT.FOOTNOTES:
            return rel.target_part
    gach = ('<w:footnote w:type="{0}" w:id="{1}"><w:p><w:pPr><w:spacing w:before="0" w:after="0"/>'
            '<w:ind w:firstLine="0"/></w:pPr><w:r><w:{0}/></w:r></w:p></w:footnote>')
    e = parse_xml(f'<w:footnotes {nsdecls("w")}>' + gach.format("separator", -1)
                  + gach.format("continuationSeparator", 0) + "</w:footnotes>")
    part = XmlPart(PackURI("/word/footnotes.xml"),
                   "application/vnd.openxmlformats-officedocument.wordprocessingml.footnotes+xml", e, d.part.package)
    d.part.relate_to(part, RT.FOOTNOTES)
    return part


def _so_mu(r, con) -> None:
    r.font.superscript = True
    r._r.append(con)


def _tham_chieu_chan(d, p, khoa: str, chan: dict) -> None:
    if khoa not in chan:
        raise LoiCuPhap(f"chú thích [^{khoa}] không có nội dung")
    part = _phan_chan_trang(d)
    so = str(len(part.element) - 1)
    ref = OxmlElement("w:footnoteReference")
    ref.set(qn("w:id"), so)
    _so_mu(p.add_run(), ref)
    tam = d.add_paragraph(style="ChuChanTrang")
    _so_mu(tam.add_run(), OxmlElement("w:footnoteRef"))
    tam.add_run(" ")
    them_run(d, tam, chan[khoa], co=10)
    f = OxmlElement("w:footnote")
    f.set(qn("w:id"), so)
    f.append(tam._p)
    part.element.append(f)


# ---------- danh sách ----------

def _so_danh_sach(d, kieu: str) -> int:
    """Tạo một danh sách mới (bullet hoặc decimal), trả về numId; danh sách số luôn đếm lại từ 1."""
    num = d.part.numbering_part.element
    ma = {"bullet": "901", "decimal": "902"}[kieu]
    if not num.xpath(f'w:abstractNum[@w:abstractNumId="{ma}"]'):
        chu = "–" if kieu == "bullet" else "%1."
        a = parse_xml(
            f'<w:abstractNum {nsdecls("w")} w:abstractNumId="{ma}"><w:multiLevelType w:val="singleLevel"/>'
            f'<w:lvl w:ilvl="0"><w:start w:val="1"/><w:numFmt w:val="{kieu}"/><w:lvlText w:val="{chu}"/>'
            '<w:lvlJc w:val="left"/><w:pPr><w:ind w:left="1080" w:hanging="360"/></w:pPr>'
            '<w:rPr><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman"/></w:rPr>'
            '</w:lvl></w:abstractNum>')
        dau = num.find(qn("w:num"))
        if dau is None:
            num.append(a)
        else:
            dau.addprevious(a)
    n = num.add_num(int(ma))
    if kieu == "decimal":
        n.add_lvlOverride(0).add_startOverride(1)
    return n.numId


def _them_muc(d, kieu: str, num_id: int, k: Khoi, chan: dict) -> None:
    p = d.add_paragraph(style=kieu)
    n = p._p.get_or_add_pPr().get_or_add_numPr()
    n.get_or_add_ilvl().val = 0
    n.get_or_add_numId().val = num_id
    them_run(d, p, k.chu, chan=chan)


# ---------- bảng ----------

LE_O = 5.0   # lề trái, phải trong ô (pt)


@lru_cache
def _phong_do(ma: bool, dam: bool):
    ten = "consola.ttf" if ma else ("timesbd.ttf" if dam else "times.ttf")
    return ImageFont.truetype(f"C:/Windows/Fonts/{ten}", 100)


def _do(t: str, co: float, ma: bool, dam: bool) -> float:
    return _phong_do(ma, dam).getlength(t) * (co - 2 if ma else co) / 100


def _do_o(runs: list[Run], co: float, dam: bool) -> tuple[float, float]:
    """(bề rộng cả ô trên một dòng, bề rộng từ dài nhất), tính bằng pt."""
    tong = tu = 0.0
    for r in runs:
        if r.latex or r.chan:
            continue
        tong += _do(r.text, co, r.ma, r.dam or dam)
        for w in re.split(rf"[\s{ZWSP}]+", _ngat(r.text, r.ma, NGUONG_O)):
            tu = max(tu, _do(w, co, r.ma, r.dam or dam))
    return tong, tu


def _tu_o(runs: list[Run], co: float, dam: bool) -> list[tuple[float, float]]:
    """Các mẩu không chia được của ô: (bề rộng, khoảng trắng đứng sau), tính bằng pt."""
    ra: list[tuple[float, float]] = []
    dinh = False   # mẩu trước chưa kết thúc bằng chỗ ngắt, mẩu sau phải đi liền
    for r in runs:
        if r.latex or r.chan:
            continue
        for w, cach in re.findall(rf"([^\s{ZWSP}]*)([\s{ZWSP}]*)", _ngat(r.text, r.ma, NGUONG_O)):
            if not w and not cach:
                continue
            rong = _do(w, co, r.ma, r.dam or dam) if w else 0.0
            trang = _do(" ", co, r.ma, r.dam or dam) if cach.strip(ZWSP) else 0.0
            if dinh and ra:
                ra[-1] = (ra[-1][0] + rong, trang)
            elif w:
                ra.append((rong, trang))
            dinh = not cach
    return ra


def so_dong(tu: list[tuple[float, float]], rong: float) -> int:
    dong, x = 1, 0.0
    for w, trang in tu:
        if x and x + w > rong:
            dong, x = dong + 1, 0.0
        x += w + trang
    return dong


def tinh_cot(b: Khoi, rong: float, co: float) -> tuple[list[float], bool]:
    """Chia bề rộng (pt) cho các cột sao cho tổng chiều cao các hàng nhỏ. Trả về (cột, có vừa không)."""
    hang = [[_do_o(o, co, True) for o in b.cot]] + [[_do_o(o, co, False) for o in h] for h in b.hang]
    n = len(b.cot)
    san = [max(max(h[j][1] for h in hang) + 2 * LE_O + 2, 1.5 / 2.54 * 72) for j in range(n)]
    if sum(san) > rong:
        k = rong / sum(san)
        return [x * k for x in san], False
    can = [max(h[j][0] for h in hang) + 2 * LE_O + 2 for j in range(n)]
    cot, con, buoc = san[:], rong - sum(san), 4.0

    def gia(c):
        return sum(sum((h[j][0] / (c[j] - 2 * LE_O)) ** 4 for j in range(n)) ** 0.25 for h in hang)

    while con > buoc:
        ung = [j for j in range(n) if cot[j] < can[j]]
        if not ung:
            break
        tot = min(ung, key=lambda j: gia(cot[:j] + [cot[j] + buoc] + cot[j + 1:]))
        cot[tot] += buoc
        con -= buoc
    tong = sum(cot)
    cot = [c + con * c / tong for c in cot]

    tu = [[_tu_o(o, co, True) for o in b.cot]] + [[_tu_o(o, co, False) for o in h] for h in b.hang]
    nho: dict = {}

    def dong_cot(j, c):
        if (j, c) not in nho:
            nho[j, c] = [so_dong(h[j], c - 2 * LE_O - 1) for h in tu]   # chừa 1 pt vì Word đo hơi khác
        return nho[j, c]

    def dong(c):   # chiều cao bảng, rồi tổng số dòng của mọi ô, rồi cách chia đều hơn
        so = list(zip(*(dong_cot(j, c[j]) for j in range(n))))
        return sum(map(max, so)), sum(map(sum, so)), gia(c)

    tot = dong(cot)
    doi = True
    while doi:   # chuyển dần bề rộng giữa hai cột chừng nào bảng còn thấp xuống
        doi = False
        for b1 in (24.0, 12.0, 6.0, 3.0):
            for i in range(n):
                for j in range(n):
                    if i == j or cot[i] - b1 < san[i]:
                        continue
                    thu = cot[:]
                    thu[i] -= b1
                    thu[j] += b1
                    moi = dong(thu)
                    if moi[:2] < tot[:2] or (moi[:2] == tot[:2] and moi[2] < tot[2] - 1e-3):
                        cot, tot, doi = thu, moi, True
    return cot, True


def _vien(ten: str, sz: int, mau: str = "000000") -> str:
    return f'<w:{ten} w:val="single" w:sz="{sz}" w:space="0" w:color="{mau}"/>'


def _them_bang(d, b: Khoi, chan: dict, co_nguon: bool = False) -> None:
    sec = d.sections[-1]
    rong = Emu(sec.page_width - sec.left_margin - sec.right_margin).pt
    for co in (12, 11, 10):
        cot, vua = tinh_cot(b, rong, co)
        if vua:
            break
    n = len(b.cot)
    t = d.add_table(rows=0, cols=n)
    t.alignment = WD_TABLE_ALIGNMENT.LEFT
    t.autofit = False
    tw = [round(c * 20) for c in cot]
    tw[-1] += round(rong * 20) - sum(tw)
    for g, w in zip(t._tbl.tblGrid.findall(qn("w:gridCol")), tw):
        g.set(qn("w:w"), str(w))
    pr = t._tbl.tblPr
    w = pr.find(qn("w:tblW"))
    w.set(qn("w:type"), "dxa")
    w.set(qn("w:w"), str(sum(tw)))
    dong = [1 + int(max(_do_o(o, co, False)[0] / (c - 2 * LE_O) for o, c in zip(h, cot))) for h in b.hang]
    phu = _vien("insideH", 8, "A6A6A6") if max(dong, default=1) > 1 else ""
    bo_cuc = pr.find(qn("w:tblLayout"))
    bo_cuc.addprevious(parse_xml(
        f'<w:tblBorders {nsdecls("w")}>{_vien("top", 12)}{_vien("bottom", 12)}{phu}</w:tblBorders>'))
    le = int(LE_O * 20)
    bo_cuc.getparent().find(qn("w:tblBorders")).addprevious(
        parse_xml(f'<w:tblInd {nsdecls("w")} w:w="{le}" w:type="dxa"/>'))
    bo_cuc.addnext(parse_xml(f'<w:tblCellMar {nsdecls("w")}><w:left w:w="{le}" w:type="dxa"/>'
                             f'<w:right w:w="{le}" w:type="dxa"/></w:tblCellMar>'))
    la_so = [bool(b.hang) and all(re.fullmatch(r"[\d.,%+\-−–/ ]*\d[\d.,%+\-−–/ ]*", "".join(r.text for r in h[j]))
                                  for h in b.hang) for j in range(n)]
    ngan = sum(dong) * co * 1.15 + len(dong) * 4 < 8 / 2.54 * 72   # bảng thấp hơn 8 cm thì giữ nguyên một trang
    tat_ca = [b.cot, *b.hang]
    for i, h in enumerate(tat_ca):
        hang = t.add_row()
        trpr = hang._tr.get_or_add_trPr()
        trpr.append(OxmlElement("w:cantSplit"))
        if i == 0:
            trpr.append(OxmlElement("w:tblHeader"))
        for j, (c, o) in enumerate(zip(hang.cells, h)):
            c.width = Emu(tw[j] * 635)
            if i == 0:
                c._tc.get_or_add_tcPr().append(parse_xml(
                    f'<w:tcBorders {nsdecls("w")}>{_vien("bottom", 12)}</w:tcBorders>'))
            p = c.paragraphs[0]
            p.style = "OBang"
            if la_so[j]:
                p.alignment = CAN.RIGHT
            if i == 0 or (co_nguon if i == len(tat_ca) - 1 else ngan):
                p.paragraph_format.keep_with_next = True
            them_run(d, p, o, co=co if co != 12 else None, dam=i == 0, nguong=NGUONG_O, chan=chan)


# ---------- hình ----------

def tim_anh(duong_dan: str, dong: int = 0) -> Path:
    goc = BAO_CAO / duong_dan
    for p in (goc.parent / "in" / goc.name, goc):
        if p.is_file():
            return p
    raise LoiCuPhap(f"dòng {dong}: không tìm thấy hình {duong_dan}")


def hinh_ngang() -> set[str]:
    f = BAO_CAO / "hinh" / "in" / "ngang.txt"
    return set(f.read_text(encoding="utf-8").split()) if f.is_file() else set()


def doi_hinh(ds: list[Khoi]) -> list[Khoi]:
    """Đưa hình (kèm chú thích) xuống sau n khối kế tiếp theo hinh/in/doi.txt, để chữ lấp trang trước hình lớn."""
    f = BAO_CAO / "hinh" / "in" / "doi.txt"
    doi = dict(x.split() for x in f.read_text(encoding="utf-8").splitlines() if x.strip()) if f.is_file() else {}
    ds = ds[:]
    i = 0
    while i < len(ds):
        n = int(doi.get(Path(ds[i].duong_dan).name, 0)) if ds[i].loai == "hinh" else 0
        if n:
            ds[i:i + 2 + n] = ds[i + 2:i + 2 + n] + ds[i:i + 2]
            i += n
        i += 1
    return ds


def _them_hinh(d, k: Khoi, ngang: bool, chua: int = 0) -> None:
    f = tim_anh(k.duong_dan, k.dong)
    so_do = f.name.startswith(("so-do", "pl-"))
    rong, cao = (RONG_CHU_NGANG, CAO_HINH_NGANG) if ngang else (RONG_CHU, CAO_HINH)
    cao -= chua
    with Image.open(f) as im:
        w, h = im.size
        ti_le = min(rong / w, cao / h, Cm(2.54) / (192 if so_do else 96))
        w_in, h_in = int(w * ti_le), int(h * ti_le)
        px = round(w_in / Cm(2.54) * (300 if so_do else 220))
        anh = im.convert("RGB")
    if px < w:
        anh = anh.resize((px, round(h * px / w)), Image.LANCZOS)
    buf = io.BytesIO()
    anh.save(buf, "PNG", optimize=True)
    buf.seek(0)
    p = d.add_paragraph(style="Hinh")
    inline = p.add_run().add_picture(buf, width=Emu(w_in), height=Emu(h_in))._inline
    inline.docPr.set("name", f.stem)


# ---------- điều phối ----------

def them_de_muc(d, k: Khoi, *, phu_luc: bool = False) -> None:
    kieu = {1: "TenPhuLuc", 2: "TenPhuLuc", 3: "DeMucPL"}[k.cap] if phu_luc else f"Heading {k.cap}"
    chu = copy.deepcopy(k.chu)
    if k.cap == 1:
        chu[0].text = re.sub(r"^(CHƯƠNG \d+)\. ", r"\1: ", chu[0].text.upper())
    p = d.add_paragraph(style=kieu)
    if kieu == "TenPhuLuc" and chu[0].text.startswith("Phụ lục A."):   # nằm ngay dưới tên phần PHỤ LỤC
        p.paragraph_format.page_break_before = False
    them_run(d, p, chu)


def _them_ma(d, k: Khoi) -> None:
    for i, dong in enumerate(k.dong_ma):
        p = d.add_paragraph(style="DoanMa")
        p.paragraph_format.keep_with_next = True
        shd = parse_xml(f'<w:shd {nsdecls("w")} w:val="clear" w:color="auto" w:fill="F2F2F2"/>')
        p._p.pPr.append(shd)
        if i == 0:
            p.paragraph_format.space_before = Pt(6)
        p.add_run(dong or " ")


def la_ghi_chu_bang(k: Khoi, truoc: str) -> bool:
    """Dòng nguồn, hoặc đoạn toàn chữ nghiêng nằm ngay dưới bảng."""
    return k.loai == "nguon_bang" or (truoc == "bang" and k.loai == "doan" and
                                      all(r.nghieng or not r.text.strip() for r in k.chu))


def them_khoi(d, ds: list[Khoi], *, phu_luc: bool = False) -> None:
    chan = {k.khoa: k.chu for k in ds if k.loai == "chan_trang"}
    ds_ngang = hinh_ngang()
    num = None
    dang_ngang = False

    def la_hinh_ngang(i):
        return i < len(ds) and ds[i].loai == "hinh" and Path(ds[i].duong_dan).name in ds_ngang

    # khối mở đầu của mỗi trang ngang -> vị trí hình. Ở phụ lục, đề mục và lời dẫn đi cùng hình.
    mo_ngang = {}
    for i in range(len(ds)):
        if la_hinh_ngang(i):
            j = i
            if phu_luc and ds[j - 1].loai == "doan":
                j -= 1
                if ds[j - 1].loai == "de_muc" and ds[j - 1].cap == 3:
                    j -= 1
            mo_ngang[j] = i
    trong_ngang = {n for j, i in mo_ngang.items() for n in range(j, i + 1)}

    def ve_doc():
        nonlocal dang_ngang
        if dang_ngang:
            them_section(d, loai_so=loai_so_hien_tai(d), bat_dau=None)
            dang_ngang = False

    sang_trang = None
    for i, k in enumerate(ds):
        truoc = ds[i - 1].loai if i else ""
        ghi_chu = la_ghi_chu_bang(k, truoc)
        if truoc == "bang" and not ghi_chu and k.loai != "de_muc":
            d.add_paragraph(style="SauBang")
        if i in mo_ngang:
            if dang_ngang:
                sang_trang = len(d.element.body)
            else:
                them_section(d, loai_so=loai_so_hien_tai(d), bat_dau=None, ngang=True)
                dang_ngang = True
        elif i not in trong_ngang and not (k.loai == "chu_thich" and k.kieu == "Hình"):
            ve_doc()
        if k.loai == "de_muc":
            them_de_muc(d, k, phu_luc=phu_luc)
        elif k.loai in ("doan", "nguon_bang"):
            p = d.add_paragraph(style="NguonBang" if ghi_chu else None)
            them_run(d, p, k.chu, chan=chan)
            if ghi_chu and k.loai == "doan" and i + 1 < len(ds) and ds[i + 1].loai == "nguon_bang":
                p.paragraph_format.keep_with_next, p.paragraph_format.space_after = True, Pt(0)
            elif k.loai == "nguon_bang" and truoc == "doan":
                p.paragraph_format.space_before = Pt(0)
        elif k.loai == "gach":
            if truoc != "gach":
                num = _so_danh_sach(d, "bullet")
            _them_muc(d, "GachDau", num, k, chan)
        elif k.loai == "so":
            if k.so == 1 or truoc != "so":
                num = _so_danh_sach(d, "decimal")
            _them_muc(d, "SoDau", num, k, chan)
        elif k.loai == "bang":
            sau = ds[i + 1] if i + 1 < len(ds) else None
            _them_bang(d, k, chan, bool(sau) and la_ghi_chu_bang(sau, "bang"))
        elif k.loai == "chu_thich":
            kieu = {"Bảng": "TenBang", "Hình": "TenHinh", "Đoạn mã": "TenMa"}[k.kieu]
            p = d.add_paragraph(style=kieu + ("PL" if phu_luc and kieu != "TenMa" else ""))
            if phu_luc or kieu == "TenMa":
                p.add_run(f"{k.kieu} {k.so}. ")
            else:   # số thứ tự là trường SEQ, để Word tự lập danh mục và tự đánh lại khi sửa
                chuong, so = k.so.split(".")
                p.add_run(f"{k.kieu} {chuong}.")
                truong(p, f"SEQ {'Bang' if k.kieu == 'Bảng' else 'Hinh'} \\* ARABIC \\s 1", so)
                p.add_run(". ")
            them_run(d, p, k.chu, chan=chan)
        elif k.loai == "hinh":
            _them_hinh(d, k, i in trong_ngang, Cm(2) if i in trong_ngang and i not in mo_ngang else 0)
        elif k.loai == "ma":
            _them_ma(d, k)
        elif k.loai == "cong_thuc":
            p = d.add_paragraph(style="CongThuc")
            p._p.append(_omath(k.latex))
            p.add_run(f"\t({k.so})")
        elif k.loai != "chan_trang":
            raise LoiCuPhap(f"dòng {k.dong}: khối {k.loai} chưa hỗ trợ")
        if sang_trang is not None:
            dau = next(p for p in d.paragraphs if p._p is d.element.body[sang_trang - 1])
            dau.paragraph_format.page_break_before = True
            sang_trang = None
    ve_doc()
