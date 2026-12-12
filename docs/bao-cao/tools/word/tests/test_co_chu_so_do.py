import xml.etree.ElementTree as ET

from co_chu_so_do import co_chu_in, khac_nhau


def trang(*o):
    g = "".join(o)
    return ET.fromstring(f'<diagram name="x"><mxGraphModel><root>{g}</root></mxGraphModel></diagram>')


def nut(i, v):
    return f'<mxCell id="{i}" vertex="1" value="{v}"/>'


def canh(i, a, b, v=""):
    return f'<mxCell id="{i}" edge="1" source="{a}" target="{b}" value="{v}"/>'


def test_co_chu_in():
    assert round(co_chu_in(13, 1802, 962, ngang=False), 1) == 3.2
    assert round(co_chu_in(13, 1082, 511, ngang=True), 1) == 8.2


def test_chi_ngat_dong_khac_thi_coi_nhu_giong():
    a = trang(nut("a", "Tìm &lt;b&gt;nhà&lt;/b&gt;&lt;br&gt;ngay"), nut("b", "B"), canh("e", "a", "b", "có"))
    b = trang(nut("a", "Tìm &lt;b&gt;nhà&lt;/b&gt; ngay"), nut("b", "B"), canh("e", "a", "b", "có"))
    assert khac_nhau(a, b) == []


def test_ngat_giua_tu_bang_khoang_trang_rong_0():
    a = trang(nut("a", "GET /api/tin"))
    assert khac_nhau(a, trang(nut("a", "GET /api/&amp;#8203;&lt;br&gt;tin"))) == []
    assert khac_nhau(a, trang(nut("a", "GET /api/&lt;br&gt;tin")))


def test_bat_doi_nhan_doi_chieu_va_mat_nut():
    a = trang(nut("a", "A"), nut("b", "B"), canh("e", "a", "b"))
    assert khac_nhau(a, trang(nut("a", "A2"), nut("b", "B"), canh("e", "a", "b")))
    assert khac_nhau(a, trang(nut("a", "A"), nut("b", "B"), canh("e", "b", "a")))
    assert khac_nhau(a, trang(nut("a", "A"), nut("b", "B")))
