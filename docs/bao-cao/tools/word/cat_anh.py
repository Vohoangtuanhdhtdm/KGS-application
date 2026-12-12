"""Cắt ảnh giao diện của Chương 4 vào phần đang nói tới, ghi vào hinh/in; ảnh gốc giữ nguyên.

Cách dùng: python cat_anh.py
"""
from PIL import Image

from khoi import BAO_CAO

CAT = {   # trái, trên, phải, dưới (px trên ảnh gốc 1440 × 900)
    "gd-11-toa-nha-3d.png": (160, 110, 1280, 775),              # Hình 4.4: thanh tầng, mô hình, chú giải, tin của căn
    "gd-04-vung-isochrone.png": (699, 200, 1440, 900),          # Hình 4.5: vùng đi lại và bảng chọn thời gian
    "gd-06b-tro-ly-ai-ket-qua.png": (0, 130, 691, 680),         # Hình 4.6: điều kiện hiểu được, chip, kết quả đầu
    "gd-19-loi-moi-co-du-lieu.png": (293, 238, 1133, 796),      # Hình 4.7: nhu cầu đã đăng và lời mời
    "gd-17-dang-tin-goi-y-gia.png": (166, 486, 910, 745),       # Hình 4.8: ô giá bán và giá tham khảo
}

if __name__ == "__main__":
    for ten, khung in CAT.items():
        with Image.open(BAO_CAO / "hinh" / ten) as im:
            assert im.size == (1440, 900), ten
            im.convert("RGB").crop(khung).save(BAO_CAO / "hinh" / "in" / ten, optimize=True)
        rong = khung[2] - khung[0]
        print(f"{ten}: chữ 14 px in ra {14 * 439.4 / 1440:.1f} -> {14 * 439.4 / rong:.1f} pt")
