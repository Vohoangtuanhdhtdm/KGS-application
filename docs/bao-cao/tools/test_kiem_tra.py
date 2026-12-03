# docs/bao-cao/tools/test_kiem_tra.py
from kiem_tra import kiem_tra_van_ban
NG = {"AVM_MDAPE": "17,44%"}
def ma(text): return [l[1] for l in kiem_tra_van_ban(text, "x.md", NG)]

def test_ten_kgs_ngoai_backtick(): assert "TEN" in ma("Hệ thống KGS cho phép…")
def test_ten_kgs_trong_backtick_hop_le(): assert ma("Thư mục `kgs-api/` chứa API.") == []
def test_cum_cam(): assert "CAM" in ma("Hệ thống hỗ trợ tìm kiếm ngữ nghĩa.")
def test_cum_cam_bien_the(): assert "CAM" in ma("BigFortune đã được triển khai trên AWS.")
def test_cum_cam_duoc_phep_o_huong_phat_trien():
    assert ma("## Hướng phát triển\nBổ sung tìm kiếm vector.") == []
def test_aws_khong_mien_tru_o_huong_phat_trien():
    assert "CAM" in ma("## Hướng phát triển\nHệ thống đang vận hành trên AWS.")
def test_so_co_nguon(): assert ma("MdAPE đạt 17,44% <!-- nguon: AVM_MDAPE -->") == []
def test_so_bien_trai(): assert "NGUON" in ma("Giá 117,44% <!-- nguon: AVM_MDAPE -->")
def test_so_bien_phai(): assert "NGUON" in ma("Giá 17,445% <!-- nguon: AVM_MDAPE -->")
def test_so_khong_co_nguon(): assert "NGUON" in ma("MdAPE đạt 17,5% <!-- nguon: AVM_MDAPE -->")
def test_ma_nguon_la(): assert "NGUON" in ma("Con số 3 <!-- nguon: KHONG_CO -->")
def test_hinh_nhac_truoc_dinh_nghia():
    assert ma("Như Hình 2.1 cho thấy.\n\n**Hình 2.1.** Ca sử dụng tổng quát") == []
def test_hinh_khong_duoc_nhac(): assert "HINH" in ma("**Hình 2.1.** Ca sử dụng tổng quát")
def test_tham_chieu_kieu_cu(): assert "CU" in ma("Xem Hình 2.19c.")
def test_bi_mat(): assert "BIMAT" in ma("key = gsk_ABCDEFGHIJKLMNOPQRSTUV")
def test_so_bien_phai_thap_phan():
    assert "NGUON" in [l[1] for l in kiem_tra_van_ban("Có 24,5 triệu <!-- nguon: X -->", "x.md", {"X": "24"})]
def test_so_bien_phai_nghin():
    assert "NGUON" in [l[1] for l in kiem_tra_van_ban("Đạt 3.000.000 vòng <!-- nguon: Y -->", "x.md", {"Y": "3.000"})]
def test_so_cuoi_cau():
    assert kiem_tra_van_ban("Có 24 controller. <!-- nguon: X -->", "x.md", {"X": "24"}) == []
