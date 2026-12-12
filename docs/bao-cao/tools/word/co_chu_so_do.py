"""Đo cỡ chữ khi in của sơ đồ và so nội dung bản in (v6) với bản gốc (v5).

Cách dùng: python co_chu_so_do.py <v5.drawio> <v6.drawio>
"""
from __future__ import annotations

import html
import re
import sys
import xml.etree.ElementTree as ET

from kieu import CAO_HINH, CAO_HINH_NGANG, RONG_CHU, RONG_CHU_NGANG


def co_chu_in(co_px: float, rong_px: float, cao_px: float, ngang: bool) -> float:
    """Cỡ chữ (pt) trên giấy của chữ co_px trong sơ đồ rong_px × cao_px (kích thước ở tỷ lệ 1)."""
    rong, cao = (RONG_CHU_NGANG, CAO_HINH_NGANG) if ngang else (RONG_CHU, CAO_HINH)
    return co_px * min(rong.pt / rong_px, cao.pt / cao_px, 0.75)


def _nhan(v: str | None) -> str:
    """Nhãn bỏ định dạng và ngắt dòng, chỉ còn chữ. U+200B đánh dấu chỗ ngắt giữa từ nên không tính là chữ."""
    v = re.sub("\u200b(<br\\s*/?>)?", "", html.unescape(v or "").replace("&#8203;", "\u200b"))
    return " ".join(html.unescape(re.sub(r"<[^>]+>", " ", v)).split())


def _noi_dung(trang) -> dict[str, tuple]:
    kq = {}
    for m in trang.iter("mxCell"):
        st = dict(x.split("=", 1) for x in (m.get("style") or "").split(";") if "=" in x)
        mui_ten = (st.get("endArrow"), st.get("startArrow"), st.get("dashed")) if m.get("edge") else None
        kq[m.get("id")] = (_nhan(m.get("value")), m.get("parent"), m.get("source"), m.get("target"), mui_ten)
    return kq


def khac_nhau(goc, ban_in) -> list[str]:
    a, b = _noi_dung(goc), _noi_dung(ban_in)
    return [f"{i}: {a.get(i)} -> {b.get(i)}" for i in sorted(a.keys() | b.keys()) if a.get(i) != b.get(i)]


def main() -> int:
    a, b = (ET.parse(p).getroot().findall("diagram") for p in sys.argv[1:3])
    loi = [f"{x.get('name')}: {d}" for x, y in zip(a, b) for d in khac_nhau(x, y)]
    if len(a) != len(b):
        loi.append(f"số trang khác nhau: {len(a)} và {len(b)}")
    print("\n".join(loi) or f"{len(a)} trang, nội dung giống nhau")
    return 1 if loi else 0


if __name__ == "__main__":
    sys.exit(main())
