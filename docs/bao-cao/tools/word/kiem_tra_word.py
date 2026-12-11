"""Cổng kiểm tra tệp Word đã dựng: so chữ với Markdown, soát ký hiệu thừa, phông và số trang.

Cách dùng: python kiem_tra_word.py <tệp.docx> <tệp.pdf> <số trang thân bài do cap_nhat.ps1 in ra>
Mã thoát 1 nếu có lỗi. Chỗ trống dành cho sinh viên chỉ là cảnh báo.
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

from docx import Document
from docx.opc.constants import RELATIONSHIP_TYPE as RT
from docx.oxml import parse_xml
from docx.oxml.ns import qn

from doc_md import Khoi, doc_tep

PHONG_CHO_PHEP = {"Times New Roman", "Consolas", "Cambria Math"}
KY_HIEU = ["<!--", "-->", "**", "](", "KHÔNG IN", "$$", "[^", "nguon:", "Error!", "Lỗi!", "Nhấn F9", "\\hat", "|---"]
RE_CHO_TRONG = re.compile(r"\[SINH VIÊN BỔ SUNG[^\]]*\]")


def _chu_doan(p) -> str:
    """Chữ hiển thị của một đoạn, kể cả trong liên kết, bỏ mã trường và công thức."""
    kq = []
    for e in p.iter():
        if e.tag == qn("w:t"):
            kq.append(e.text or "")
        elif e.tag == qn("w:tab"):
            kq.append(" ")
    return "".join(kq).replace("\u200b", "")


def _tu(s: str) -> list[str]:
    return re.findall(r"\w+", s.lower())


def _tu_khoi(ds: list[Khoi]):
    """(dòng, danh sách từ) cho từng mẩu chữ phải có trong Word, theo thứ tự."""
    def chu(runs):
        return "".join(" " if r.latex else r.text for r in runs)
    for k in ds:
        if k.loai == "bang":
            for h in [k.cot, *k.hang]:
                for o in h:
                    yield k.dong, _tu(chu(o))
        elif k.loai == "ma":
            for d in k.dong_ma:
                yield k.dong, _tu(d)
        elif k.loai == "chu_thich":
            yield k.dong, _tu(f"{k.kieu} {k.so}. {chu(k.chu)}")
        elif k.loai not in ("hinh", "cong_thuc", "chan_trang"):
            yield k.dong, _tu(chu(k.chu))


def _chan_trang(d):
    return [parse_xml(r.target_part.blob) for r in d.part.rels.values() if r.reltype == RT.FOOTNOTES]


def kiem_tra(docx: Path, nguon: list[list[Khoi]], than_bai: int) -> tuple[list[tuple[str, str]], list[str]]:
    d = Document(str(docx))
    than = d.element.body
    doan = [_chu_doan(p) for p in than.iter(qn("w:p"))]
    doan += [_chu_doan(p) for e in _chan_trang(d) for p in e.iter(qn("w:p"))]
    loi: list[tuple[str, str]] = []
    for t in doan:
        loi += [("KY_HIEU", f"{k!r} trong: {t[:80]}") for k in KY_HIEU if k in t and t.strip("* ")]
    tu_word = [w for t in doan for w in _tu(t)]
    for i, ds in enumerate(nguon):
        vi_tri = 0
        for dong, tu in _tu_khoi(ds):
            if not tu:
                continue
            j = _tim(tu_word, tu, vi_tri)
            if j < 0:
                loi.append(("THIEU_CHU", f"nguồn {i}, dòng {dong}: {' '.join(tu)[:100]}"))
                continue
            vi_tri = j + len(tu)
    phong = {f.get(qn(f"w:{a}")) for f in than.iter(qn("w:rFonts")) for a in ("ascii", "hAnsi", "cs", "eastAsia")}
    if la := phong - PHONG_CHO_PHEP - {None}:
        loi.append(("PHONG", f"phông lạ: {sorted(la)}"))
    if not 50 <= than_bai <= 70:
        loi.append(("SO_TRANG", f"thân bài {than_bai} trang, quy định 50 đến 70"))
    return loi, [m for t in doan for m in RE_CHO_TRONG.findall(t)]


def _tim(ds: list[str], tu: list[str], tu_vi_tri: int) -> int:
    n = len(tu)
    for j in range(tu_vi_tri, len(ds) - n + 1):
        if ds[j] == tu[0] and ds[j:j + n] == tu:
            return j
    return -1


def nguon_bao_cao() -> list[list[Khoi]]:
    """Các khối phải xuất hiện trong bản in, theo tệp. Bỏ phần dung_word.py cố ý không in."""
    from dung_word import THAN_BAI, _tach_muc, chu
    from khoi import BAO_CAO, doi_hinh
    dau = [k for ten, ds in _tach_muc(doc_tep(BAO_CAO / "phan-dau.md")).items()
           if ten not in ("DANH MỤC BẢNG", "DANH MỤC HÌNH") for k in ds if set(chu(k)) != {"*"}]
    tham_khao = []
    for k in doc_tep(BAO_CAO / "tham-khao.md"):
        tham_khao += [k] if k.loai != "bang" else [Khoi("doan", k.dong, h[0]) for h in k.hang]
    return [dau, doc_tep(BAO_CAO / "tom-tat.md"), *[doi_hinh(doc_tep(BAO_CAO / f)) for f in THAN_BAI], tham_khao,
            doc_tep(BAO_CAO / "phu-luc.md")]


def main() -> int:
    import pymupdf
    docx, pdf, than_bai = Path(sys.argv[1]), Path(sys.argv[2]), int(sys.argv[3])
    loi, cho_trong = kiem_tra(docx, nguon_bao_cao(), than_bai)
    if pdf.stat().st_mtime < docx.stat().st_mtime - 60:
        loi.append(("PDF_CU", "PDF cũ hơn tệp Word, chạy lại cap_nhat.ps1"))
    for i, t in enumerate(pymupdf.open(pdf), 1):
        if not t.get_text().strip() and not t.get_images():
            loi.append(("TRANG_TRONG", f"trang {i} của PDF trống"))
    for m, t in loi:
        print(f"LỖI {m}: {t}")
    print(f"{len(loi)} lỗi; thân bài {than_bai} trang; {len(cho_trong)} chỗ sinh viên cần bổ sung:")
    for t in cho_trong:
        print("  -", t)
    return 1 if loi else 0


if __name__ == "__main__":
    sys.exit(main())
