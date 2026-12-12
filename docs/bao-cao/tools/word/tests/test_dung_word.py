import re

import pytest
from docx.oxml.ns import qn

from dung_word import dung, ten_moi
from docx import Document


@pytest.fixture(scope="module")
def tai_lieu(tmp_path_factory):
    return Document(dung(tmp_path_factory.mktemp("w") / "x.docx"))


def vung_so(d):
    kq = []
    for s in d.sections:
        pg = s._sectPr.find(qn("w:pgNumType"))
        v = None if pg is None else (pg.get(qn("w:fmt")), pg.get(qn("w:start")))
        if v and v[1] is None:
            assert kq[-1][0] == v[0]
            continue
        if not kq or kq[-1] != v:
            kq.append(v)
    return kq


def ma_truong(d):
    return [t.text.strip() for t in d.element.body.iter(qn("w:instrText"))]


def dem(d, kieu):
    return sum(p.style.name == kieu for p in d.paragraphs)


def test_bon_vung_so_trang(tai_lieu):
    assert vung_so(tai_lieu) == [None, ("lowerRoman", "1"), ("decimal", "1"), None]


def test_muc_luc_va_danh_muc_la_truong_word(tai_lieu):
    m = ma_truong(tai_lieu)
    assert any(x.startswith('TOC \\o "1-4"') and "\\u" in x and "\\n 4-4" in x for x in m)
    assert any('\\c "Bang"' in x for x in m) and any('\\c "Hinh"' in x for x in m)
    assert tai_lieu.styles["TenPhuLuc"].element.pPr.find(qn("w:outlineLvl")).get(qn("w:val")) == "3"


def test_so_hinh_bang_do_word_danh(tai_lieu):
    m = ma_truong(tai_lieu)
    assert (m.count("SEQ Bang \\* ARABIC \\s 1"), m.count("SEQ Hinh \\* ARABIC \\s 1")) == (22, 23)


def test_du_hinh_bang_than_bai(tai_lieu):
    assert (dem(tai_lieu, "TenBang"), dem(tai_lieu, "TenHinh")) == (22, 23)
    assert len(tai_lieu.inline_shapes) == 23 + 59 + 2


def test_du_dau_moc(tai_lieu):
    ten = {b.get(qn("w:name")) for b in tai_lieu.element.body.iter(qn("w:bookmarkStart"))}
    assert {"BM_PhanDau", "BM_MoDau", "BM_PhuLuc", "BM_Het"} <= ten


def test_bia_theo_bm07(tai_lieu):
    p = [x for x in tai_lieu.paragraphs if x.text.strip()][:12]
    co = [(x.text, x.runs[0].font.size.pt) for x in p]
    assert co[0] == ("TRƯỜNG ĐẠI HỌC THỦ DẦU MỘT", 16) and co[1] == ("VIỆN CÔNG NGHỆ SỐ", 16)
    assert co[3] == ("ĐỒ ÁN TỐT NGHIỆP", 20) and co[4][1] == 14 and co[5][1] == 14
    assert [c for _, c in co[6:12]] == [13] * 6 and co[11][0].startswith("Thành phố Hồ Chí Minh")
    assert all(r.font.bold for x in p for r in x.runs)


def test_ten_de_tai_khong_tach_bat_dong_san(tai_lieu):
    ten = [p.text for p in tai_lieu.paragraphs if p.text.startswith("XÂY DỰNG NỀN TẢNG")]
    assert len(ten) == 2 and all("BẤT\xa0ĐỘNG\xa0SẢN\xa0BIGFORTUNE" in t for t in ten)


def test_khong_in_danh_muc_liet_ke_tay(tai_lieu):
    assert not [t for t in tai_lieu.tables if t.rows[0].cells[0].text in ("Số bảng", "Số hình", "Tài liệu (APA)")]


def test_tai_lieu_tham_khao(tai_lieu):
    tl = [p for p in tai_lieu.paragraphs if p.style.name == "TaiLieu"]
    assert len(tl) > 20 and any(p.text.startswith("Quốc hội. (2023)") for p in tl)
    assert not any("Đã kiểm" in p.text or "Trích trong" in p.text for p in tl)


def test_cho_trong_to_vang(tai_lieu):
    r = [r for p in tai_lieu.paragraphs for r in p.runs if "SINH VIÊN BỔ SUNG" in r.text]
    assert len(r) >= 7 and all(x.font.highlight_color for x in r)


def test_khong_ghi_de_ban_da_giao(tmp_path):
    assert ten_moi(tmp_path).name == "BaoCao_BigFortune_v1.docx"
    (tmp_path / "BaoCao_BigFortune_v1.docx").write_bytes(b"x")
    (tmp_path / "BaoCao_BigFortune_v10.docx").write_bytes(b"x")
    assert ten_moi(tmp_path).name == "BaoCao_BigFortune_v11.docx"


def test_ten_chuong(tai_lieu):
    h = [p.text for p in tai_lieu.paragraphs if p.style.name == "Heading 1"]
    assert len(h) == 8 and all(x == x.upper() for x in h)
    assert [x for x in h if re.match(r"CHƯƠNG \d: ", x)] == h[1:6]
