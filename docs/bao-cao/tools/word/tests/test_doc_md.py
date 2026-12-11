from pathlib import Path

import pytest

from doc_md import LoiCuPhap, doc_chuoi, doc_tep

BAO_CAO = Path(__file__).resolve().parents[3]
TEP_BAO_CAO = ["phan-dau.md", "tom-tat.md", "mo-dau.md", "chuong-1.md", "chuong-2.md", "chuong-3.md",
               "chuong-4.md", "chuong-5.md", "ket-luan.md", "tham-khao.md", "phu-luc.md"]


def chu(k):
    return "".join(r.text for r in k.chu)


def test_bo_ghi_chu_va_phan_khong_in():
    k = doc_chuoi("A <!-- nguon: X --> b.\n\n<!-- KHÔNG IN: BẮT ĐẦU (x) -->\n\nBí mật\n\n"
                  "<!-- KHÔNG IN: KẾT THÚC -->\n\nCuối")
    assert [chu(x) for x in k] == ["A b.", "Cuối"]


def test_khong_in_khong_dong_thi_bao_loi():
    with pytest.raises(LoiCuPhap, match="KHÔNG IN"):
        doc_chuoi("<!-- KHÔNG IN: BẮT ĐẦU -->\n\nx")


def test_chu_thich_bang_hinh():
    k = doc_chuoi("**Bảng 4.3.** So sánh\n\n**Hình A.12.** Sơ đồ\n\n**Đoạn mã 4.1.** Lõi (`a.cs`)")
    assert [(x.loai, x.kieu, x.so) for x in k] == [
        ("chu_thich", "Bảng", "4.3"), ("chu_thich", "Hình", "A.12"), ("chu_thich", "Đoạn mã", "4.1")]
    assert chu(k[0]) == "So sánh"


def test_run_long_nhau():
    r = doc_chuoi("Một **đậm `ma_x`** và *nghiêng*")[0].chu
    assert [(x.text, x.dam, x.nghieng, x.ma) for x in r] == [
        ("Một ", False, False, False), ("đậm ", True, False, False), ("ma_x", True, False, True),
        (" và ", False, False, False), ("nghiêng", False, True, False)]


def test_sao_trong_ma_la_chu_thuong():
    assert chu(doc_chuoi("tệp `nfr-*` và `**`")[0]) == "tệp nfr-* và **"


def test_dinh_dang_khong_dong_thi_bao_loi():
    with pytest.raises(LoiCuPhap):
        doc_chuoi("một **đậm")


def test_o_bang_co_ky_tu_dung_trong_ma():
    b = doc_chuoi("| a | b |\n|---|---|\n| `x \\| y` | 2 |")[0]
    assert len(b.hang[0]) == 2
    assert b.hang[0][0][0].text == "x | y"


def test_hang_bang_thieu_o_thi_bao_loi():
    with pytest.raises(LoiCuPhap, match=":3:"):
        doc_chuoi("| a | b |\n|---|---|\n| 1 |")


def test_nguon_bang_ma_cong_thuc_chan_trang():
    k = doc_chuoi("*(Nguồn: Tác giả, 2026)*\n\n```csharp\nvar a = 1;\n\n  b();\n```\n\n"
                  "$$x = 1 \\qquad (4.1)$$\n\nkho `kgs/`[^k].\n\n[^k]: Chú thích.")
    assert [x.loai for x in k] == ["nguon_bang", "ma", "cong_thuc", "doan", "chan_trang"]
    assert k[1].dong_ma == ["var a = 1;", "", "  b();"]
    assert (k[2].latex, k[2].so) == ("x = 1", "4.1")
    assert [r.chan for r in k[3].chu if r.chan] == ["k"]


def test_danh_sach_va_de_muc():
    k = doc_chuoi("## 1.1. A\n\n- một\n- hai\n\n1. ba\n2. bốn")
    assert [x.loai for x in k] == ["de_muc", "gach", "gach", "so", "so"]
    assert (k[0].cap, k[4].so) == (2, 2)


def test_cu_phap_la_thi_bao_loi():
    with pytest.raises(LoiCuPhap, match=":1:"):
        doc_chuoi("<div>la</div>")
    with pytest.raises(LoiCuPhap):
        doc_chuoi("xem [đây](http://x)")


@pytest.mark.parametrize("s", [
    "| a | b |\n|---|---|\n| x | hai", "| a | b\n|---|---|\n| x | y |", "+ mục", "* mục", "1) mục", "chữ ~~gạch~~",
    "a | b\n---|---\n1 | 2", "3. ba\n4. bốn", "1. một\n3. ba",
])
def test_khong_am_tham_mat_hoac_in_nguyen_cu_phap_la(s):
    with pytest.raises(LoiCuPhap):
        doc_chuoi(s)


@pytest.mark.parametrize("ten", TEP_BAO_CAO)
def test_doc_duoc_moi_tep_that(ten):
    assert doc_tep(BAO_CAO / ten)
