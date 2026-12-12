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

from bo_cuc_chuong_3_4 import BO_CUC as BO_CUC_CHUONG_3_4

CO_CHU = 13

# trang (số thứ tự trong v5) -> bố cục.
#   o: id -> (x, y, rộng, cao), toạ độ theo ô cha như draw.io
#   canh: id -> (ghi đè kiểu, các điểm gãy[, vị trí nhãn (dọc cạnh -1..1, vuông góc px)[, dời nhãn (px, px)]])
#   boi: id nhãn bội số -> (vị trí dọc cạnh -1..1, dời px, px)
#   nhan: id -> nhãn ngắt dòng lại; kieu_o: id -> ghi đè kiểu; xoa_lech: bỏ mọi độ dời nhãn của v5
#   thay_nhan: biểu thức -> thay thế, cho mọi nhãn
#   Sơ đồ tuần tự: x = {trục cũ: trục mới}, y = [(từ tung độ cũ, giãn thêm)], rong = {ô đầu trục: bề rộng},
#   khung = {id: (x, rộng[, cao])}; các ô và đường còn lại tự suy ra theo trục gần nhất.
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
    2: dict(
        nhan={"c3": "<b>UC02</b> Tìm bằng<br>ngôn ngữ tự nhiên", "c22": "Người<br>tìm nhà", "c23": "Người<br>đăng tin",
              "c25": "Quản trị<br>viên"},
        kieu={r"startSize=\d+": "startSize=26"},
        o={
            "c1": (225, 20, 430, 736),
            **{i: (12, 34 + 58 * n, 196, 50) for n, i in enumerate(
                ("c2", "c3", "c4", "c5", "c6", "c7", "c48", "c8", "c9", "c10", "u11", "u12"))},
            **{i: (222, 34 + 58 * n, 196, 50) for n, i in enumerate(
                ("c11", "u14", "c12", "c13", "c14", "u18", "c15", "c16", "c49", "c17", "c18", "c19"))},
            "c20": (120, 162, 34, 64), "c22": (120, 470, 34, 64), "c21": (30, 655, 34, 64),
            "c23": (725, 215, 34, 64), "c24": (725, 394, 34, 64), "c25": (725, 580, 34, 64),
            "c47": (0, 770, 800, 24),
        },
        canh={
            "e45": ({}, [(92, 502), (92, 687)]),
            "e46": ({}, [(742, 6), (10, 6), (10, 687)]),
        }),
    10: dict(
        boi={"l43": (0.5, 0, -4), "l60": (-0.7, 4, 0), "l63": (-0.75, 4, 0), "l70": (0.7, 4, 0), "l75": (-0.55, 8, 0),
             "l78": (-0.55, 8, 0), "l72": (-0.5, 0, -4), "l73": (0.5, 0, -4)},
        o={
            "k1": (0, 20, 120, 122), "k5": (250, 20, 230, 56), "k9": (640, 20, 170, 196),
            "k81": (500, 160, 112, 88), "k13": (0, 320, 120, 71), "k17": (200, 320, 130, 122),
            "k21": (365, 320, 150, 105), "k25": (655, 320, 150, 105), "k29": (180, 520, 300, 56),
            "k33": (175, 660, 130, 88), "k37": (335, 660, 170, 122),
        },
        canh={
            "e41": ({"exitY": 0.5, "entryY": 0.23}, []),
            "e44": ({"exitY": 0.3, "entryY": 0.086}, []),
            "e47": ({"exitX": 0, "exitY": 0.9}, [(150, 70), (150, 240), (60, 240)]),
            "e50": ({"exitX": 0.065}, []),
            "e53": ({"exitX": 0.826, "exitY": 1}, []),
            "e59": ({"entryX": 0.283}, []),
            "e62": ({"entryX": 0.867, "entryY": 0}, []),
            "e65": ({"entryY": 0.5}, []),
            "e68": ({"entryX": 0.529}, []),
            "e74": ({}, []),
            "e77": ({"entryX": 0.5}, []),
            "e82": ({"exitX": 1, "exitY": 0.8}, [], (0.25, 0)),
        }),
    17: dict(
        xoa_lech=True, nhan={"e15": "sửa rồi<br>gửi lại"},
        o={
            "c1": (128, 82, 22, 22), "c2": (70, 190, 120, 46), "c8": (119, 330, 22, 22), "c3": (265, 190, 150, 46),
            "c4": (530, 190, 130, 46), "c5": (530, 20, 130, 46), "c6": (215, 420, 155, 46), "c7": (535, 420, 120, 46),
        },
        canh={
            "e9": ({"exitX": 0.5, "exitY": 1, "entryX": 0.575, "entryY": 0}, [], None, (8, 0)),
            "e10": ({}, [], None, (-5, -11)),
            "e11": ({"exitX": 0.5, "exitY": 1, "entryX": 0.5, "entryY": 0}, [], None, (-44, 0)),
            "e12": ({}, [], None, (0, -10)),
            "e13": ({}, [], None, (0, 11)),
            "e14": ({"exitX": 0.12, "entryX": 0.439}, [], (0.6, 0), (-76, 0)),
            "e15": ({"exitX": 0.697, "entryX": 0.387}, [], None, (28, 0)),
            "e16": ({"exitX": 0.947, "entryY": 0.3}, [], (0.55, 0), (8, -20)),
            "e17": ({"entryX": 0.8, "entryY": 1, "exitY": 0.75}, [], (-0.55, 0), (0, 36)),
            "e18": ({"exitX": 0.27, "entryX": 0.25, "entryY": 0}, [], (-0.3, 0), (-62, 0)),
            "e19": ({"exitX": 0.75, "exitY": 0, "entryX": 0.73, "entryY": 1}, [], None, (88, 0)),
            "e20": ({"exitX": 1, "exitY": 0.9}, [(805, 231), (805, 552), (292, 552)], (0.35, 0)),
            "e21": ({"exitX": 0.25, "exitY": 0, "entryX": 0.25, "entryY": 1}, [], None, (-88, 8)),
            "e22": ({"exitX": 0, "exitY": 0.5, "entryX": 0.2, "entryY": 0}, [(94, 43)]),
            "e23": ({"exitX": 1, "exitY": 0.15, "entryX": 1, "entryY": 0.6}, [(684, 197), (684, 218)], None, (56, 0)),
            "e24": ({"exitX": 0.75, "exitY": 1, "entryX": 0.75, "entryY": 0}, [], None, (84, 0)),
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


def _dat_hinh(g, x, y, w, h) -> None:
    for k, v in (("x", x), ("y", y), ("width", w), ("height", h)):
        g.set(k, str(v))


def _tuan_tu(trang, bc: dict) -> None:
    def x_moi(x):
        truc = min(bc["x"], key=lambda c: abs(c - x))
        return bc["x"][truc] + x - truc

    def y_moi(y):
        return y + sum(them for tu, them in bc["y"] if y >= tu)

    for m in trang.iter("mxCell"):
        g = m.find("mxGeometry")
        if g is None:
            continue
        if m.get("edge"):
            for p in g.iter("mxPoint"):
                p.set("x", str(x_moi(float(p.get("x", 0)))))
                p.set("y", str(y_moi(float(p.get("y", 0)))))
            continue
        x, y, w, h = (float(g.get(k) or 0) for k in ("x", "y", "width", "height"))
        i = m.get("id")
        if i in bc.get("khung", {}):
            x1, w1, *h1 = bc["khung"][i]
            _dat_hinh(g, x1, y_moi(y), w1, h1[0] if h1 else y_moi(y + h) - y_moi(y))
            continue
        w1 = bc.get("rong", {}).get(i, w)
        _dat_hinh(g, x_moi(x + w / 2) - w1 / 2, y_moi(y), w1, y_moi(y + h) - y_moi(y))


def ap_dung(trang, bc: dict) -> None:
    if "x" in bc:
        _tuan_tu(trang, bc)
    o = {m.get("id"): m for m in trang.iter("mxCell")}
    canh = {i for i, m in o.items() if m.get("edge")}
    thieu = []
    for i, m in o.items():
        if not m.get("vertex") or m.get("parent") in canh:
            if m.get("vertex") and i in bc.get("boi", {}):
                x, dx, dy = bc["boi"][i]
                g = m.find("mxGeometry")
                g.set("x", str(x))
                for p in g.findall("mxPoint"):
                    p.set("x", str(dx))
                    p.set("y", str(dy))
            continue   # nhãn bội số còn lại draw.io tự đặt theo tỷ lệ dọc cạnh
        g = m.find("mxGeometry")
        if i in bc["o"]:
            _dat_hinh(g, *bc["o"][i])
        elif m.get("parent") in bc["o"]:   # ngăn của lớp: theo bề rộng lớp, giữ chiều cao
            g.set("width", str(bc["o"][m.get("parent")][2]))
        else:
            thieu.append(i)
    if thieu and "x" not in bc:
        raise SystemExit(f"{trang.get('name')}: chưa đặt vị trí cho {sorted(thieu)}")
    co = bc.get("co", CO_CHU)
    for i, m in o.items():
        st = re.sub(r"fontSize=\d+", f"fontSize={co}", m.get("style") or "")
        for cu, moi in bc.get("kieu", {}).items():
            st = re.sub(cu, moi, st)
        if st:
            m.set("style", _dat_kieu(st, bc["kieu_o"][i]) if i in bc.get("kieu_o", {}) else st)
        v = re.sub(r"font-size:\s*\d+px", f"font-size: {co}px", bc.get("nhan", {}).get(i, m.get("value") or ""))
        if bc.get("bo_br") and i not in bc.get("nhan", {}):
            v = re.sub(r"\s*<br\s*/?>\s*", " ", v)
        for cu, moi in bc.get("thay_nhan", {}).items():
            v = re.sub(cu, moi, v)
        if m.get("value") is not None:
            m.set("value", v)
        if i in canh and "x" not in bc:
            _dat_canh(m, *bc["canh"].get(i, ({}, [])), xoa_lech=bc.get("xoa_lech", False))


def _dat_canh(m, kieu, diem, lech=None, doi=None, *, xoa_lech=False) -> None:
    """Điểm gãy cũ luôn bỏ. lech: vị trí nhãn dọc cạnh (-1..1) và vuông góc; doi: dời nhãn theo px."""
    m.set("style", _dat_kieu(m.get("style") or "", kieu))
    g = m.find("mxGeometry")
    if lech or doi or xoa_lech:
        g.set("x", str((lech or (0, 0))[0]))
        g.set("y", str((lech or (0, 0))[1]))
    for con in list(g):
        if con.tag == "Array" or (con.get("as") == "offset" and (lech or doi or xoa_lech)):
            g.remove(con)
    if doi:
        ET.SubElement(g, "mxPoint", {"x": str(doi[0]), "y": str(doi[1]), "as": "offset"})
    if diem:
        a = ET.SubElement(g, "Array", {"as": "points"})
        for x, y in diem:
            ET.SubElement(a, "mxPoint", {"x": str(x), "y": str(y)})


def main() -> None:
    goc, ra = map(Path, sys.argv[1:3])
    if "v6" not in ra.name or goc.resolve() == ra.resolve():
        raise SystemExit("chỉ được ghi ra tệp v6, không ghi đè bản gốc")
    cay = ET.parse(goc)
    trang = cay.getroot().findall("diagram")
    for n, bc in (BO_CUC | BO_CUC_CHUONG_3_4).items():
        ap_dung(trang[n - 1], bc)
    cay.write(ra, encoding="utf-8", xml_declaration=False)


if __name__ == "__main__":
    main()
