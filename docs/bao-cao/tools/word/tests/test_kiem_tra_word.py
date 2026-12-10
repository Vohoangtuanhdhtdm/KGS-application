import pytest
from docx import Document

from doc_md import doc_chuoi
from khoi import them_khoi
from kiem_tra_word import kiem_tra
from kieu import tao_tai_lieu

MD = ("# CHƯƠNG 1. Thử\n\nĐoạn một có `ma/dai/lam/duong/dan/rat/dai.cs` và $1-\\alpha$.\n\n**Bảng 1.1.** Tên\n\n"
      "| a | b |\n|---|---|\n| x | y |\n\nĐoạn cuối[^k].\n\n[^k]: Chú thích.")


def tep(tmp_path, them=None, sua=None):
    d = tao_tai_lieu()
    them_khoi(d, doc_chuoi(MD))
    if them:
        d.add_paragraph(them)
    if sua:
        sua(d)
    f = tmp_path / "a.docx"
    d.save(f)
    return f


def ma_loi(f, **kw):
    return [m for m, _ in kiem_tra(f, [doc_chuoi(MD)], than_bai=kw.get("than_bai", 60))[0]]


def test_tep_sach(tmp_path):
    assert ma_loi(tep(tmp_path)) == []


@pytest.mark.parametrize("chu", [
    "<!-- nguon: X -->", "**đậm**", "](hinh/a.png)", "KHÔNG IN", "$$", "[^kgs]", "nguon: AVM",
    "Error! Bookmark not defined.", "Lỗi! Thẻ đánh dấu không được xác định.", "Nhấn F9 để cập nhật"])
def test_bat_ky_hieu_thua(tmp_path, chu):
    assert "KY_HIEU" in ma_loi(tep(tmp_path, them=chu))


def test_bat_thieu_chu(tmp_path):
    def bo(d):
        p = next(p for p in d.paragraphs if p.text.startswith("Đoạn một"))
        p._p.getparent().remove(p._p)
    assert "THIEU_CHU" in ma_loi(tep(tmp_path, sua=bo))


def test_bat_thieu_o_bang(tmp_path):
    def bo(d):
        d.tables[0].rows[1].cells[1].paragraphs[0].runs[0].text = "khác"
    assert "THIEU_CHU" in ma_loi(tep(tmp_path, sua=bo))


def test_bat_so_trang_ngoai_khoang(tmp_path):
    f = tep(tmp_path)
    assert "SO_TRANG" in ma_loi(f, than_bai=71) and "SO_TRANG" in ma_loi(f, than_bai=49)
    assert ma_loi(f, than_bai=50) == ma_loi(f, than_bai=70) == []


def test_bat_phong_la(tmp_path):
    def doi(d):
        d.paragraphs[1].runs[0].font.name = "Calibri"
    assert "PHONG" in ma_loi(tep(tmp_path, sua=doi))


def test_cho_trong_chi_canh_bao(tmp_path):
    f = tep(tmp_path, them="[SINH VIÊN BỔ SUNG: x]")
    loi, canh_bao = kiem_tra(f, [doc_chuoi(MD)], than_bai=60)
    assert loi == [] and canh_bao == ["[SINH VIÊN BỔ SUNG: x]"]


def test_hang_sao_tren_bia_khong_phai_loi(tmp_path):
    assert ma_loi(tep(tmp_path, them="***********")) == []
