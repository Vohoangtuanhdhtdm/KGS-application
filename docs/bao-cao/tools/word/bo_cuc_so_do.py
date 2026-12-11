"""Tạo bản in của sơ đồ: cùng nội dung với v5, bố cục gọn lại để chữ đủ lớn trên trang A4.

Chỉ đổi vị trí, kích thước ô, cỡ chữ và ngắt dòng. Nhãn, quan hệ và chiều mũi tên giữ nguyên;
co_chu_so_do.py kiểm tra điều này.

Cách dùng: python bo_cuc_so_do.py <v5.drawio> <v6.drawio>
"""
from __future__ import annotations

import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

CO_CHU = 13

# trang (số thứ tự trong v5) -> bố cục.
#   o: id -> (x, y, rộng, cao), toạ độ theo ô cha như draw.io
#   canh: id -> (ghi đè kiểu, các điểm gãy[, độ lệch nhãn (dọc theo cạnh -1..1, vuông góc px)])
#   bo_br: gộp các dòng ngắt tay để chữ tự xuống dòng theo ô mới
BO_CUC = {
    1: dict(
        bo_br=True, kieu={r"startSize=\d+": "startSize=26"},
        o={
            "l1": (0, 0, 200, 1155), "l2": (200, 0, 195, 1155), "l3": (395, 0, 230, 1155), "l4": (625, 0, 190, 1155),
            "s2": (289, 33, 18, 18), "a1": (214, 64, 168, 60), "a2": (438, 66, 180, 56), "a3": (632, 74, 148, 40),
            "m3": (403, 83, 22, 22), "d1": (646, 140, 120, 52), "a4": (223, 146, 150, 40), "a5": (436, 202, 184, 40),
            "ff1": (447, 262, 20, 20), "nt1": (480, 250, 138, 92),
            "s1": (91, 254, 18, 18), "b1": (20, 292, 160, 32), "d2": (40, 348, 120, 54), "b3": (438, 348, 180, 54),
            "b2": (16, 428, 168, 66), "m2": (516, 420, 24, 24), "b4": (438, 462, 180, 40),
            "b5": (16, 520, 168, 66), "d3": (40, 604, 120, 58), "c1": (20, 690, 160, 54), "c2": (436, 697, 184, 40),
            "d4": (468, 755, 120, 48), "c3": (632, 759, 140, 40), "ff3": (781, 839, 20, 20),
            "c4": (438, 829, 180, 40), "c5": (214, 820, 168, 58), "d5": (40, 908, 120, 46), "ff2": (90, 980, 20, 20),
            "m1": (515, 952, 26, 26), "b6": (20, 1018, 160, 32), "c7": (438, 992, 180, 54), "c8": (214, 999, 168, 40),
            "c9": (214, 1057, 168, 54), "end": (288, 1128, 20, 20),
        },
        canh={
            "e6": ({}, [(298, 135), (414, 135)]),
            "e7": ({}, [(706, 222)]),
            "e12": ({}, [], (-0.1, -44)), "e17": ({}, [], (-0.1, -22)),
            "e22": ({}, [], (-0.1, -22)), "e27": ({}, [], (-0.1, -22)),
            "e8": ({"exitX": 0.105}, []),
            "e13": ({}, [(412, 461), (412, 432)]),
            "e15": ({}, [(528, 553)]),
            "e18": ({}, [(8, 633), (8, 1034)]),
            "e23": ({}, [(702, 849)]),
            "e24": ({}, [(791, 779)]),
            "e26": ({}, [(298, 893), (100, 893)]),
            "e28": ({}, [(528, 931)]),
            "e29": ({}, [(192, 1034), (192, 965)]),
            "e31": ({"exitX": 0, "exitY": 0.5}, []),
        }),
    33: dict(
        ngang=True, kieu={},
        o={
            "c20": (0, 0, 222, 80), "c2": (0, 160, 222, 246), "c3": (16, 66, 196, 166), "c4": (18, 70, 164, 72),
            "c21": (0, 486, 222, 64), "c5": (300, 110, 208, 140),
            "c6": (584, 0, 450, 586), "c7": (16, 68, 424, 508), "c8": (14, 66, 400, 434),
            "c9": (22, 64, 212, 88), "c10": (22, 196, 212, 88), "c11": (278, 188, 114, 104), "c12": (22, 324, 212, 80),
            "c16": (1090, 0, 180, 64), "c17": (1090, 74, 180, 64), "c18": (1090, 148, 180, 64),
            "c19": (1090, 222, 180, 64),
            "c13": (1058, 326, 212, 260), "c14": (14, 84, 192, 162), "c15": (16, 66, 168, 80),
            "c34": (0, 606, 900, 24),
        },
        canh={
            "e22": ({}, [(261, 332), (261, 180)]),
            "e23": ({}, [(546, 138), (546, 242)], (-0.43, 0)),
            "e24": ({}, [(530, 208), (530, 498)]),
            "e27": ({}, [(1046, 277), (1046, 516)], (-0.62, 10)),
            "e28": ({}, [(1044, 213), (1044, 32)]),
            "e29": ({}, [(1056, 227), (1056, 106)]),
            "e30": ({}, [(1068, 241), (1068, 180)]),
            "e31": ({"exitY": 0.64}, []),
            "e32": ({"exitX": 0.8, "entryX": 0.779}, [], (0.45, 0)),
        }),
}


def _dat_kieu(style: str, moi: dict) -> str:
    for k, v in moi.items():
        style = re.sub(rf"(^|;){k}=[^;]*", r"\1", style).strip(";")
        style = re.sub(r";{2,}", ";", style) + f";{k}={v};"
    return style


def ap_dung(trang, bc: dict) -> None:
    o = {m.get("id"): m for m in trang.iter("mxCell")}
    can = {i for i, m in o.items() if m.get("vertex")}
    if thieu := can - bc["o"].keys():
        raise SystemExit(f"{trang.get('name')}: chưa đặt vị trí cho {sorted(thieu)}")
    for i, (x, y, w, h) in bc["o"].items():
        g = o[i].find("mxGeometry")
        for k, v in (("x", x), ("y", y), ("width", w), ("height", h)):
            g.set(k, str(v))
    co = bc.get("co", CO_CHU)
    for m in o.values():
        st = m.get("style")
        if not st:
            continue
        st = re.sub(r"fontSize=\d+", f"fontSize={co}", st)
        for a, b in bc.get("kieu", {}).items():
            st = re.sub(a, b, st)
        m.set("style", st)
        v = m.get("value") or ""
        v = re.sub(r"font-size:\s*\d+px", f"font-size: {co}px", v)
        if bc.get("bo_br") and v:
            v = re.sub(r"\s*<br\s*/?>\s*", " ", v)
        if m.get("value") is not None:
            m.set("value", v)
        if m.get("edge") and (g := m.find("mxGeometry")) is not None:   # bỏ điểm gãy cũ, điểm mới đặt ở dưới
            for con in list(g):
                if con.tag == "Array":
                    g.remove(con)
    for i, (kieu, diem, *lech) in bc["canh"].items():
        m = o[i]
        m.set("style", _dat_kieu(m.get("style"), kieu))
        g = m.find("mxGeometry")
        if diem:
            a = ET.SubElement(g, "Array", {"as": "points"})
            for x, y in diem:
                ET.SubElement(a, "mxPoint", {"x": str(x), "y": str(y)})
        if lech:
            g.set("x", str(lech[0][0]))
            g.set("y", str(lech[0][1]))


def main() -> None:
    goc, ra = map(Path, sys.argv[1:3])
    if "v6" not in ra.name or goc.resolve() == ra.resolve():
        raise SystemExit("chỉ được ghi ra tệp v6, không ghi đè bản gốc")
    cay = ET.parse(goc)
    trang = cay.getroot().findall("diagram")
    for n, bc in BO_CUC.items():
        ap_dung(trang[n - 1], bc)
    cay.write(ra, encoding="utf-8", xml_declaration=False)


if __name__ == "__main__":
    main()
