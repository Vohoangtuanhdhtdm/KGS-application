"""Đo truy vấn không gian và so sánh isochrone trên CSDL mô phỏng `bigfortune_eval`.

Tái lập: (1) `python dung_csdl_danh_gia.py <log_api>` tạo CSDL `bigfortune_eval` + PostGIS, chạy
API cổng 5298 (Release, `RunMigrations=true`, log EF Information), sinh corpus 20 seed từ 20260903,
duyệt tin, `ANALYZE`; (2) chạy hai lệnh bên dưới. Cần PostgreSQL 18 + PostGIS cục bộ, token Mapbox
trong `quanly-tai-san/.env.local` hoặc `.env`. Bước `iso` gọi Mapbox thật nên có thể lệch `so-sanh-isochrone.json` đã lưu.

Dùng (API đánh giá đã chạy trên cổng 5298 với log EF mức Information):
    python do_truy_van.py iso   <log_api>   # Mapbox Isochrone + so sánh với vòng tròn
    python do_truy_van.py do    <log_api>   # EXPLAIN (ANALYZE, BUFFERS) + độ trễ HTTP

Bảo mật: thông tin kết nối đọc từ `appsettings.Development.json` ngay trong tiến trình và
chỉ đi qua biến môi trường của `psql`; token Mapbox đọc từ `quanly-tai-san/.env*`. Không
thứ nào trong số đó được in hay ghi ra tệp. Trước mọi truy vấn kiểm `current_database()`.
Chỉ dùng thư viện chuẩn.
"""
import http.client
import json
import math
import os
import platform
import re
import statistics
import subprocess
import sys
import time
import urllib.parse
import urllib.request
from pathlib import Path

GOC = Path(__file__).resolve().parents[3]
SO_LIEU = GOC / "docs" / "bao-cao" / "so-lieu"
CAU_HINH = GOC / "kgs-api" / "kgs-api" / "appsettings.Development.json"
PSQL = r"C:\Program Files\PostgreSQL\18\bin\psql.exe"
DB = "bigfortune_eval"
HOST_API, PORT_API = "localhost", 5298

# Tâm quận trong SeedCorpusController.Districts (đều nằm trong corpus).
GOC_TOA_DO = [
    ("Trung tâm Quận 1", 106.7019, 10.7756),
    ("Bình Thạnh", 106.7091, 10.8106),
    ("Thủ Đức", 106.7719, 10.8506),
]
BAN_KINH_CHUAN = 2000
MAX_DIEM = 300


def _cau_hinh_db():
    d = json.loads(CAU_HINH.read_text(encoding="utf-8"))
    cs = dict(p.split("=", 1) for p in d["ConnectionStrings"]["PostgresDb"].split(";") if "=" in p)
    return {"PGHOST": cs["Host"], "PGPORT": cs["Port"], "PGUSER": cs["Username"], "PGPASSWORD": cs["Password"]}


_ENV_DB = None


def psql(truy_van):
    """Chạy một câu SQL trên bigfortune_eval; luôn kiểm tên CSDL trước."""
    global _ENV_DB
    if _ENV_DB is None:
        _ENV_DB = dict(os.environ, **_cau_hinh_db())
    kiem = subprocess.run([PSQL, "-d", DB, "-tAc", "select current_database()"],
                          env=_ENV_DB, capture_output=True, text=True).stdout.strip()
    if kiem != DB:
        raise SystemExit(f"sai CSDL: {kiem!r}")
    r = subprocess.run([PSQL, "-d", DB, "-tA", "-c", truy_van], env=_ENV_DB, capture_output=True, text=True)
    if r.returncode != 0:
        raise RuntimeError(r.stderr.strip()[:500])
    return r.stdout


def get_json(duong_dan):
    c = http.client.HTTPConnection(HOST_API, PORT_API, timeout=120)
    c.request("GET", duong_dan)
    r = c.getresponse()
    body = r.read()
    c.close()
    if r.status != 200:
        raise RuntimeError(f"HTTP {r.status} cho {duong_dan[:80]}")
    return json.loads(body)


def vi(x, n=1):
    """Số kiểu Việt: dấu phẩy thập phân, dấu chấm nghìn."""
    s = f"{x:,.{n}f}"
    return s.replace(",", "_").replace(".", ",").replace("_", ".")


# ---------------------------------------------------------------- isochrone

def doc_token_mapbox():
    for ten in (".env.local", ".env"):
        p = GOC / "quanly-tai-san" / ten
        if p.exists():
            for dong in p.read_text(encoding="utf-8").splitlines():
                if dong.startswith("VITE_MAPBOX_TOKEN="):
                    return dong.split("=", 1)[1].strip().strip('"').strip("'")
    raise SystemExit("không thấy VITE_MAPBOX_TOKEN")


def haversine(lng1, lat1, lng2, lat2):
    r = 6371008.8
    p1, p2 = math.radians(lat1), math.radians(lat2)
    a = (math.sin((p2 - p1) / 2) ** 2
         + math.cos(p1) * math.cos(p2) * math.sin(math.radians(lng2 - lng1) / 2) ** 2)
    return 2 * r * math.asin(math.sqrt(a))


def _kc_diem_doan(p, a, b):
    (x, y), (x1, y1), (x2, y2) = p, a, b
    dx, dy = x2 - x1, y2 - y1
    if dx == 0 and dy == 0:
        return math.hypot(x - x1, y - y1)
    t = max(0, min(1, ((x - x1) * dx + (y - y1) * dy) / (dx * dx + dy * dy)))
    return math.hypot(x - (x1 + t * dx), y - (y1 + t * dy))


def douglas_peucker(pts, eps):
    if len(pts) < 3:
        return pts
    dmax, idx = 0, 0
    for i in range(1, len(pts) - 1):
        d = _kc_diem_doan(pts[i], pts[0], pts[-1])
        if d > dmax:
            dmax, idx = d, i
    if dmax > eps:
        return douglas_peucker(pts[:idx + 1], eps)[:-1] + douglas_peucker(pts[idx:], eps)
    return [pts[0], pts[-1]]


def don_gian(vong):
    """Giữ nguyên nếu đã <= MAX_DIEM; ngược lại tăng dung sai Douglas-Peucker đến khi vừa."""
    if len(vong) <= MAX_DIEM:
        return vong, 0.0
    eps = 1e-5
    while True:
        r = douglas_peucker(vong, eps)
        if len(r) <= MAX_DIEM - 1:
            return r, eps
        eps *= 1.3


def lay_isochrone(token, lng, lat):
    url = (f"https://api.mapbox.com/isochrone/v1/mapbox/driving/{lng},{lat}"
           f"?contours_minutes=15&polygons=true&access_token={token}")
    with urllib.request.urlopen(url, timeout=60) as r:
        return json.load(r)


def chuoi_within(vong):
    return ";".join(f"{x:.6f},{y:.6f}" for x, y in vong)


def tong(duong_dan):
    return get_json(duong_dan + "&pageSize=1")["totalCount"]


def so_sanh_isochrone():
    token = doc_token_mapbox()
    ket_qua, features = [], []
    for ten, lng, lat in GOC_TOA_DO:
        gj = lay_isochrone(token, lng, lat)
        vong = [tuple(p) for p in gj["features"][0]["geometry"]["coordinates"][0]]
        n_goc = len(vong)
        r_tb = statistics.fmean(haversine(lng, lat, x, y) for x, y in vong[:-1])
        r_m = round(r_tb)
        vong_gui, eps = don_gian(vong)
        n_gui = len(vong_gui)
        w = urllib.parse.quote(chuoi_within(vong_gui), safe=",;")
        circ = f"latitude={lat}&longitude={lng}&radiusMeters={r_m}"
        n_circ = tong(f"/api/listings/search?{circ}")
        n_iso = tong(f"/api/listings/search?within={w}")
        n_both = tong(f"/api/listings/search?{circ}&within={w}")
        ket_qua.append(dict(ten=ten, lng=lng, lat=lat, diem_goc=n_goc, diem_gui=n_gui, dung_sai=eps,
                            ban_kinh_m=r_m, circle=n_circ, iso=n_iso, both=n_both,
                            chi_tron=n_circ - n_both, chi_iso=n_iso - n_both))
        f = gj["features"][0]
        f["properties"] = {"origin": ten, "contour_minutes": 15, "profile": "driving",
                           "origin_lng": lng, "origin_lat": lat,
                           "equivalent_radius_m": r_m, "sent_vertices": n_gui}
        features.append(f)
        print(ten, ket_qua[-1])
    (SO_LIEU / "so-sanh-isochrone.json").write_text(
        json.dumps({"type": "FeatureCollection", "features": features}, ensure_ascii=False),
        encoding="utf-8")
    return ket_qua


def viet_md_isochrone(kq):
    d = ["# So sánh vùng đi lại (isochrone) và vòng tròn bán kính", "",
         "Nguồn: dữ liệu mô phỏng (`SeedCorpusController`), CSDL `bigfortune_eval`; vùng isochrone "
         "từ Mapbox Isochrone API, hồ sơ `driving`, 15 phút. Vòng tròn có bán kính bằng khoảng cách "
         "trung bình từ điểm gốc đến các đỉnh đa giác isochrone. Đếm bằng "
         "`GET /api/listings/search` (tham số `radiusMeters`, `within`, hoặc cả hai) trên tin đã duyệt.",
         "",
         "| Điểm gốc | Đỉnh đa giác (gốc / gửi) | Bán kính tương đương (m) | Trong vòng tròn | Trong isochrone | Trong cả hai | Chỉ vòng tròn | Chỉ isochrone |",
         "|---|---|---|---|---|---|---|---|"]
    for r in kq:
        d.append(f"| {r['ten']} | {vi(r['diem_goc'], 0)} / {vi(r['diem_gui'], 0)} | {vi(r['ban_kinh_m'], 0)} "
                 f"| {vi(r['circle'], 0)} | {vi(r['iso'], 0)} | {vi(r['both'], 0)} "
                 f"| {vi(r['chi_tron'], 0)} | {vi(r['chi_iso'], 0)} |")
    d += ["", "## Nhận xét (chỉ dựa trên số đếm)", ""]
    for r in kq:
        pc = 100 * r["chi_tron"] / r["circle"] if r["circle"] else 0
        pi = 100 * r["chi_iso"] / r["iso"] if r["iso"] else 0
        d.append(f"- {r['ten']}: vòng tròn có {vi(r['circle'], 0)} tin, trong đó {vi(r['chi_tron'], 0)} tin "
                 f"({vi(pc)}%) nằm ngoài vùng isochrone; vùng isochrone có {vi(r['iso'], 0)} tin, trong đó "
                 f"{vi(r['chi_iso'], 0)} tin ({vi(pi)}%) nằm ngoài vòng tròn.")
    nen = [r for r in kq if r["diem_gui"] != r["diem_goc"]]
    if nen:
        d += ["", "Đa giác có hơn 300 đỉnh được đơn giản hoá (Douglas-Peucker, giữ hình dạng) trước khi gửi "
              "qua tham số `within` vì API giới hạn 300 điểm: " +
              "; ".join(f"{r['ten']} từ {vi(r['diem_goc'], 0)} xuống {vi(r['diem_gui'], 0)} đỉnh" for r in nen) + "."]
    d += ["", "Hạn chế: dữ liệu mô phỏng rải trong ô vuông ±0,018° quanh tâm quận "
          "(`SeedCorpusController.cs`), nên số đếm phản ánh cách sinh dữ liệu, không phải phân bố thật của thị trường.", ""]
    (SO_LIEU / "so-sanh-isochrone.md").write_text("\n".join(d), encoding="utf-8")


# ---------------------------------------------------------------- EXPLAIN

def cat_sql_tu_log(log, duong_dan):
    """Gọi một lần, lấy các lệnh EF mới ghi vào log -> [(tham số, SQL)]."""
    log = Path(log)
    dau = log.stat().st_size
    get_json(duong_dan)
    time.sleep(1.0)
    with open(log, "rb") as f:
        f.seek(dau)
        moi = f.read().decode("utf-8", "replace")
    lenh = []
    for m in re.finditer(r"Executed DbCommand \(\d+ms\) \[Parameters=\[(.*?)\], CommandType[^\n]*\n(.*?)(?=\n(?:info|warn|fail|dbug):|\Z)",
                         moi, re.S):
        sql = "\n".join(re.sub(r"^ {6}", "", l) for l in m.group(2).splitlines())
        lenh.append((re.findall(r"@(\w+)=", m.group(1)), sql.strip()))
    return lenh


def thay_tham_so(sql, ten_tham_so, gia_tri):
    """gia_tri: dict mẫu-tên -> biểu thức SQL. Tham số LIMIT/OFFSET xử lý riêng."""
    for t in ten_tham_so:
        bt = None
        for mau, v in gia_tri.items():
            if mau in t:
                bt = v
                break
        if bt is None:
            m = re.search(rf"(LIMIT|OFFSET) @{t}\b", sql)
            bt = gia_tri["_" + m.group(1)] if m else None
        if bt is None:
            raise RuntimeError(f"không có giá trị cho tham số {t}")
        sql = re.sub(rf"@{t}\b", lambda _: bt, sql)
    return sql


def rut_gon_ke_hoach(text):
    out = []
    for l in text.splitlines():
        out.append(l if len(l) <= 220 else l[:200] + " …")
    return "\n".join(out)


def explain(sql):
    text = psql("EXPLAIN (ANALYZE, BUFFERS) " + sql)
    return text


def do_do_tre(duong_dan, so_lan=50, khoi_dong=5):
    for _ in range(khoi_dong):
        get_json(duong_dan)
    ms = []
    for _ in range(so_lan):
        t = time.perf_counter()
        get_json(duong_dan)
        ms.append((time.perf_counter() - t) * 1000)
    ms.sort()
    p50 = statistics.median(ms)
    p95 = ms[min(len(ms) - 1, math.ceil(0.95 * len(ms)) - 1)]
    return p50, p95


def cau_hinh_may():
    cpu = subprocess.run(["powershell", "-NoProfile", "-c", "(Get-CimInstance Win32_Processor).Name"],
                         capture_output=True, text=True).stdout.strip()
    ram = subprocess.run(["powershell", "-NoProfile", "-c",
                          "[math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory/1GB,1)"],
                         capture_output=True, text=True).stdout.strip()
    ver = psql("show server_version").strip()
    return cpu, ram, platform.platform(), ver


def thuc_hien_do(log):
    # ANALYZE để thống kê của bộ lập kế hoạch phản ánh dữ liệu vừa nạp (chỉ trên bigfortune_eval).
    psql("ANALYZE")
    n_tin = psql('select count(*) from "Listings"').strip()
    n_ts = psql('select count(*) from "Assets"').strip()
    chi_muc = psql("select indexdef from pg_indexes where indexname='IX_Assets_Location'").strip()
    _, lng, lat = GOC_TOA_DO[0]
    iso = json.loads((SO_LIEU / "so-sanh-isochrone.json").read_text(encoding="utf-8"))
    vong = iso["features"][0]["geometry"]["coordinates"][0]
    vong, _ = don_gian([tuple(p) for p in vong])
    within = chuoi_within(vong)
    wq = urllib.parse.quote(within, safe=",;")
    wkt = "SRID=4326;POLYGON((" + ",".join(f"{x:.6f} {y:.6f}" for x, y in vong) + "))"
    west, south, east, north = 106.60, 10.72, 106.80, 10.87

    truy_van = [
        ("bankinh", "Bán kính 2 km quanh tâm Quận 1",
         f"/api/listings/search?latitude={lat}&longitude={lng}&radiusMeters={BAN_KINH_CHUAN}",
         {"origin": f"ST_SetSRID(ST_MakePoint({lng},{lat}),4326)::geography",
          "RadiusMeters": str(BAN_KINH_CHUAN), "_LIMIT": "20", "_OFFSET": "0"}),
        ("vung", "Vùng isochrone 15 phút quanh tâm Quận 1 (tham số `within`)",
         f"/api/listings/search?within={wq}",
         {"area": f"ST_GeogFromText('{wkt}')", "_LIMIT": "20", "_OFFSET": "0"}),
        ("vungvong", "Vùng isochrone kèm vòng tròn bao ngoài (cách giao diện gửi: `within` + `radiusMeters`)",
         f"/api/listings/search?latitude={lat}&longitude={lng}&radiusMeters=3387&within={wq}",
         {"origin": f"ST_SetSRID(ST_MakePoint({lng},{lat}),4326)::geography",
          "RadiusMeters": "3387", "area": f"ST_GeogFromText('{wkt}')", "_LIMIT": "20", "_OFFSET": "0"}),
        ("luoigia", "Lớp giá/m² một khung nhìn (`price-grid`, loại Thuê, zoom 13)",
         f"/api/listings/price-grid?type=2&west={west}&south={south}&east={east}&north={north}&zoom=13",
         {"Type": "2", "_LIMIT": "50000"}),
    ]
    kq = {}
    for ma, mo_ta, dd, gt in truy_van:
        lenh = cat_sql_tu_log(log, dd)
        # câu dữ liệu chính = câu dài nhất (câu đếm ngắn hơn)
        tham, sql = max(lenh, key=lambda x: len(x[1]))
        sql_that = thay_tham_so(sql, tham, gt)
        kh = explain(sql_that)
        dung_gist = "IX_Assets_Location" in kh
        p50, p95 = do_do_tre(dd)
        kq[ma] = dict(mo_ta=mo_ta, duong_dan=re.sub(r"within=[^&]+", "within=<đa giác %d đỉnh>" % len(vong), dd),
                      sql=sql, ke_hoach=rut_gon_ke_hoach(kh), gist=dung_gist, p50=p50, p95=p95,
                      thoi_gian=re.findall(r"(Planning Time|Execution Time): ([\d.]+) ms", kh))
        print(ma, "gist=", dung_gist, "p50=%.1f p95=%.1f" % (p50, p95))
    cpu, ram, os_, pgver = cau_hinh_may()
    d = ["# Số đo truy vấn trên dữ liệu mô phỏng", "",
         "Nguồn: dữ liệu mô phỏng (`SeedCorpusController`), CSDL `bigfortune_eval` "
         f"({vi(int(n_tin), 0)} tin đăng, {vi(int(n_ts), 0)} tài sản), đã chạy `ANALYZE` trước khi đo. "
         "Mỗi truy vấn: lấy câu SQL do EF Core sinh ra từ log `Microsoft.EntityFrameworkCore.Database.Command`, "
         "thay tham số bằng giá trị thật rồi chạy `EXPLAIN (ANALYZE, BUFFERS)`; sau đó gọi HTTP tuần tự "
         "5 lần khởi động và 50 lần đo, thời gian tính từ lúc gửi yêu cầu đến khi nhận đủ phản hồi "
         "(cùng máy, kết nối `localhost`).", "",
         "## Cấu hình máy", "",
         f"- CPU: {cpu}", f"- RAM: {ram.replace('.', ',')} GB", f"- Hệ điều hành: {os_}",
         f"- PostgreSQL: {pgver} (cùng máy với API); API chạy cấu hình `Release`, .NET 8, môi trường `Development`",
         f"- Chỉ mục không gian: `{chi_muc}`", "",
         "## Kết quả độ trễ (ms)", "",
         "| Truy vấn | p50 | p95 | Dùng `IX_Assets_Location` |", "|---|---|---|---|"]
    for ma in ("bankinh", "vung", "vungvong", "luoigia"):
        r = kq[ma]
        d.append(f"| {r['mo_ta']} | {vi(r['p50'])} | {vi(r['p95'])} | {'có' if r['gist'] else 'không'} |")
    d += ["", "## Nhận xét (chỉ dựa trên số đo)", "",
          "- Truy vấn bán kính dùng `IX_Assets_Location` (Bitmap Index Scan với điều kiện `&&` trên cột `Location`).",
          "- Truy vấn chỉ có tham số `within`: bộ lập kế hoạch không dùng `IX_Assets_Location` mà quét tuần tự `Listings` "
          "rồi tra `PK_Assets` và lọc `st_intersects`; khi gửi kèm vòng tròn bao ngoài (cách giao diện gọi), "
          "kế hoạch dùng lại chỉ mục không gian.",
          "- `price-grid` không có điều kiện không gian trong SQL (khung nhìn được lọc ở phía ứng dụng sau khi đọc tối đa "
          "50.000 dòng), nên không dùng chỉ mục không gian.",
          "- p50/p95 là độ trễ đầu-cuối của HTTP trên một máy, một người dùng, không phải thông lượng dưới tải.", ""]
    for ma in ("bankinh", "vung", "vungvong", "luoigia"):
        r = kq[ma]
        d += ["", f"## {r['mo_ta']}", "", f"Yêu cầu: `{r['duong_dan']}`", "",
              "Câu SQL do EF Core sinh (tham số giữ nguyên tên):", "", "```sql", r["sql"], "```", "",
              "Kế hoạch thực thi (`EXPLAIN (ANALYZE, BUFFERS)`):", "", "```text", r["ke_hoach"], "```", ""]
    d += ["", "## Cách chạy lại", "",
          "Yêu cầu: PostgreSQL 18 có PostGIS cục bộ (đường dẫn `psql` đặt qua biến `PSQL` trong "
          "`dung_csdl_danh_gia.py`, và hằng `PSQL` trong `do_truy_van.py`), .NET 8, token Mapbox (`VITE_MAPBOX_TOKEN`) trong "
          "`quanly-tai-san/.env.local` hoặc `.env` (script đọc `.env.local` trước). Không có bí mật nào được ghi vào tệp.", "",
          "1. `dotnet build -c Release kgs-api/kgs-api/kgs-api.csproj`.",
          "2. `python docs/bao-cao/tools/dung_csdl_danh_gia.py <tệp_log_api>`: tạo CSDL `bigfortune_eval` và `CREATE EXTENSION postgis`; "
          "chạy API trên cổng 5298 với `ASPNETCORE_ENVIRONMENT=Development`, `RunMigrations=true`, "
          "`ConnectionStrings__PostgresDb` trỏ `bigfortune_eval` (đọc từ cấu hình cục bộ lúc chạy), "
          "`SeedAdmin__Email/Password/Name` (mật khẩu ngẫu nhiên tự sinh), log "
          "`Microsoft.EntityFrameworkCore.Database.Command` mức Information; đăng nhập; "
          "`POST /api/dev/corpus?houses=200&seed=<s>` cho s từ 20260903 đến 20260922; "
          "`UPDATE \"Listings\" SET \"Status\"=2` (chỉ trên `bigfortune_eval`); `ANALYZE`.",
          "3. `python docs/bao-cao/tools/do_truy_van.py iso` rồi `python docs/bao-cao/tools/do_truy_van.py do <tệp_log_api>`.",
          "4. Dừng đúng tiến trình API đã chạy (PID do bước 2 in ra).", "",
          "Chạy lại bước 2 an toàn: không xoá CSDL; nếu `Listings` đã có dòng thì bỏ qua sinh corpus và duyệt tin "
          "(chỉ chạy `ANALYZE`), mỗi lần dùng email quản trị riêng; script từ chối chạy khi cổng 5298 đang bị chiếm, "
          "kiểm API thật sự kết nối `bigfortune_eval` qua `pg_stat_activity` (tên ứng dụng `bigfortune-eval`), và "
          "khi lỗi chỉ dừng tiến trình API do chính nó khởi động. `price-grid` được đo với `type=2` (Thuê) vì corpus "
          "chỉ gồm tin cho thuê.", "",
          "Bước `iso` gọi Mapbox thật nên kết quả có thể khác `so-sanh-isochrone.json` đã lưu; "
          "để tái lập chính xác số đếm, dùng lại tệp JSON đã lưu thay vì gọi lại Mapbox. "
          "Độ trễ phụ thuộc máy và lệch vài mili giây giữa các lần chạy.", ""]
    (SO_LIEU / "do-truy-van.md").write_text("\n".join(d), encoding="utf-8")
    print("p-values (vi):")
    for ma, mã in (("bankinh", "BANKINH"), ("vung", "VUNG"), ("vungvong", "VUNGVONG"), ("luoigia", "LUOIGIA")):
        print(f"DO_{mã}_P50 = {vi(kq[ma]['p50'])}; DO_{mã}_P95 = {vi(kq[ma]['p95'])}")


if __name__ == "__main__":
    if len(sys.argv) < 2 or sys.argv[1] not in ("iso", "do"):
        raise SystemExit(__doc__)
    if sys.argv[1] == "iso":
        kq = so_sanh_isochrone()
        viet_md_isochrone(kq)
    else:
        thuc_hien_do(sys.argv[2])
