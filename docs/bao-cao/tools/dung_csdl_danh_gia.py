"""Dựng CSDL đánh giá `bigfortune_eval` và API đánh giá trên cổng 5298.

Việc làm: tạo CSDL + PostGIS (nếu chưa có), chạy API bản Release với `RunMigrations=true`
và log lệnh EF ở mức Information, đăng nhập bằng tài khoản quản trị tự sinh (mật khẩu ngẫu
nhiên chỉ nằm trong bộ nhớ), sinh corpus 20 seed (20260903..20260922, 200 khu trọ mỗi seed),
duyệt toàn bộ tin (`Status`=2, chỉ trên bigfortune_eval) rồi chạy `ANALYZE`.

Yêu cầu: PostgreSQL 18 + PostGIS cục bộ (đường dẫn `psql` đặt qua biến PSQL nếu khác mặc
định), đã `dotnet build -c Release kgs-api/kgs-api/kgs-api.csproj`. Thông tin kết nối đọc từ
`appsettings.Development.json` lúc chạy (chỉ lấy máy chủ/cổng/tài khoản), không in, không ghi.
Tiến trình API được để chạy nền; PID và đường dẫn log in ra để dừng/đọc sau.

Dùng: python dung_csdl_danh_gia.py <tệp_log_api>
"""
import json
import os
import secrets
import string
import subprocess
import sys
import time
import urllib.request
from pathlib import Path

GOC = Path(__file__).resolve().parents[3]
API_DIR = GOC / "kgs-api" / "kgs-api"
PSQL = os.environ.get("PSQL", r"C:\Program Files\PostgreSQL\18\bin\psql.exe")
DB, URL = "bigfortune_eval", "http://localhost:5298"
LOG = Path(sys.argv[1]) if len(sys.argv) > 1 else GOC / "eval-api.log"

cfg = json.loads((API_DIR / "appsettings.Development.json").read_text(encoding="utf-8"))
cs = dict(p.split("=", 1) for p in cfg["ConnectionStrings"]["PostgresDb"].split(";") if "=" in p)
cs["Database"] = DB
conn = ";".join(f"{k}={v}" for k, v in cs.items())
penv = dict(os.environ, PGHOST=cs["Host"], PGPORT=cs["Port"], PGUSER=cs["Username"], PGPASSWORD=cs["Password"])


def sql(q, db=DB):
    r = subprocess.run([PSQL, "-d", db, "-tAc", q], env=penv, capture_output=True, text=True)
    if r.returncode != 0:
        raise RuntimeError(r.stderr.strip()[:300])
    return r.stdout.strip()


def dung_db():
    if sql(f"select count(*) from pg_database where datname='{DB}'", "postgres") == "0":
        sql(f"CREATE DATABASE {DB}", "postgres")
    sql("CREATE EXTENSION IF NOT EXISTS postgis")


def goi(path, body=None, tok=None):
    r = urllib.request.Request(URL + path, data=body, method="POST" if body is not None else "GET",
                               headers={"Content-Type": "application/json"})
    if tok:
        r.add_header("Authorization", "Bearer " + tok)
    return json.load(urllib.request.urlopen(r, timeout=300))


def main():
    dung_db()
    mat_khau = "".join(secrets.choice(string.ascii_letters + string.digits) for _ in range(16)) + "aB1!"
    env = dict(os.environ, ASPNETCORE_ENVIRONMENT="Development", ASPNETCORE_URLS=URL, RunMigrations="true",
               **{"ConnectionStrings__PostgresDb": conn, "SeedAdmin__Email": "eval-admin@bigfortune.test",
                  "SeedAdmin__Password": mat_khau, "SeedAdmin__Name": "Eval",
                  "Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command": "Information"})
    p = subprocess.Popen(["dotnet", str(API_DIR / "bin" / "Release" / "net8.0" / "kgs-api.dll")], cwd=API_DIR,
                         env=env, stdout=open(LOG, "wb"), stderr=subprocess.STDOUT,
                         creationflags=0x00000008 | 0x00000200)  # DETACHED_PROCESS | NEW_PROCESS_GROUP
    print("API pid", p.pid, "log", LOG)
    for _ in range(120):
        try:
            if urllib.request.urlopen(URL + "/health", timeout=3).status == 200:
                break
        except Exception:
            time.sleep(2)
    else:
        sys.exit("API không lên")
    ten = sql("select current_database()")
    assert ten == DB, ten
    res = goi("/api/account/login", json.dumps({"email": "eval-admin@bigfortune.test", "password": mat_khau}).encode())
    tok = res.get("accessToken") or res.get("token")
    assert tok
    for seed in range(20260903, 20260923):
        assert sql("select current_database()") == DB
        goi(f"/api/dev/corpus?houses=200&seed={seed}", b"", tok)
    print("Listings", sql('select count(*) from "Listings"'), "Assets", sql('select count(*) from "Assets"'))
    assert sql("select current_database()") == DB
    sql('UPDATE "Listings" SET "Status"=2')
    sql("ANALYZE")


if __name__ == "__main__":
    main()
