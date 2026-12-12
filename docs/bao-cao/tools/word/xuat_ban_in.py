"""Xuất các trang bản in trong v6 ra hinh/in/so-do-<chương>-<số>.png, cắt viền trắng và in bảng cỡ chữ trước/sau.

Cách dùng: python xuat_ban_in.py <v6.drawio> [<chương>-<số> ...]
"""
from __future__ import annotations

import os
import subprocess
import sys
import tempfile
from pathlib import Path

from PIL import Image, ImageChops

from co_chu_so_do import co_chu_in

# hình trong báo cáo -> trang trong tệp sơ đồ
TRANG = {"2-1": 1, "2-2": 2, "2-3": 10, "2-4": 17, "3-1": 19, "3-2": 20, "3-3": 22, "3-4": 25, "3-5": 21, "3-6": 24,
         "3-7": 27, "3-8": 31, "3-9": 33, "3-10": 34, "4-1": 37, "4-2": 38, "4-9": 39}
DRAWIO = Path(os.environ.get("LOCALAPPDATA", "")) / "Programs/draw.io/draw.io.exe"
HINH = Path(__file__).resolve().parents[2] / "hinh"
TY_LE = 3


def cat_vien(anh: Image.Image) -> Image.Image:
    anh = anh.convert("RGB")
    hop = ImageChops.difference(anh, Image.new("RGB", anh.size, "white")).getbbox()
    return anh.crop(hop) if hop else anh


def main() -> None:
    v6, chon = sys.argv[1], sys.argv[2:] or list(TRANG)
    ngang = set((HINH / "in/ngang.txt").read_text("utf-8").split())
    for h in chon:
        ten = f"so-do-{h}.png"
        with tempfile.TemporaryDirectory() as t:
            tam = Path(t) / "x.png"
            subprocess.run([DRAWIO, "-x", "-f", "png", "-s", str(TY_LE), "-p", str(TRANG[h]), "-o", tam, v6],
                           check=True, capture_output=True)
            anh = cat_vien(Image.open(tam))
        anh.save(HINH / "in" / ten, optimize=True)
        cu = Image.open(HINH / ten)
        # ảnh v5 xuất ở tỷ lệ 2
        truoc = co_chu_in(13, cu.width / 2, cu.height / 2, False)
        sau = co_chu_in(13, anh.width / TY_LE, anh.height / TY_LE, ten in ngang)
        print(f"Hình {h.replace('-', '.')}: {truoc:.1f} pt -> {sau:.1f} pt{' (trang ngang)' if ten in ngang else ''}")


if __name__ == "__main__":
    main()
