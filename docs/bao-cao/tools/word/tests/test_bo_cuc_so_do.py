import xml.etree.ElementTree as ET

import pytest

from bo_cuc_so_do import ap_dung


def trang():
    return ET.fromstring(
        '<diagram name="x"><mxGraphModel><root><mxCell id="0"/><mxCell id="1" parent="0"/>'
        '<mxCell id="k" vertex="1" parent="1" style="swimlane;fontSize=14;" value="K"><mxGeometry x="9" y="9" width="90" height="40"/></mxCell>'
        '<mxCell id="k1" vertex="1" parent="k" style="text;fontSize=14;" value="a"><mxGeometry y="28" width="90" height="12"/></mxCell>'
        '<mxCell id="e" edge="1" source="k" target="k" style="exitX=1;exitY=0.5;" value="v"><mxGeometry relative="1" x="0.5" as="geometry">'
        '<mxPoint x="4" y="5" as="offset"/><Array as="points"><mxPoint x="1" y="2"/></Array></mxGeometry></mxCell>'
        '<mxCell id="l" vertex="1" parent="e" style="edgeLabel;fontSize=13;" value="1"><mxGeometry x="-0.8" relative="1"/></mxCell>'
        '</root></mxGraphModel></diagram>')


def o(t, i):
    return next(m for m in t.iter("mxCell") if m.get("id") == i)


def test_con_cua_lop_theo_be_rong_cha_va_nhan_canh_giu_nguyen():
    t = trang()
    ap_dung(t, dict(o={"k": (0, 0, 60, 40)}, canh={}))
    assert o(t, "k1").find("mxGeometry").get("width") == "60" and o(t, "k1").find("mxGeometry").get("y") == "28"
    assert o(t, "l").find("mxGeometry").get("x") == "-0.8"
    assert "fontSize=13" in o(t, "k").get("style")


def test_canh_dat_lai_diem_gay_va_lech_nhan():
    t = trang()
    ap_dung(t, dict(o={"k": (0, 0, 60, 40)}, canh={"e": ({"exitX": 0}, [(7, 8)], (0.2, 0), (-30, 1))}))
    g = o(t, "e").find("mxGeometry")
    assert "exitX=0;" in o(t, "e").get("style") and g.get("x") == "0.2"
    assert [(p.get("as"), p.get("x"), p.get("y")) for p in g.iter("mxPoint")] == [("offset", "-30", "1"), (None, "7", "8")]


def test_tuan_tu_doi_truc_x_va_gian_y():
    t = ET.fromstring(
        '<diagram name="x"><mxGraphModel><root><mxCell id="1"/>'
        '<mxCell id="dau" vertex="1" parent="1" value="A"><mxGeometry x="50" y="10" width="100" height="30"/></mxCell>'
        '<mxCell id="kh" vertex="1" parent="1" value="B"><mxGeometry x="95" y="90" width="10" height="60"/></mxCell>'
        '<mxCell id="e" edge="1" parent="1" value="v"><mxGeometry relative="1"><mxPoint x="105" y="100" as="sourcePoint"/>'
        '<mxPoint x="295" y="120" as="targetPoint"/></mxGeometry></mxCell></root></mxGraphModel></diagram>')
    ap_dung(t, dict(x={100: 60, 300: 200}, y=[(110, 20)], rong={"dau": 40}, o={}, canh={}))
    hinh = lambda i: [float(o(t, i).find("mxGeometry").get(k)) for k in ("x", "y", "width", "height")]
    assert hinh("dau") == [40, 10, 40, 30]
    assert hinh("kh") == [55, 90, 10, 80]
    assert [(float(p.get("x")), float(p.get("y"))) for p in o(t, "e").iter("mxPoint")] == [(65, 100), (195, 140)]


def test_thieu_vi_tri_thi_bao_loi():
    with pytest.raises(SystemExit, match="k"):
        ap_dung(trang(), dict(o={}, canh={}))
