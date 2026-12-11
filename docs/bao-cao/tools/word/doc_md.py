"""Đọc bản thảo Markdown của báo cáo thành danh sách khối để dựng Word.

Chỉ nhận đúng các cấu trúc bản thảo đang dùng. Gặp cấu trúc lạ thì ném LoiCuPhap kèm
tệp và dòng, để không bao giờ âm thầm bỏ mất chữ.
"""
from __future__ import annotations

import re
from dataclasses import dataclass, field
from pathlib import Path


class LoiCuPhap(ValueError):
    pass


@dataclass
class Run:
    text: str
    dam: bool = False
    nghieng: bool = False
    ma: bool = False
    latex: bool = False
    chan: str | None = None


@dataclass
class Khoi:
    loai: str
    dong: int
    chu: list[Run] = field(default_factory=list)
    cap: int = 0
    so: int | str | None = None
    bac: int = 0
    kieu: str = ""
    cot: list[list[Run]] = field(default_factory=list)
    hang: list[list[list[Run]]] = field(default_factory=list)
    duong_dan: str = ""
    ngon_ngu: str = ""
    dong_ma: list[str] = field(default_factory=list)
    latex: str = ""
    khoa: str = ""


RE_MO = re.compile(r"<!--\s*KHÔNG IN: BẮT ĐẦU.*?-->", re.S)
RE_DONG = re.compile(r"<!--\s*KHÔNG IN: KẾT THÚC\s*-->")
RE_GHI_CHU = re.compile(r"[ \t]*<!--.*?-->", re.S)
RE_DE_MUC = re.compile(r"^(#{1,6})\s+(.+?)\s*$")
RE_CHU_THICH = re.compile(r"^\*\*(Bảng|Hình|Đoạn mã) ([A-Z]|\d+)\.(\d+)\.\*\*\s+(.+)$")
RE_HINH = re.compile(r"^!\[[^\]]*\]\(([^)\s]+)\)$")
RE_CONG_THUC = re.compile(r"^\$\$(.+?)\s*\\qquad\s*\((\d+\.\d+)\)\$\$$")
RE_CHAN = re.compile(r"^\[\^(\w+)\]:\s+(.+)$")
RE_GACH = re.compile(r"^(\s*)- (.+)$")
RE_SO = re.compile(r"^(\d+)\. (.+)$")
RE_KE_BANG = re.compile(r"^\|(\s*:?-+:?\s*\|)+$")
RE_LA = re.compile(r"^\s*(?:[+*]\s|\d+\)\s)|^[^`]*\s\|\s")   # danh sách kiểu khác, bảng không có | ở đầu
RE_HTML = re.compile(r"</?[A-Za-z][^>]*>")
RE_MANH = re.compile(r"`([^`]+)`|\$([^$]+)\$|\[\^(\w+)\]|(\*\*)|(\*)")


def _xoa_giu_dong(m: re.Match) -> str:
    return "\n" * m.group(0).count("\n")


def _bo_khong_in(s: str, ten: str) -> str:
    while (mo := RE_MO.search(s)) is not None:
        dong = RE_DONG.search(s, mo.end())
        if dong is None:
            n = s.count("\n", 0, mo.start()) + 1
            raise LoiCuPhap(f"{ten}:{n}: dấu KHÔNG IN không có chỗ kết thúc")
        doan = s[mo.start():dong.end()]
        s = s[:mo.start()] + "\n" * doan.count("\n") + s[dong.end():]
    if (thua := RE_DONG.search(s)) is not None:
        n = s.count("\n", 0, thua.start()) + 1
        raise LoiCuPhap(f"{ten}:{n}: dấu KHÔNG IN kết thúc mà không có chỗ bắt đầu")
    return s


def doc_run(s: str, noi: str) -> list[Run]:
    """Tách một đoạn chữ thành các mảnh có định dạng."""
    kq: list[Run] = []
    dam = nghieng = False

    def them(t: str, **kw) -> None:
        if t:
            kq.append(Run(t, dam, nghieng, **kw))

    def chu_thuong(t: str) -> None:
        if RE_HTML.search(t):
            raise LoiCuPhap(f"{noi}: thẻ HTML không hỗ trợ: {t.strip()[:60]}")
        if "](" in t:
            raise LoiCuPhap(f"{noi}: liên kết Markdown không hỗ trợ: {t.strip()[:60]}")
        if "~~" in t:
            raise LoiCuPhap(f"{noi}: chữ gạch ngang không hỗ trợ: {t.strip()[:60]}")
        if "`" in t or "$" in t:
            raise LoiCuPhap(f"{noi}: dấu ` hoặc $ không đóng: {t.strip()[:60]}")
        them(t)

    vi_tri = 0
    for m in RE_MANH.finditer(s):
        chu_thuong(s[vi_tri:m.start()])
        vi_tri = m.end()
        if m.group(1) is not None:
            them(m.group(1), ma=True)
        elif m.group(2) is not None:
            them(m.group(2), latex=True)
        elif m.group(3) is not None:
            kq.append(Run("", chan=m.group(3)))
        elif m.group(4):
            dam = not dam
        else:
            nghieng = not nghieng
    chu_thuong(s[vi_tri:])
    if dam or nghieng:
        raise LoiCuPhap(f"{noi}: dấu * không đóng: {s.strip()[:60]}")
    return kq


def _tach_o(dong: str, noi: str) -> list[str]:
    dong = dong.strip()
    if len(dong) < 2 or not dong.endswith("|") or dong.endswith("\\|"):
        raise LoiCuPhap(f"{noi}: hàng bảng thiếu dấu | ở cuối: {dong[:60]}")
    trong = dong[1:-1]
    return [o.replace("\\|", "|").strip() for o in re.split(r"(?<!\\)\|", trong)]


def _la_dong_khoi(d: str) -> bool:
    """Dòng mở một khối khác, nên không nối vào đoạn đang đọc."""
    return bool(RE_DE_MUC.match(d) or RE_HINH.match(d) or RE_CHAN.match(d) or RE_GACH.match(d)
                or RE_SO.match(d) or d.startswith(("|", "```", "$$", ">")))


def doc_chuoi(s: str, ten: str = "<chuỗi>") -> list[Khoi]:
    s = _bo_khong_in(s.replace("\r\n", "\n").lstrip("﻿"), ten)
    dongs = RE_GHI_CHU.sub(_xoa_giu_dong, s).split("\n")
    kq: list[Khoi] = []
    i = 0
    while i < len(dongs):
        d, n = dongs[i].rstrip(), i + 1
        noi = f"{ten}:{n}"
        if not d.strip():
            i += 1
        elif d.startswith("```"):
            ma = []
            i += 1
            while i < len(dongs) and dongs[i].rstrip() != "```":
                ma.append(dongs[i].rstrip())
                i += 1
            if i == len(dongs):
                raise LoiCuPhap(f"{noi}: khối mã không đóng")
            kq.append(Khoi("ma", n, ngon_ngu=d[3:], dong_ma=ma))
            i += 1
        elif m := RE_DE_MUC.match(d):
            kq.append(Khoi("de_muc", n, doc_run(m.group(2), noi), cap=len(m.group(1))))
            i += 1
        elif m := RE_HINH.match(d):
            kq.append(Khoi("hinh", n, duong_dan=m.group(1)))
            i += 1
        elif d.startswith("$$"):
            if not (m := RE_CONG_THUC.match(d)):
                raise LoiCuPhap(f"{noi}: công thức phải có dạng $$… \\qquad (C.N)$$")
            kq.append(Khoi("cong_thuc", n, latex=m.group(1), so=m.group(2)))
            i += 1
        elif m := RE_CHAN.match(d):
            kq.append(Khoi("chan_trang", n, doc_run(m.group(2), noi), khoa=m.group(1)))
            i += 1
        elif d.startswith("|"):
            if i + 1 >= len(dongs) or not RE_KE_BANG.match(dongs[i + 1].strip()):
                raise LoiCuPhap(f"{noi}: bảng thiếu dòng kẻ dưới tiêu đề")
            cot = [doc_run(o, noi) for o in _tach_o(d, noi)]
            b = Khoi("bang", n, cot=cot)
            i += 2
            while i < len(dongs) and dongs[i].startswith("|"):
                o = _tach_o(dongs[i], f"{ten}:{i + 1}")
                if len(o) != len(cot):
                    raise LoiCuPhap(f"{ten}:{i + 1}: hàng có {len(o)} ô, tiêu đề có {len(cot)}")
                b.hang.append([doc_run(x, f"{ten}:{i + 1}") for x in o])
                i += 1
            kq.append(b)
        elif m := RE_GACH.match(d):
            kq.append(Khoi("gach", n, doc_run(m.group(2), noi), bac=len(m.group(1)) // 2))
            i += 1
        elif m := RE_SO.match(d):
            mong = kq[-1].so + 1 if kq and kq[-1].loai == "so" else 1
            if int(m.group(1)) != mong:   # Word tự đánh số từ 1, nên số khác sẽ bị đổi
                raise LoiCuPhap(f"{noi}: danh sách đánh số phải là {mong}, gặp {m.group(1)}")
            kq.append(Khoi("so", n, doc_run(m.group(2), noi), so=int(m.group(1))))
            i += 1
        elif re.fullmatch(r"\*{4,}", d.strip()):
            kq.append(Khoi("doan", n, [Run(d.strip())]))
            i += 1
        elif d.startswith((">", "---", "    ")) or RE_LA.match(d):
            raise LoiCuPhap(f"{noi}: cấu trúc không hỗ trợ: {d[:60]}")
        else:
            gop = [d.strip()]
            i += 1
            while i < len(dongs) and dongs[i].strip() and not _la_dong_khoi(dongs[i]):
                gop.append(dongs[i].strip())
                i += 1
            kq.append(_doan(" ".join(gop), n, noi))
    return kq


def _doan(s: str, n: int, noi: str) -> Khoi:
    if m := RE_CHU_THICH.match(s):
        return Khoi("chu_thich", n, doc_run(m.group(4), noi), kieu=m.group(1),
                    so=f"{m.group(2)}.{m.group(3)}")
    chu = doc_run(s, noi)
    if s.startswith("*(") and s.endswith(")*") and all(r.nghieng for r in chu):
        return Khoi("nguon_bang", n, chu)
    return Khoi("doan", n, chu)


def doc_tep(path: Path) -> list[Khoi]:
    path = Path(path)
    return doc_chuoi(path.read_text(encoding="utf-8"), path.name)
