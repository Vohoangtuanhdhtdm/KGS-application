"""Công cụ kiểm tra bản thảo báo cáo BigFortune.

Dùng: python docs/bao-cao/tools/kiem_tra.py <tệp.md ...>
In lỗi dạng `tệp:dòng: [MÃ] thông điệp`; mã thoát 1 nếu có lỗi.
"""
import re
import sys
from pathlib import Path
from typing import NamedTuple


class Loi(NamedTuple):
    dong: int
    ma: str
    thong_diep: str


NGUON_MD = Path(__file__).resolve().parent.parent / "so-lieu" / "NGUON.md"

# Cụm thuộc nhóm tính năng chưa có: được bỏ qua trong mục giải trình phạm vi.
CUM_TINH_NANG = [
    "tìm kiếm ngữ nghĩa", "tìm theo ngữ nghĩa", "semantic search",
    "vector search", "tìm kiếm vector", "điểm tin cậy tin đăng",
    "chấm điểm độ tin cậy", "phát hiện tin trùng", "phát hiện bất thường",
    "kho dữ liệu", "data warehouse", "data engineering", "airflow",
    "ứng dụng di động", "flutter", "định giá thuê", "giá giao dịch thực tế",
]
# Cụm về trạng thái AWS: không bao giờ được miễn trừ.
CUM_AWS = [
    "đang vận hành trên aws", "đã triển khai lên aws",
    "đã được triển khai trên aws", "chưa vận hành", "amazonaws.com",
]
TIEU_DE_MIEN_TRU = ("hướng phát triển", "hạn chế", "phạm vi")

BI_MAT = [
    re.compile(r"\bsk-[A-Za-z0-9_-]{16,}"),
    re.compile(r"\bgsk_[A-Za-z0-9]{16,}"),
    re.compile(r"\bAIza[0-9A-Za-z_-]{20,}"),
    re.compile(r"\bAKIA[0-9A-Z]{12,}"),
    re.compile(r"Password=", re.I),
    re.compile(r"\bpk\.eyJ"),
    re.compile(r"BEGIN [A-Z ]*PRIVATE KEY"),
]

RE_TIEU_DE = re.compile(r"^\s{0,3}#{1,6}\s")
RE_CHU_NGUON = re.compile(r"<!--\s*nguon:\s*([^>]*?)\s*-->")
RE_BACKTICK = re.compile(r"`[^`]*`")
RE_DINH_NGHIA = re.compile(r"^\s*\*\*(Hình|Bảng)\s+([A-Z]|\d+)\.(\d+)\.\*\*")
RE_NHAC = re.compile(r"(Hình|Bảng)\s+([A-Z]|\d+)\.(\d+)(?!\w)")
RE_CU = re.compile(r"(Hình|Bảng)\s+\d+\.(?:\d+[a-z]+|[a-z]+\d*)\b")


def doc_nguon(path=NGUON_MD) -> dict:
    """Đọc cột Mã / Giá trị của NGUON.md."""
    kq = {}
    p = Path(path)
    if not p.exists():
        return kq
    for dong in p.read_text(encoding="utf-8").splitlines():
        if not dong.strip().startswith("|"):
            continue
        o = [c.strip() for c in dong.strip().strip("|").split("|")]
        if len(o) < 2 or o[0] in ("Mã", "") or set(o[0]) <= set("-: "):
            continue
        kq[o[0]] = o[1]
    return kq


def kiem_tra_van_ban(text: str, ten_tep: str, nguon: dict) -> list:
    loi = []
    mien_tru = False
    nhac_dau = {}      # nhãn -> dòng nhắc đầu tiên
    dinh_nghia = {}    # nhãn -> dòng định nghĩa đầu tiên

    for so, dong in enumerate(text.splitlines(), 1):
        if RE_TIEU_DE.match(dong):
            mien_tru = any(t in dong.lower() for t in TIEU_DE_MIEN_TRU)

        # TEN
        if re.search(r"\bKGS\b", RE_BACKTICK.sub("", dong)):
            loi.append(Loi(so, "TEN", "dùng tên BigFortune thay cho KGS"))

        # CAM
        thap = dong.lower()
        for c in CUM_AWS:
            if c in thap:
                loi.append(Loi(so, "CAM", f"cụm cấm: '{c}'"))
        if not mien_tru:
            for c in CUM_TINH_NANG:
                if c in thap:
                    loi.append(Loi(so, "CAM", f"cụm cấm: '{c}'"))

        # NGUON
        m = RE_CHU_NGUON.search(RE_BACKTICK.sub("", dong))  # chú trong backtick là ví dụ
        if m:
            than = RE_CHU_NGUON.sub("", dong)
            for ma in [x.strip() for x in m.group(1).split(",") if x.strip()]:
                if ma not in nguon:
                    loi.append(Loi(so, "NGUON", f"mã nguồn không có trong NGUON.md: {ma}"))
                elif not re.search(r"(?<![\d.,])" + re.escape(nguon[ma]) + r"(?!\d|[.,]\d)", than):
                    loi.append(Loi(so, "NGUON", f"câu không chứa giá trị đăng ký của {ma} ({nguon[ma]})"))

        # CU
        for c in RE_CU.finditer(dong):
            loi.append(Loi(so, "CU", f"tham chiếu kiểu cũ: '{c.group(0)}'"))

        # HINH
        d = RE_DINH_NGHIA.match(dong)
        phan_con_lai = dong
        if d:
            nhan = f"{d.group(1)} {d.group(2)}.{d.group(3)}"
            dinh_nghia.setdefault(nhan, so)
            phan_con_lai = dong[d.end():]
        for n in RE_NHAC.finditer(phan_con_lai):
            nhac_dau.setdefault(f"{n.group(1)} {n.group(2)}.{n.group(3)}", so)

        # BIMAT
        for p in BI_MAT:
            if p.search(dong):
                loi.append(Loi(so, "BIMAT", "nghi lộ khoá/mật khẩu"))
                break

    for nhan, so in dinh_nghia.items():
        if nhan not in nhac_dau or nhac_dau[nhan] > so:
            loi.append(Loi(so, "HINH", f"{nhan} được định nghĩa nhưng chưa được nhắc trước đó"))
    for nhan, so in nhac_dau.items():
        if nhan not in dinh_nghia:
            loi.append(Loi(so, "HINH", f"{nhan} được nhắc nhưng không có chú thích định nghĩa"))

    loi.sort(key=lambda x: x.dong)
    return loi


def main(argv) -> int:
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    nguon = doc_nguon()
    co_loi = False
    tong_tu = 0
    for ten in argv:
        text = Path(ten).read_text(encoding="utf-8")
        tong_tu += len(text.split())
        for l in kiem_tra_van_ban(text, ten, nguon):
            print(f"{ten}:{l.dong}: [{l.ma}] {l.thong_diep}")
            co_loi = True
    print(f"~{round(tong_tu / 350)} trang")
    return 1 if co_loi else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
