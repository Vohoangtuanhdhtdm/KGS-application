"""Kiểm thử bổ sung cho các yêu cầu phi chức năng (Chương 5) trên môi trường đánh giá.

Phạm vi: NFR-03 (giới hạn tần suất), NFR-04 (xoay vòng token làm mới), NFR-05 (phân quyền
quản trị), NFR-08 (dịch vụ định giá không phản hồi), NFR-11 (gửi duyệt đồng thời), NFR-13
(thông điệp lỗi tiếng Việt, cập nhật thời gian thực qua SignalR), và chạy lại TC-07 (đăng ký khi
gửi thư lỗi) sau bản sửa ở PR #82.

Môi trường: CSDL `bigfortune_eval` (dựng bằng `dung_csdl_danh_gia.py`), API bản Release trên cổng
5298 do chính script này khởi động và dừng. Script:
- từ chối chạy nếu cổng 5298 đã có tiến trình lắng nghe; kiểm tên CSDL trước mỗi lệnh ghi SQL;
- trỏ SMTP về `127.0.0.1:1` (mọi thư gửi đi thất bại tại chỗ, không có hộp thư thật);
- trỏ `Valuation:BaseUrl` về một máy chủ "hố đen" cục bộ do script mở (nhận kết nối, không trả lời)
  để kiểm thời gian chờ của dịch vụ định giá; không khởi động dịch vụ ML;
- tạo tài khoản kiểm thử `nfr-*@bigfortune.test` qua điểm cuối đăng ký, mật khẩu ngẫu nhiên chỉ
  nằm trong bộ nhớ; tài khoản quản trị tự sinh qua `SeedAdmin` (mật khẩu ngẫu nhiên, không ghi);
- ảnh tin kiểm thử được chèn bằng SQL (một dòng `ListingImages` trỏ URL `example.invalid`) thay vì
  tải lên Cloudinary, để không gọi dịch vụ bên thứ ba;
- không in và không ghi token, mật khẩu, chuỗi kết nối.
Khi kết thúc (kể cả khi lỗi) chỉ dừng PID của API do script khởi động.

Dùng: python kiem_thu_nfr.py   (ghi so-lieu/kiem-thu-nfr.json và so-lieu/kiem-thu-nfr.md)
"""
import base64
import json
import os
import secrets
import socket
import string
import struct
import subprocess
import sys
import tempfile
import threading
import time
import urllib.error
import urllib.parse
import urllib.request
from pathlib import Path

GOC = Path(__file__).resolve().parents[3]
API_DIR = GOC / "kgs-api" / "kgs-api"
SO_LIEU = GOC / "docs" / "bao-cao" / "so-lieu"
PSQL = os.environ.get("PSQL", r"C:\Program Files\PostgreSQL\18\bin\psql.exe")
DB, CONG = "bigfortune_eval", 5298
URL = f"http://localhost:{CONG}"
LOG = Path(tempfile.gettempdir()) / "bigfortune-eval-nfr-api.log"

cfg = json.loads((API_DIR / "appsettings.Development.json").read_text(encoding="utf-8"))
cs = dict(p.split("=", 1) for p in cfg["ConnectionStrings"]["PostgresDb"].split(";") if "=" in p)
cs["Database"] = DB
cs["Application Name"] = "bigfortune-eval-nfr"
if cs["Database"] != "bigfortune_eval":
    raise SystemExit("Chuỗi kết nối không trỏ bigfortune_eval, dừng.")
CONN = ";".join(f"{k}={v}" for k, v in cs.items())
PENV = dict(os.environ, PGHOST=cs["Host"], PGPORT=cs["Port"], PGUSER=cs["Username"], PGPASSWORD=cs["Password"])

KET_QUA = []          # các ca kiểm thử
NHAT_KY = []          # các bước HTTP (đã loại thông tin xác thực)


def bay_gio():
    return time.strftime("%Y-%m-%d %H:%M:%S")


def sql(q):
    r = subprocess.run([PSQL, "-d", DB, "-tAc", q], env=PENV, capture_output=True, text=True)
    if r.returncode != 0:
        raise RuntimeError(r.stderr.strip()[:300])
    return r.stdout.strip()


def sql_ghi(q):
    if sql("select current_database()") != DB:
        raise SystemExit("Sai CSDL, dừng trước lệnh ghi.")
    return sql(q)


# ---------------------------------------------------------------- HTTP

AN = {"accessToken", "refreshToken", "token", "password"}


def lam_sach(o):
    if isinstance(o, dict):
        return {k: ("<đã ẩn>" if k in AN else lam_sach(v)) for k, v in o.items()}
    if isinstance(o, list):
        return [lam_sach(x) for x in o[:5]]
    return o


def goi(method, path, body=None, tok=None, ghi=True, buoc=""):
    data = json.dumps(body).encode() if body is not None else None
    r = urllib.request.Request(URL + path, data=data, method=method, headers={"Content-Type": "application/json"})
    if tok:
        r.add_header("Authorization", "Bearer " + tok)
    t0 = time.perf_counter()
    try:
        resp = urllib.request.urlopen(r, timeout=60)
        code, headers, raw = resp.status, dict(resp.headers), resp.read()
    except urllib.error.HTTPError as e:
        code, headers, raw = e.code, dict(e.headers), e.read()
    ms = round((time.perf_counter() - t0) * 1000, 1)
    try:
        js = json.loads(raw) if raw else None
    except ValueError:
        js = raw[:200].decode("utf-8", "replace")
    if ghi:
        NHAT_KY.append({"thoi_diem": bay_gio(), "buoc": buoc, "method": method, "path": path.split("?")[0],
                        "http": code, "ms": ms, "retry_after": headers.get("Retry-After"),
                        "body": lam_sach(js) if not isinstance(js, list) else f"<danh sách {len(js)} phần tử>"})
    return code, headers, js, ms


def ghi_ca(ma, nfr, yeu_cau, mong_doi, thuc_te, dat):
    KET_QUA.append({"ma": ma, "nfr": nfr, "thoi_diem": bay_gio(), "yeu_cau": yeu_cau,
                    "mong_doi": mong_doi, "thuc_te": thuc_te, "ket_qua": dat})
    print(f"[{dat}] {ma} {nfr}: {thuc_te}")


def mat_khau():
    return "".join(secrets.choice(string.ascii_letters + string.digits) for _ in range(14)) + "aB1!"


def chi_tiet(js):
    if isinstance(js, dict):
        return js.get("detail") or js.get("message") or js.get("title")
    return js


# ---------------------------------------------------------------- WebSocket + SignalR (stdlib)

class SignalR:
    """Client SignalR tối giản: WebSocket bỏ bước negotiate (giống `lib/realtime.tsx`), giao thức JSON."""

    def __init__(self, tok, ten):
        self.ten, self.su_kien, self.ok = ten, [], False
        self.s = socket.create_connection(("localhost", CONG), timeout=10)
        key = base64.b64encode(secrets.token_bytes(16)).decode()
        q = urllib.parse.urlencode({"access_token": tok})
        self.s.sendall((f"GET /hubs/notifications?{q} HTTP/1.1\r\nHost: localhost:{CONG}\r\n"
                        f"Upgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Key: {key}\r\n"
                        f"Sec-WebSocket-Version: 13\r\n\r\n").encode())
        buf = b""
        while b"\r\n\r\n" not in buf:
            buf += self.s.recv(4096)
        dau, self.du = buf.split(b"\r\n\r\n", 1)
        if b" 101 " not in dau.split(b"\r\n")[0]:
            raise RuntimeError(f"{ten}: bắt tay WebSocket thất bại: {dau.splitlines()[0][:60]!r}")
        self.gui('{"protocol":"json","version":1}\x1e')
        self.s.settimeout(None)
        threading.Thread(target=self._doc, daemon=True).start()
        threading.Thread(target=self._ping, daemon=True).start()

    def gui(self, text):
        p = text.encode()
        mask = secrets.token_bytes(4)
        hdr = bytes([0x81]) + (bytes([0x80 | len(p)]) if len(p) < 126 else bytes([0x80 | 126]) + struct.pack(">H", len(p)))
        self.s.sendall(hdr + mask + bytes(b ^ mask[i % 4] for i, b in enumerate(p)))

    def _nhan(self, n):
        while len(self.du) < n:
            c = self.s.recv(4096)
            if not c:
                raise ConnectionError
            self.du += c
        out, self.du = self.du[:n], self.du[n:]
        return out

    def _doc(self):
        try:
            while True:
                b0, b1 = self._nhan(2)
                n = b1 & 0x7F
                if n == 126:
                    n = struct.unpack(">H", self._nhan(2))[0]
                elif n == 127:
                    n = struct.unpack(">Q", self._nhan(8))[0]
                p = self._nhan(n)
                if b0 & 0x0F != 1:
                    continue
                for m in p.decode().split("\x1e"):
                    if not m:
                        continue
                    js = json.loads(m)
                    if js == {}:
                        self.ok = True
                    elif js.get("type") == 1:
                        self.su_kien.append((time.perf_counter(), js.get("target")))
        except Exception:
            pass

    def _ping(self):
        while True:
            time.sleep(10)
            try:
                self.gui('{"type":6}\x1e')
            except Exception:
                return

    def cho(self, target, sau, giay=10):
        het = time.perf_counter() + giay
        while time.perf_counter() < het:
            for t, ten in self.su_kien:
                if ten == target and t >= sau:
                    return round((t - sau) * 1000, 1)
            time.sleep(0.02)
        return None

    def dong(self):
        try:
            self.s.close()
        except Exception:
            pass


# ---------------------------------------------------------------- máy chủ "hố đen" cho định giá

def mo_ho_den():
    srv = socket.socket()
    srv.bind(("127.0.0.1", 0))
    srv.listen(16)
    giu = []

    def chay():
        while True:
            try:
                c, _ = srv.accept()
                giu.append(c)       # nhận kết nối, không bao giờ trả lời
            except Exception:
                return
    threading.Thread(target=chay, daemon=True).start()
    return srv, srv.getsockname()[1]


# ---------------------------------------------------------------- dữ liệu tin

HCM, Q7, PHUONG = "Thành phố Hồ Chí Minh", "Quận 7", "Phường Tân Phong"
MO_TA = "Phòng trọ kiểm thử yêu cầu phi chức năng, đủ dài để qua kiểm tra mô tả tối thiểu."


def tin(tieu_de, dia_chi, **them):
    b = {"type": 2, "title": tieu_de, "description": MO_TA, "price": 5000000, "rentPaymentCycle": 1,
         "city": HCM, "district": Q7, "ward": PHUONG, "addressDetail": dia_chi,
         "latitude": 10.7305, "longitude": 106.7215, "propertyType": 7, "area": 25}
    b.update(them)
    return b


def them_anh(listing_id):
    sql_ghi('INSERT INTO "ListingImages"("Id","ListingId","File_Url","File_PublicId","SortOrder","CreatedAt") '
            f"VALUES (gen_random_uuid(), '{listing_id}', 'https://example.invalid/kiem-thu-nfr.png', "
            f"'kiem-thu-nfr/{listing_id}', 0, now())")


def gui_dong_thoi(ids, tok):
    rao = threading.Barrier(len(ids))
    kq = [None] * len(ids)

    def mot(i):
        rao.wait()
        kq[i] = goi("POST", f"/api/listings/{ids[i]}/submit", tok=tok, buoc="gửi duyệt đồng thời")
    th = [threading.Thread(target=mot, args=(i,)) for i in range(len(ids))]
    for t in th:
        t.start()
    for t in th:
        t.join()
    return kq


# ---------------------------------------------------------------- các ca

def ca_tc07(ts):
    email, mk = f"nfr-u4-{ts}@bigfortune.test", mat_khau()
    c, _, js, _ = goi("POST", "/api/account/register", {"email": email, "name": "NFR U4", "password": mk,
                                                         "confirmPassword": mk}, buoc="TC-07 đăng ký")
    co_token = isinstance(js, dict) and bool(js.get("accessToken"))
    c2, _, js2, _ = goi("POST", "/api/account/login", {"email": email, "password": mk}, buoc="TC-07 đăng nhập")
    xac_nhan = sql(f"select \"EmailConfirmed\" from \"AspNetUsers\" where \"Email\"='{email}'")
    dat = c == 200 and co_token and c2 == 200
    ghi_ca("TC-07 (chạy lại)", "FR-28", "Đăng ký khi SMTP trỏ về 127.0.0.1:1 (gửi thư thất bại), rồi đăng nhập (API)",
           "200 kèm token truy cập; tài khoản đăng nhập được",
           f"đăng ký {c}, có token truy cập={co_token}; đăng nhập {c2}; EmailConfirmed trong CSDL={xac_nhan}",
           "Đạt" if dat else "Không đạt")
    return js2 if c2 == 200 else js, email, mk


def ca_nfr03(tok_u1):
    codes, retry, body429 = [], None, None
    for i in range(11):
        c, h, js, _ = goi("POST", "/api/listings", tin(f"NFR-03 tin {i + 1}", f"NFR-03 số {i + 1}"), tok_u1,
                          buoc=f"NFR-03 tạo tin lần {i + 1}")
        codes.append(c)
        if c == 429:
            retry, body429 = h.get("Retry-After"), chi_tiet(js)
    c_tim, _, _, _ = goi("GET", "/api/listings/search?type=2&pageSize=1", tok=tok_u1, buoc="NFR-03 tìm kiếm cùng người dùng")
    c_tim_an, _, _, _ = goi("GET", "/api/listings/search?type=2&pageSize=1", buoc="NFR-03 tìm kiếm ẩn danh")
    dat = codes[:10] == [200] * 10 and codes[10] == 429 and retry is not None and c_tim == 200 and c_tim_an == 200
    ghi_ca("NFR-03", "NFR-03", "Một người dùng tạo 11 tin liên tiếp (ngưỡng 10 lần/10 phút); sau đó tìm kiếm",
           "10 lần đầu 200; lần 11 nhận 429 kèm Retry-After; tìm kiếm cùng cửa sổ vẫn 200",
           f"mã trả về: {codes}; Retry-After={retry} giây; thông điệp: \"{body429}\"; tìm kiếm (cùng token) {c_tim}, ẩn danh {c_tim_an}",
           "Đạt" if dat else "Không đạt")


def ca_nfr04(auth_u4, email, mk):
    rt0 = auth_u4["refreshToken"]
    c1, _, js1, _ = goi("POST", "/api/account/refresh", {"refreshToken": rt0}, buoc="NFR-04 làm mới lần 1")
    rt1 = js1.get("refreshToken") if c1 == 200 else None
    c2, _, js2, _ = goi("POST", "/api/account/refresh", {"refreshToken": rt0}, buoc="NFR-04 dùng lại token cũ")
    c3, _, js3, _ = goi("POST", "/api/account/refresh", {"refreshToken": rt1}, buoc="NFR-04 dùng token mới sau khi phát hiện dùng lại")
    dat = c1 == 200 and rt1 and rt1 != rt0 and c2 == 400 and c3 == 400
    ghi_ca("NFR-04a", "NFR-04", "Làm mới bằng token R0 (nhận R1), dùng lại R0, rồi dùng R1",
           "R0 dùng lần đầu 200 và nhận token mới khác R0; dùng lại R0 bị từ chối; theo mã (AuthService.RefreshAsync) toàn bộ token của người dùng bị thu hồi nên R1 cũng bị từ chối",
           f"lần 1: {c1}, token mới khác token cũ={bool(rt1 and rt1 != rt0)}; dùng lại R0: {c2} \"{chi_tiet(js2)}\"; dùng R1: {c3} \"{chi_tiet(js3)}\"",
           "Đạt" if dat else "Không đạt")

    c4, _, js4, _ = goi("POST", "/api/account/login", {"email": email, "password": mk}, buoc="NFR-04 đăng nhập lại")
    at, rt2 = js4["accessToken"], js4["refreshToken"]
    c5, _, _, _ = goi("POST", "/api/account/logout-all", {}, at, buoc="NFR-04 đăng xuất mọi thiết bị")
    c6, _, js6, _ = goi("POST", "/api/account/refresh", {"refreshToken": rt2}, buoc="NFR-04 làm mới sau đăng xuất mọi thiết bị")
    c7, _, _, _ = goi("GET", "/api/account/me", tok=at, buoc="NFR-04 token truy cập cũ sau đăng xuất mọi thiết bị")
    ghi_ca("NFR-04b", "NFR-04", "Đăng nhập (nhận R2), đăng xuất mọi thiết bị, rồi làm mới bằng R2; gọi /me bằng token truy cập cũ",
           "Làm mới bằng R2 bị từ chối",
           f"đăng xuất mọi thiết bị: {c5}; làm mới bằng R2: {c6} \"{chi_tiet(js6)}\"; /me bằng token truy cập cũ: {c7} (token truy cập không bị thu hồi, sống tới khi hết hạn)",
           "Đạt" if (c4 == 200 and c5 == 204 and c6 == 400) else "Không đạt")
    return at


def ca_nfr05(tok_thuong, tok_admin):
    duong = ["/api/admin/listings/pending", "/api/admin/demands/pending", "/api/admin/listing-reports",
             "/api/admin/buildings", "/api/admin/overview"]
    bang = []
    for d in duong:
        a, _, _, _ = goi("GET", d, buoc="NFR-05 không token")
        b, _, _, _ = goi("GET", d, tok=tok_thuong, buoc="NFR-05 tài khoản thường")
        c, _, _, _ = goi("GET", d, tok=tok_admin, buoc="NFR-05 quản trị viên")
        bang.append((d, a, b, c))
    dat = all(a == 401 and b == 403 and c == 200 for _, a, b, c in bang)
    ghi_ca("NFR-05", "NFR-05", "Gọi một điểm cuối GET của mỗi bộ điều khiển quản trị: không token, token tài khoản thường, token quản trị",
           "không token 401; tài khoản thường 403; quản trị viên 200",
           "; ".join(f"{d}: {a}/{b}/{c}" for d, a, b, c in bang),
           "Đạt" if dat else "Không đạt")


def ca_nfr08():
    body = {"area": 45, "city": HCM, "district": Q7, "propertyType": "Căn hộ", "bedrooms": 2, "bathrooms": 1}
    c1, _, js1, ms1 = goi("POST", "/api/valuation/estimate", body, buoc="NFR-08 định giá lần 1 (máy chủ không trả lời)")
    c2, _, js2, ms2 = goi("POST", "/api/valuation/estimate", body, buoc="NFR-08 định giá lần 2")
    c3, _, _, ms3 = goi("GET", "/api/listings/search?type=2&pageSize=1", buoc="NFR-08 tìm kiếm trong lúc định giá lỗi")
    dat = c1 == 503 and ms1 < 7000 and c3 == 200
    ghi_ca("NFR-08", "NFR-08", "Trỏ dịch vụ định giá tới máy chủ nhận kết nối nhưng không trả lời; gọi định giá hai lần rồi tìm kiếm",
           "Định giá kết thúc trong khoảng thời gian chờ 5 giây với 503 \"chưa sẵn sàng\"; tìm kiếm vẫn 200",
           f"lần 1: {c1} sau {ms1} ms \"{chi_tiet(js1)}\"; lần 2: {c2} sau {ms2} ms; tìm kiếm: {c3} sau {ms3} ms",
           "Đạt" if dat else "Không đạt")


def ca_nfr11_ca_bds(tok, ts, so_lan=4):
    chi_tiet_lan = []
    for k in range(so_lan):
        dia_chi = f"NFR-11 nhà {ts}-{k}"
        ids = []
        for j in range(2):
            c, _, js, _ = goi("POST", "/api/listings", tin(f"NFR-11 cả nhà lần {k + 1} bản {j + 1}", dia_chi), tok,
                              buoc="NFR-11 tạo bản nháp (cả bất động sản)")
            ids.append(js["id"])
        tai_san = sql(f"select count(distinct \"AssetId\") from \"Listings\" where \"Id\" in ('{ids[0]}','{ids[1]}')")
        for i in ids:
            them_anh(i)
        kq = gui_dong_thoi(ids, tok)
        aid = sql(f"select \"AssetId\" from \"Listings\" where \"Id\"='{ids[0]}'")
        song = sql(f"select count(*) from \"Listings\" where \"AssetId\"='{aid}' and \"AssetUnitId\" is null and \"Status\" in (1,2)")
        chi_tiet_lan.append({"lan": k + 1, "cung_tai_san": tai_san == "1", "ma": [r[0] for r in kq], "tin_song": int(song)})
    so_vi_pham = sum(1 for x in chi_tiet_lan if x["tin_song"] > 1)
    dat = all(x["tin_song"] == 1 and sorted(x["ma"]) == [200, 409] for x in chi_tiet_lan)
    ghi_ca("NFR-11a", "NFR-11", f"Cả bất động sản (không căn): {so_lan} lần, mỗi lần hai bản nháp cùng địa chỉ (cùng tài sản) gửi duyệt đồng thời",
           "Một yêu cầu 200, yêu cầu còn lại 409; đúng một tin Chờ duyệt/Đã duyệt cho tài sản (chỉ mục duy nhất NULLS NOT DISTINCT, PR #87)",
           "; ".join(f"lần {x['lan']}: mã {x['ma']}, số tin Chờ duyệt/Đã duyệt của tài sản={x['tin_song']}" for x in chi_tiet_lan)
           + f"; số lần có hai tin sống cùng tài sản: {so_vi_pham}/{so_lan}",
           "Đạt" if dat else "Không đạt")
    return chi_tiet_lan


def ca_nfr11_can(tok, ts, so_lan=4):
    c, _, b, _ = goi("POST", "/api/buildings", {"name": f"NFR-11 toà {ts}", "propertyType": 2, "city": HCM, "district": Q7,
                                                  "ward": PHUONG, "addressDetail": f"NFR-11 toà {ts}", "latitude": 10.7310,
                                                  "longitude": 106.7220, "floors": 3, "unitsPerFloor": 4,
                                                  "firstUnitFloor": 1, "unitArea": 25}, tok, buoc="NFR-11 tạo toà nhà")
    if c != 200:
        raise RuntimeError(f"Không tạo được toà nhà: {c} {chi_tiet(b)}")
    aid, can = b["assetId"], [u["id"] for u in b["units"]]
    # Thăm dò: hai yêu cầu TẠO tin đồng thời cho cùng một căn (kiểm tra ở tầng dịch vụ, bản nháp không thuộc chỉ mục).
    rao, tao = threading.Barrier(2), [None, None]

    def tao_mot(i):
        rao.wait()
        tao[i] = goi("POST", "/api/listings", tin(f"NFR-11 thăm dò tạo {i + 1}", "", assetId=aid, assetUnitId=can[0]), tok,
                     buoc="NFR-11 tạo đồng thời cho cùng căn")
    th = [threading.Thread(target=tao_mot, args=(i,)) for i in range(2)]
    [t.start() for t in th]
    [t.join() for t in th]
    so_nhap = sql(f"select count(*) from \"Listings\" where \"AssetUnitId\"='{can[0]}' and \"Status\"<>4")
    ghi_ca("NFR-11c", "NFR-11", "Thăm dò: hai yêu cầu tạo tin đồng thời cho cùng một căn",
           "Ghi nhận kết quả thật (BR-01: mỗi căn một tin chưa đóng, kiểm ở tầng dịch vụ khi tạo)",
           f"mã: {[tao[0][0], tao[1][0]]}; số tin chưa đóng của căn sau đó: {so_nhap}",
           "Không đạt" if int(so_nhap) > 1 else "Đạt")

    lan_kq = []
    for k in range(so_lan):
        x, y = can[1 + 2 * k], can[2 + 2 * k]
        ids = []
        for u in (x, y):
            c, _, js, _ = goi("POST", "/api/listings", tin(f"NFR-11 căn lần {k + 1}", "", assetId=aid, assetUnitId=u), tok,
                              buoc="NFR-11 tạo bản nháp cho căn")
            ids.append(js["id"])
        # Đưa bản nháp thứ hai về cùng căn X (không có đường API nào tạo được hai bản nháp cho một căn).
        sql_ghi(f"UPDATE \"Listings\" SET \"AssetUnitId\"='{x}' WHERE \"Id\"='{ids[1]}' AND \"Status\"=5")
        for i in ids:
            them_anh(i)
        kq = gui_dong_thoi(ids, tok)
        song = sql(f"select count(*) from \"Listings\" where \"AssetUnitId\"='{x}' and \"Status\" in (1,2)")
        lan_kq.append({"lan": k + 1, "ma": [r[0] for r in kq], "chi_tiet": [str(chi_tiet(r[2]))[:80] for r in kq],
                       "tin_song": int(song)})
    dat = all(x["tin_song"] == 1 and sorted(x["ma"]) == [200, 409] for x in lan_kq)
    ma_loi = sorted({m for x in lan_kq for m in x["ma"] if m != 200})
    ghi_ca("NFR-11b", "NFR-11", f"Tin cho căn: {so_lan} lần, mỗi lần hai bản nháp của cùng một căn (bản thứ hai được chuyển về căn bằng SQL) gửi duyệt đồng thời",
           "Một yêu cầu 200, yêu cầu còn lại bị chặn với 409 (bởi kiểm tra dịch vụ hoặc chỉ mục duy nhất UX_Listings_OneLivePerSlot), không bao giờ 500; đúng một tin sống",
           "; ".join(f"lần {x['lan']}: mã {x['ma']}, tin sống={x['tin_song']}" for x in lan_kq)
           + f"; mã của yêu cầu bị chặn: {ma_loi}",
           "Đạt" if dat else "Không đạt")
    return lan_kq


def ca_nfr13(tok_chu, tok_ad1, tok_ad2):
    c, _, js, _ = goi("POST", "/api/listings", tin("NFR-13 tin thời gian thực", "NFR-13 số 1"), tok_chu, buoc="NFR-13 tạo bản nháp")
    lid = js["id"]
    c1, _, js1, _ = goi("POST", f"/api/listings/{lid}/submit", tok=tok_chu, buoc="NFR-13 gửi duyệt khi chưa có ảnh")
    ghi_ca("NFR-13a", "NFR-13", "Gửi duyệt bản nháp chưa có ảnh (API); giao diện hiện `detail` qua `getErrorMessage` (`quanly-tai-san/src/lib/api/errors.ts`)",
           "400 với thông điệp tiếng Việt nêu rõ lỗi",
           f"{c1}: \"{chi_tiet(js1)}\" (phần hiển thị trên giao diện: chỉ kiểm tra mã)",
           "Đạt" if c1 == 400 and "ảnh" in str(chi_tiet(js1)) else "Không đạt")

    them_anh(lid)
    ad2, chu = SignalR(tok_ad2, "quản trị 2"), SignalR(tok_chu, "chủ tin")
    t = time.perf_counter()
    while not (ad2.ok and chu.ok) and time.perf_counter() - t < 5:
        time.sleep(0.05)
    t0 = time.perf_counter()
    c2, _, _, _ = goi("POST", f"/api/listings/{lid}/submit", tok=tok_chu, buoc="NFR-13 gửi duyệt (có ảnh)")
    tre_gui = ad2.cho("admin-queue", t0)
    t1 = time.perf_counter()
    c3, _, _, _ = goi("POST", f"/api/admin/listings/{lid}/approve", {}, tok_ad1, buoc="NFR-13 quản trị 1 duyệt tin")
    tre_ad2 = ad2.cho("admin-queue", t1)
    tre_chu = chu.cho("notification", t1)
    ad2.dong()
    chu.dong()
    dat = c2 == 200 and c3 == 200 and None not in (tre_gui, tre_ad2, tre_chu)
    ghi_ca("NFR-13b", "NFR-13", "Hai kết nối SignalR WebSocket tới /hubs/notifications (phiên quản trị 2 và chủ tin); chủ tin gửi duyệt, phiên quản trị 1 duyệt qua API",
           "Phiên quản trị 2 nhận sự kiện `admin-queue` khi có tin gửi duyệt và khi phiên 1 duyệt; chủ tin nhận `notification` khi tin được duyệt, không cần tải lại",
           f"bắt tay hub: quản trị 2={ad2.ok}, chủ tin={chu.ok}; gửi duyệt {c2} → quản trị 2 nhận `admin-queue` sau {tre_gui} ms; "
           f"duyệt {c3} → quản trị 2 nhận `admin-queue` sau {tre_ad2} ms, chủ tin nhận `notification` sau {tre_chu} ms (tính từ lúc gửi yêu cầu)",
           "Đạt" if dat else "Không đạt")


def dang_ky(ten, ts):
    email, mk = f"nfr-{ten}-{ts}@bigfortune.test", mat_khau()
    c, _, js, _ = goi("POST", "/api/account/register", {"email": email, "name": f"NFR {ten}", "password": mk,
                                                         "confirmPassword": mk}, buoc=f"đăng ký {ten}")
    if c != 200:
        raise RuntimeError(f"Đăng ký {ten} thất bại: {c} {chi_tiet(js)}")
    return js


# ---------------------------------------------------------------- chạy

def main():
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    with socket.socket() as k:
        k.settimeout(1)
        if k.connect_ex(("127.0.0.1", CONG)) == 0:
            raise SystemExit(f"Cổng {CONG} đã có tiến trình lắng nghe; không khởi động API đánh giá.")
    if sql("select current_database()") != DB:
        raise SystemExit("Sai CSDL.")
    so_tin_dau = sql('select count(*) from "Listings"')
    ho_den, cong_hd = mo_ho_den()
    ts = time.strftime("%Y%m%d%H%M%S")
    ad_email, ad_mk = f"nfr-admin-{ts}@bigfortune.test", mat_khau()
    env = dict(os.environ, ASPNETCORE_ENVIRONMENT="Development", ASPNETCORE_URLS=URL, RunMigrations="true",
               **{"ConnectionStrings__PostgresDb": CONN, "SeedAdmin__Email": ad_email, "SeedAdmin__Password": ad_mk,
                  "SeedAdmin__Name": "NFR", "SmtpSettings__Host": "127.0.0.1", "SmtpSettings__Port": "1",
                  "Valuation__BaseUrl": f"http://127.0.0.1:{cong_hd}"})
    p = subprocess.Popen(["dotnet", str(API_DIR / "bin" / "Release" / "net8.0" / "kgs-api.dll")], cwd=API_DIR,
                         env=env, stdout=open(LOG, "wb"), stderr=subprocess.STDOUT,
                         creationflags=0x00000008 | 0x00000200)
    print("API pid", p.pid, "log", LOG)
    bat_dau = bay_gio()
    try:
        for _ in range(90):
            if p.poll() is not None:
                raise SystemExit(f"API thoát sớm (mã {p.returncode}); xem log {LOG}")
            try:
                if urllib.request.urlopen(URL + "/health", timeout=3).status == 200:
                    break
            except Exception:
                time.sleep(2)
        else:
            raise SystemExit("API không lên")
        if int(sql("select count(*) from pg_stat_activity where application_name='bigfortune-eval-nfr' "
                   "and datname='bigfortune_eval'") or 0) < 1:
            raise SystemExit("API không kết nối bigfortune_eval; dừng.")

        auth_u4, email_u4, mk_u4 = ca_tc07(ts)
        u1, u2, u3 = dang_ky("u1", ts), dang_ky("u2", ts), dang_ky("u3", ts)
        ad1 = goi("POST", "/api/account/login", {"email": ad_email, "password": ad_mk}, buoc="quản trị đăng nhập phiên 1")[2]
        ad2 = goi("POST", "/api/account/login", {"email": ad_email, "password": ad_mk}, buoc="quản trị đăng nhập phiên 2")[2]
        if "Admin" not in (ad1.get("roles") or []):
            raise RuntimeError("Tài khoản quản trị không có vai Admin")

        ca_nfr03(u1["accessToken"])
        at_u4 = ca_nfr04(auth_u4, email_u4, mk_u4)
        ca_nfr05(u2["accessToken"], ad1["accessToken"])
        ca_nfr08()
        nfr11a = ca_nfr11_ca_bds(u2["accessToken"], ts)
        nfr11b = ca_nfr11_can(u3["accessToken"], ts)
        ca_nfr13(at_u4, ad1["accessToken"], ad2["accessToken"])
    finally:
        subprocess.run(["taskkill", "/PID", str(p.pid), "/T", "/F"], capture_output=True)
        ho_den.close()
        print("Đã dừng API pid", p.pid)

    commit = subprocess.run(["git", "rev-parse", "--short", "HEAD"], cwd=GOC, capture_output=True, text=True).stdout.strip()
    meta = {"bat_dau": bat_dau, "ket_thuc": bay_gio(), "commit": commit, "csdl": DB, "cong_api": CONG,
            "so_tin_truoc": int(so_tin_dau), "so_tin_sau": int(sql('select count(*) from "Listings"')),
            "ghi_chu": "SMTP trỏ 127.0.0.1:1; Valuation:BaseUrl trỏ máy chủ cục bộ không trả lời; ảnh tin chèn bằng SQL; đã loại token và mật khẩu"}
    if len(sys.argv) > 1:
        meta["dieu_chinh_truoc_khi_chay"] = sys.argv[1]
    tep = SO_LIEU / "kiem-thu-nfr.json"
    cu = json.loads(tep.read_text(encoding="utf-8")) if tep.exists() else {"lan_chay": []}
    if "lan_chay" not in cu:          # định dạng của lần chạy 1: một lần chạy duy nhất
        cu = {"lan_chay": [dict(cu, lan=1)]}
    cu["lan_chay"].append({"lan": len(cu["lan_chay"]) + 1, "moi_truong": meta, "ca": KET_QUA, "nfr11_ca_bds": nfr11a,
                           "nfr11_can": nfr11b, "cac_buoc": NHAT_KY})
    tep.write_text(json.dumps(cu, ensure_ascii=False, indent=1), encoding="utf-8")
    viet_md(cu["lan_chay"])


def viet_md(cac_lan):
    d = ["# Kết quả kiểm thử bổ sung yêu cầu phi chức năng", "",
         "Môi trường chung: CSDL đánh giá `bigfortune_eval` (dữ liệu mô phỏng, xem `do-truy-van.md`), API bản Release trên cổng "
         "5298 do `docs/bao-cao/tools/kiem_thu_nfr.py` khởi động và dừng. SMTP trỏ về `127.0.0.1:1` nên mọi thư gửi đi thất bại tại "
         "chỗ; `Valuation:BaseUrl` trỏ về một máy chủ cục bộ chỉ nhận kết nối mà không trả lời; không chạy dịch vụ ML. Tài khoản "
         "kiểm thử `nfr-*@bigfortune.test` tạo qua điểm cuối đăng ký; quản trị viên tự sinh qua `SeedAdmin`; mật khẩu ngẫu nhiên, "
         "không ghi. Ảnh của tin kiểm thử được chèn bằng SQL (chỉ trên `bigfortune_eval`) thay vì tải lên Cloudinary. Mỗi lần chạy "
         "giữ nguyên làm lịch sử; bằng chứng từng bước (thời điểm, phương thức, đường dẫn, mã HTTP, thời gian, `Retry-After`, thân "
         "phản hồi đã ẩn token) nằm trong `kiem-thu-nfr.json` (khoá `lan_chay`).", ""]
    for r in cac_lan:
        meta, ca = r["moi_truong"], r["ca"]
        dat = sum(1 for x in ca if x["ket_qua"] == "Đạt")
        d += [f"## Lần chạy {r['lan']}", "",
              f"Thời gian: {meta['bat_dau']} đến {meta['ket_thuc']} (giờ máy, +0700). Commit: `{meta['commit']}`. "
              f"Số tin trong CSDL trước/sau: {meta['so_tin_truoc']}/{meta['so_tin_sau']}. Tổng số ca: {len(ca)}. Đạt: {dat}.", ""]
        if meta.get("dieu_chinh_truoc_khi_chay"):
            d += ["Điều chỉnh dữ liệu trước lần chạy: " + meta["dieu_chinh_truoc_khi_chay"], ""]
        d += ["| Mã | Yêu cầu | Thời điểm | Thao tác | Mong đợi | Thực tế | Kết quả |", "|---|---|---|---|---|---|---|"]
        for x in ca:
            d.append(f"| {x['ma']} | {x['nfr']} | {x['thoi_diem']} | {x['yeu_cau']} | {x['mong_doi']} | {x['thuc_te']} | {x['ket_qua']} |")
        d.append("")
    d += ["## Cách chạy lại", "",
          "1. Dựng `bigfortune_eval` bằng `docs/bao-cao/tools/dung_csdl_danh_gia.py` (một lần), dừng API mà script đó để lại.",
          "2. `dotnet build -c Release kgs-api/kgs-api/kgs-api.csproj`.",
          "3. `python docs/bao-cao/tools/kiem_thu_nfr.py [\"ghi chú điều chỉnh dữ liệu\"]` (cổng 5298 phải trống). Mỗi lần chạy tạo "
          "tài khoản và tin kiểm thử mới và thêm một lần chạy vào `kiem-thu-nfr.json`, `kiem-thu-nfr.md`.",
          ""]
    (SO_LIEU / "kiem-thu-nfr.md").write_text("\n".join(d), encoding="utf-8")


if __name__ == "__main__":
    main()
