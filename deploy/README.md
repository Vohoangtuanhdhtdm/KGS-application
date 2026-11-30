# Triển khai KGS lên AWS

> **Trạng thái (2026-11-30):** đang chuyển sang kiến trúc mới trên nhánh `final_bctn_bigfortune`.
> Hạ tầng sẽ được dựng bằng Terraform trong `deploy/terraform/` (đang viết). Các bước dưới đây là
> **quy trình đích**; tên tệp và lệnh sẽ được cập nhật khớp khi Terraform và workflow hoàn tất.
> Kiến trúc cũ (CloudFront + S3 + một EC2) đã bỏ — tài khoản bị AWS từ chối quyền dùng CloudFront.

Sau khi dựng xong một lần, mỗi lần đẩy mã lên nhánh triển khai là hệ thống tự cập nhật, lần lượt
từng máy, không gián đoạn dịch vụ.

---

## Kiến trúc

Sơ đồ: [`kien-truc-aws.drawio`](kien-truc-aws.drawio) · Ghi chú thiết kế và các điểm bắt buộc khi
hiện thực: [`kien-truc-aws.md`](kien-truc-aws.md).

```
Người dùng ─► Route 53 (app.<tên-miền>, uỷ quyền từ DNS PA Việt Nam)
                │ multivalue answer: chỉ trả IP của máy khoẻ (health check HTTPS /health)
                ├─► EC2 #1 · AZ A · Elastic IP ─┐  Docker: Caddy (HTTPS Let's Encrypt)
                └─► EC2 #2 · AZ B · Elastic IP ─┘          + web (React) + api (.NET) + ml (FastAPI)
                       mỗi máy một Auto Scaling group (min = max = 1): máy hỏng tự được dựng lại
                       │
                       ▼
                RDS PostgreSQL + PostGIS (private subnet) · Single-AZ thường ngày, Multi-AZ khi demo

CI/CD: GitHub Actions (OIDC) → test → build image → ECR → SSM Run Command cập nhật máy #1,
       chờ /health OK → máy #2
```

**Vì sao không ALB / CloudFront:** tài khoản ở gói Free chưa có lịch sử thanh toán nên AWS từ chối
CloudFront và chặn load balancer. HA được làm ở tầng DNS. Terraform giữ công tắc `use_alb` để chuyển
sang ALB khi tài khoản được mở khoá.

**Mail:** tên miền gốc và mail server vẫn ở PA Việt Nam, không đụng tới. Chỉ thêm bản ghi NS cho
tên miền con `app`.

---

## Chi phí

Gói Free trả bằng credit — mọi dịch vụ dưới đây đều trừ vào credit (giá niêm yết `ap-southeast-1`).

| Hạng mục | Thường ngày | Khi demo |
|---|---|---|
| EC2 `t3.small` × 2 | $38,54 | $38,54 |
| Elastic IP × 2 | $7,30 | $7,30 |
| RDS `db.t4g.micro` + 20 GB | $21,01 (Single-AZ) | $42,75 (Multi-AZ) |
| Route 53: hosted zone + 2 health check HTTPS | $3,50 | $3,50 |
| **Tổng** (chưa gồm EBS gốc, log, truyền dữ liệu) | **~$70** | **~$92** |

> **Làm trước tiên:** Billing → Budgets, tạo budget 20 USD/tháng có cảnh báo qua email. Ngoài thời
> gian demo có thể xoá hạ tầng bằng `terraform destroy` (giữ snapshot RDS) và dựng lại trong vài phút.

---

## Chuẩn bị một lần

1. Cài công cụ trên máy:

   ```bash
   winget install Amazon.AWSCLI Hashicorp.Terraform
   ```

2. Đăng nhập AWS: `aws configure` (vùng `ap-southeast-1`).
3. Biết tên miền gốc ở PA Việt Nam và chọn tên miền con cho ứng dụng (mặc định `app.<tên-miền>`).
4. Tạo cặp khoá SSH trên máy của bạn (khoá riêng không rời máy; Terraform chỉ nhận khoá công khai):

   ```bash
   ssh-keygen -t ed25519 -f ~/.ssh/kgs-aws -C "kgs-admin"
   ```

   Hoặc dùng **Tools → MobaKeyGen** trong MobaXterm (chọn EdDSA/Ed25519, lưu khoá riêng dạng `.ppk`
   và chép phần *Public key for pasting into OpenSSH authorized_keys*).
5. Lấy IP công khai hiện tại của bạn để chỉ IP đó được SSH (ví dụ mở `https://checkip.amazonaws.com`).

---

## Quy trình triển khai

### 1 · Dựng hạ tầng bằng Terraform

```bash
cd deploy/terraform
terraform init
terraform apply -var "domain=<tên-miền>" -var "subdomain=app" \
  -var "ssh_public_key=$(cat ~/.ssh/kgs-aws.pub)" -var "admin_cidr=<IP của bạn>/32"
```

Terraform tạo VPC 2 AZ, hai Auto Scaling group + Elastic IP, RDS, ECR, các bucket S3 (mô hình ML,
chứng chỉ TLS dùng chung, state), Route 53 hosted zone + health check, IAM role (EC2, GitHub OIDC),
CloudWatch, CloudTrail, SNS và Budgets. Đầu ra in ra **4 nameserver** của hosted zone.

### 2 · Uỷ quyền tên miền con ở PA Việt Nam

Trong trang quản trị DNS của PA Việt Nam, thêm 4 bản ghi **NS** cho `app` trỏ tới 4 nameserver vừa
in ra. **Không sửa bất kỳ bản ghi nào khác** — MX, SPF, DKIM, DMARC của mail giữ nguyên.

Kiểm tra sau vài phút:

```bash
nslookup -type=NS app.<tên-miền>
```

### 3 · Bí mật trong SSM Parameter Store

Mọi khoá nằm dưới `/kgs/prod/`, đúng tên biến môi trường .NET đọc (dấu `:` viết thành `__`).

```bash
put() { aws ssm put-parameter --name "/kgs/prod/$1" --value "$2" \
        --type SecureString --overwrite --region ap-southeast-1; }

put "ConnectionStrings__PostgresDb" \
    "Host=<endpoint RDS>;Port=5432;Database=kgs;Username=<người dùng chính>;Password=...;SSL Mode=Require;Trust Server Certificate=true"
put "AppSettings__TokenKey"            "$(openssl rand -base64 48)"
put "AuthSettings__ClientBaseUrl"      "https://app.<tên-miền>"
put "Cors__AllowedOrigins__0"          "https://app.<tên-miền>"
put "CloudinarySettings__CloudName"    "..."
put "CloudinarySettings__ApiKey"       "..."
put "CloudinarySettings__ApiSecret"    "..."
put "SmtpSettings__Host"               "<máy chủ SMTP của PA Việt Nam>"
put "SmtpSettings__Port"               "587"
put "SmtpSettings__Username"           "..."
put "SmtpSettings__Password"           "..."
put "SmtpSettings__FromEmail"          "no-reply@<tên-miền>"
put "SmtpSettings__FromName"           "KGS"
put "SeedAdmin__Email"                 "..."
put "SeedAdmin__Password"              "..."
put "GoogleAuth__ClientId"             "..."
```

> **Quan trọng:** migration tự chạy `CREATE EXTENSION postgis`, nên chuỗi kết nối phải dùng **người
> dùng chính** của RDS (có vai trò `rds_superuser`). Người dùng thường làm migration dừng ngay bước đầu.
>
> **Mail:** EC2 chặn cổng 25 ra ngoài; dùng cổng 587 hoặc 465 của máy chủ mail PA Việt Nam.

### 4 · Tải mô hình định giá lên S3

Mô hình (~39 MB) không nằm trong ảnh Docker; mỗi máy tải về khi khởi động (`fetch-models.sh`).

```bash
aws s3 sync ml-service/models/ "s3://<bucket mô hình>/models/"
```

### 5 · Khai báo trong GitHub

Settings → Secrets and variables → Actions. Role triển khai đã được Terraform tạo với trust policy
khoá đúng `repo:Vohoangtuanhdhtdm/KGS-application:ref:refs/heads/<nhánh triển khai>` — không dùng `*`.

| Loại | Tên | Giá trị |
|---|---|---|
| Secret | `AWS_DEPLOY_ROLE_ARN` | ARN role GitHub (đầu ra Terraform) |
| Secret | `VITE_GOOGLE_CLIENT_ID` | Google OAuth Client ID |
| Variable | `AWS_REGION` | `ap-southeast-1` |
| Variable | `ECR_REGISTRY` | đầu ra Terraform |
| Variable | `APP_DOMAIN` | `app.<tên-miền>` |

### 6 · Chạy thử

Actions → Deploy → Run workflow. Thứ tự đúng: test → build 3 image → đẩy ECR → cập nhật máy #1 → chờ
`/health` → cập nhật máy #2.

```bash
curl https://app.<tên-miền>/health                       # {"status":"ok"}
curl https://app.<tên-miền>/api/listings/areas           # JSON danh sách khu vực
curl https://app.<tên-miền>/api/valuation/model-info     # loaded: true
curl -I https://app.<tên-miền>/tin-dang                  # 200 (giao diện SPA)
```

---

## Chế độ demo

| Việc | Cách làm |
|---|---|
| Bật HA cơ sở dữ liệu | `terraform apply -var "rds_multi_az=true"` — làm **trước** tuần demo (tạo standby tăng tải I/O) |
| Tắt sau demo | `terraform apply -var "rds_multi_az=false"` |
| Xoá hết khi không dùng | `terraform destroy` (RDS để lại snapshot cuối) |

---

## Khi có sự cố

| Triệu chứng | Nguyên nhân thường gặp |
|---|---|
| Health check Route 53 luôn báo hỏng | Chưa đặt *Host name* = `app.<tên-miền>` và bật *SNI* — Caddy không bắt tay TLS với IP trần |
| Máy dừng ở `/health` khi triển khai | Sai chuỗi kết nối RDS, hoặc nhóm bảo mật RDS chưa cho EC2 vào. SSH vào máy, xem `docker compose logs api` |
| SSH báo *Connection timed out* | IP của bạn đã đổi (mạng gia đình thường đổi IP) → chạy lại `terraform apply` với `admin_cidr` mới |
| MobaXterm cảnh báo host key đã đổi | ASG vừa dựng lại máy (Elastic IP giữ nguyên nhưng máy là máy mới) — chấp nhận khoá mới |
| Caddy không lấy được chứng chỉ | Uỷ quyền NS ở PA Việt Nam chưa có hiệu lực, hoặc đã chạm giới hạn 5 chứng chỉ / 7 ngày của Let's Encrypt (chứng chỉ phải được lưu chung trên S3) |
| Máy mới không có Elastic IP | Subnet chưa tự gán IPv4 công khai nên máy không gọi được EC2 API để gắn EIP |
| `/api/valuation/model-info` báo `loaded: false` | Bucket mô hình rỗng hoặc thiếu `avm.txt`; chạy lại `fetch-models.sh` |
| Container `ml` bị giết liên tục | Hết RAM; kiểm tra `free -h`, swap phải được bật trong user data |
| Migration dừng ở `CREATE EXTENSION postgis` | Chuỗi kết nối không dùng người dùng chính của RDS |
| Đăng nhập lúc được lúc không | Hai máy không dùng chung khoá ASP.NET Data Protection |

## Truy cập máy chủ bằng SSH (MobaXterm)

Mỗi máy có Elastic IP cố định (đầu ra Terraform `ec2_public_ips`), nên địa chỉ SSH không đổi kể cả khi
ASG dựng lại máy.

MobaXterm → **Session → SSH**:

| Mục | Giá trị |
|---|---|
| Remote host | Elastic IP của máy #1 hoặc #2 |
| Specify username | `ec2-user` |
| Port | `22` |
| Advanced SSH settings → Use private key | `~/.ssh/kgs-aws` (hoặc tệp `.ppk` từ MobaKeyGen) |

Hoặc từ terminal: `ssh -i ~/.ssh/kgs-aws ec2-user@<Elastic IP>`.

Trên máy, ứng dụng nằm ở `/opt/kgs`:

```bash
cd /opt/kgs && docker compose ps          # trạng thái 4 container
docker compose logs -f api                # log API
free -h                                   # RAM / swap
```

**Bảo mật:** cổng 22 chỉ mở cho IP trong `admin_cidr`, chỉ chấp nhận đăng nhập bằng khoá (tắt mật khẩu
và root). Không bao giờ đặt `admin_cidr` là `0.0.0.0/0`. Pipeline CI/CD **không** dùng SSH — nó cập
nhật máy qua SSM Run Command, nên không cần mở cổng 22 cho GitHub.

## Quay lui một bản

Mọi ảnh gắn thẻ theo SHA của commit; quay lui là chạy lại workflow triển khai với SHA cũ (hoặc gọi
`deploy.sh` trên từng máy qua SSM với thẻ cũ). Mã quay lui được, nhưng migration cơ sở dữ liệu thì
không — mọi migration nên tương thích ngược.
