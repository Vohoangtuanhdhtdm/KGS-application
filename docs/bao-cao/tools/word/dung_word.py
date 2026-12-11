"""Ghép bản thảo Markdown thành một tệp Word theo thứ tự của trường.

Cách dùng:
    python dung_word.py          tạo phiên bản mới word/BaoCao_BigFortune_v<N>.docx
    python dung_word.py --nhap   ghi đè word/nhap/nhap.docx để xem thử
Sau đó chạy cap_nhat.ps1 để Word điền mục lục, danh mục và số trang.
"""
from __future__ import annotations

import argparse
import re
from itertools import count
from pathlib import Path

from docx.enum.text import WD_ALIGN_PARAGRAPH as CAN
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt

from doc_md import Khoi, LoiCuPhap, doc_tep
from khoi import BAO_CAO, doi_hinh, them_de_muc, them_khoi, them_run
from kieu import tao_tai_lieu, them_section, truong

THU_MUC = BAO_CAO / "word"
THAN_BAI = ["mo-dau.md", *[f"chuong-{i}.md" for i in range(1, 6)], "ket-luan.md"]


def chu(k: Khoi) -> str:
    return "".join(r.text for r in k.chu)


def ten_moi(thu_muc: Path) -> Path:
    so = [int(m.group(1)) for f in thu_muc.glob("BaoCao_BigFortune_v*.*")
          if (m := re.match(r"BaoCao_BigFortune_v(\d+)", f.name))]
    return thu_muc / f"BaoCao_BigFortune_v{max(so, default=0) + 1}.docx"


def _danh_dau(d, ten: str, _so=count(100)) -> None:
    """Đặt bookmark vào đoạn cuối cùng vừa thêm."""
    p, so = d.paragraphs[-1]._p, str(next(_so))
    mo, dong = OxmlElement("w:bookmarkStart"), OxmlElement("w:bookmarkEnd")
    mo.set(qn("w:id"), so)
    mo.set(qn("w:name"), ten)
    dong.set(qn("w:id"), so)
    ppr = p.pPr
    if ppr is None:
        p.insert(0, mo)
    else:
        ppr.addnext(mo)
    p.append(dong)


def _tach_muc(ds: list[Khoi]) -> dict[str, list[Khoi]]:
    """Chia phan-dau.md theo đề mục cấp 2."""
    kq: dict[str, list[Khoi]] = {}
    ten = None
    for k in ds:
        if k.loai == "de_muc" and k.cap == 2:
            ten = chu(k)
            kq[ten] = []
        elif ten is not None:
            kq[ten].append(k)
    return kq


def _bia(d, ds: list[Khoi]) -> None:
    """Bìa theo BM07: (cỡ, căn, cách trên pt, cách dưới pt, lùi trái cm) cho từng dòng."""
    giua, trai = CAN.CENTER, CAN.LEFT
    dang = [(16, giua, 0, 6, 0), (16, giua, 0, 6, 0), (14, giua, 0, 18, 0), None, (20, giua, 48, 30, 0),
            (14, trai, 0, 6, 0), (14, giua, 0, 72, 0)] + [(13, trai, 3, 3, 3)] * 5 + [(13, giua, 0, 0, 0)]
    if len(ds) != len(dang) or ds[3].loai != "hinh":
        raise LoiCuPhap("phan-dau.md: bìa không còn đúng 13 dòng theo mẫu BM07")
    for i, (k, g) in enumerate(zip(ds, dang)):
        p = d.add_paragraph()
        f = p.paragraph_format
        f.first_line_indent, f.line_spacing = Cm(0), 1.15
        if g is None:
            p.alignment = giua
            p.add_run().add_picture(str(BAO_CAO / k.duong_dan), width=Cm(7))
            continue
        co, p.alignment, truoc, sau, lui = g
        f.space_before, f.space_after, f.left_indent = Pt(truoc), Pt(sau), Cm(lui)
        if i == len(ds) - 1:   # địa danh, thời gian nằm ở cuối trang
            f.space_before = Pt(165)
        them_run(d, p, k.chu, co=co, dam=True)
        for r in p.runs:   # không để "BẤT ĐỘNG SẢN" tách làm hai dòng
            r.text = r.text.replace("BẤT ĐỘNG SẢN BIGFORTUNE", "BẤT\xa0ĐỘNG\xa0SẢN\xa0BIGFORTUNE")


def _de_muc_dau(d, ten: str) -> None:
    d.add_paragraph(ten, style="PhanDau")


def _cam_doan(d, ds: list[Khoi]) -> None:
    ky = next(i for i, k in enumerate(ds) if chu(k).startswith("Thành phố Hồ Chí Minh, ngày"))
    them_khoi(d, ds[:ky])
    for i, k in enumerate(ds[ky:]):
        p = d.add_paragraph()
        p.alignment = CAN.CENTER
        f = p.paragraph_format
        f.left_indent, f.first_line_indent = Cm(4.5), Cm(0)
        f.space_before = Pt(18 if i == 0 else 0)
        them_run(d, p, k.chu, dam=i == 1)


def _danh_muc(d, ma: str) -> None:
    p = d.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    truong(p, ma, "Nhấn F9 để cập nhật")


def _phan_dau(d) -> None:
    muc = _tach_muc(doc_tep(BAO_CAO / "phan-dau.md"))
    them_section(d, loai_so=None, bat_dau=None, le_bia=True)
    _bia(d, muc.pop("BÌA NGOÀI"))
    them_section(d, loai_so="lowerRoman", bat_dau=1, le_bia=True)
    _bia(d, muc.pop("BÌA PHỤ"))
    _danh_dau(d, "BM_PhanDau")
    them_section(d, loai_so="lowerRoman", bat_dau=None)
    for ten, ds in muc.items():
        _de_muc_dau(d, ten)
        if ten == "LỜI CAM ĐOAN":
            _cam_doan(d, ds)
        elif ten == "TÓM TẮT":
            them_khoi(d, [k for k in doc_tep(BAO_CAO / "tom-tat.md") if k.loai != "de_muc"])
        elif ten == "MỤC LỤC":
            _danh_muc(d, 'TOC \\o "1-4" \\u \\h \\z \\n 4-4')
        elif ten == "DANH MỤC BẢNG":
            _danh_muc(d, 'TOC \\h \\z \\c "Bang"')
        elif ten == "DANH MỤC HÌNH":
            _danh_muc(d, 'TOC \\h \\z \\c "Hinh"')
        else:
            them_khoi(d, ds)


def _tham_khao(d) -> None:
    for k in doc_tep(BAO_CAO / "tham-khao.md"):
        if k.loai == "de_muc":
            them_de_muc(d, k)
        elif k.loai == "bang":
            for h in k.hang:
                them_run(d, d.add_paragraph(style="TaiLieu"), h[0], nguong=30)
        else:
            raise LoiCuPhap(f"tham-khao.md:{k.dong}: khối {k.loai} nằm ngoài phần KHÔNG IN")


def dung(ra: Path) -> Path:
    d = tao_tai_lieu()
    d.core_properties.title = "Xây dựng nền tảng hỗ trợ tìm kiếm và kết nối bất động sản BigFortune"
    d.core_properties.author = "Võ Hoàng Tuấn"
    d.core_properties.comments = ""
    _phan_dau(d)
    them_section(d, loai_so="decimal", bat_dau=1)
    for i, ten in enumerate(THAN_BAI):
        ds = doi_hinh(doc_tep(BAO_CAO / ten))
        if i == 0:
            them_de_muc(d, ds[0])
            _danh_dau(d, "BM_MoDau")
            ds = ds[1:]
        them_khoi(d, ds)
    _tham_khao(d)
    them_section(d, loai_so=None, bat_dau=None)
    pl = doc_tep(BAO_CAO / "phu-luc.md")
    them_de_muc(d, pl[0], phu_luc=True)
    _danh_dau(d, "BM_PhuLuc")
    them_khoi(d, pl[1:], phu_luc=True)
    _danh_dau(d, "BM_Het")
    ra.parent.mkdir(parents=True, exist_ok=True)
    d.save(ra)
    return ra


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--nhap", action="store_true", help="ghi đè word/nhap/nhap.docx")
    print(dung(THU_MUC / "nhap" / "nhap.docx" if ap.parse_args().nhap else ten_moi(THU_MUC)))


if __name__ == "__main__":
    main()
