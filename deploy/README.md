# Triển khai KGS lên AWS

> **Trạng thái (2026-11-30):** đang chuyển sang kiến trúc mới trên nhánh `final_bctn_bigfortune`.
> Hạ tầng sẽ được dựng bằng Terraform trong `deploy/terraform/` (đang viết). Các bước dưới đây là
> **quy trình đích**; tên tệp và lệnh sẽ được cập nhật khớp khi Terraform và workflow hoàn tất.
> Kiến trúc cũ (CloudFront + S3 + một EC2) đã bỏ — tài khoản bị AWS từ chối quyền dùng CloudFront.
> Còn phải viết: image **web** (Dockerfile nginx cho `quanly-tai-san`, build với `VITE_API_BASE_URL=/api`,
> mọi đường dẫn SPA trả về trang vỏ), `docker-compose.prod.yml` 3 container, user data, workflow mới.

Sau khi dựng xong một lần, mỗi lần đẩy mã lên nhánh triển khai là hệ thống tự cập nhật, thay lần
lượt từng máy sau load balancer, không gián đoạn dịch vụ.

---

## Kiến trúc

Sơ đồ: [`kien-truc-aws.drawio`](kien-truc-aws.drawio) · Ghi chú thiết kế và các điểm bắt buộc khi
hiện thực: [`kien-truc-aws.md`](kien-truc-aws.md).

```
Người dùng ─► Route 53 (app.<tên-miền>, uỷ quyền từ DNS PA Việt Nam) ─ alias ─► ALB (HTTPS, chứng chỉ ACM)
                                                                             │ chỉ gửi tới máy khoẻ
                       /api/*, /hubs/*, /health → api       còn lại → web   │
                ┌────────────────────────────────────────────────────────────┤
                ├─► EC2 #1 · AZ A ─┐  Docker: web (nginx + React) + api (.NET) + ml (FastAPI)
                └─► EC2 #2 · AZ B ─┘  một Auto Scaling group: min 2, co giãn theo CPU, máy hỏng tự được thay
                       │
                       ▼
                RDS PostgreSQL + PostGIS (private subnet) · Single-AZ thường ngày, Multi-AZ khi demo

CI/CD: GitHub Actions (OIDC) → test → build image → ECR → ghi tag vào Parameter Store
       → ASG instance refresh: thay từng máy, chờ ALB báo khoẻ rồi mới thay máy tiếp theo
```

**Vì sao không CloudFront:** AWS từ chối CloudFront vì tài khoản chưa có lịch sử thanh toán. ALB thì
đã tạo thử thành công (2026-11-30), phí trừ vào credit.

**Mail:** tên miền gốc và mail server vẫn ở PA Việt Nam, không đụng tới. Chỉ thêm bản ghi NS cho
tên miền con `app`.

---

## Chi phí

Gói Free trả bằng credit — mọi dịch vụ dưới đây đều trừ vào credit (giá niêm yết `ap-southeast-1`).

| Hạng mục | Thường ngày | Khi demo |
|---|---|---|
| EC2 `t3.small` × 2 | $38,54 | $38,54 |
| ALB + LCU | ~$20,40 | ~$20,40 |
| IPv4 công khai × 4 (2 ALB, 2 EC2) | $14,60 | $14,60 |
| RDS `db.t4g.micro` + 20 GB | $21,01 (Single-AZ) | $42,75 (Multi-AZ) |
| Route 53 hosted zone · ACM | $0,50 | $0,50 |
| **Tổng theo bảng** | **~$95** | **~$117** |
| Thực tế (thêm EBS gốc, ECR/S3, log và alarm, truyền dữ liệu) | **~$100** | **~$122** |

> **Credit có hạn ($183 lúc 2026-11-30, chưa đủ 2 tháng chạy liên tục).** Phần `app/` (VPC, ALB, ASG,
> RDS) chỉ dựng khi làm việc hoặc demo, xong thì `terraform destroy` (giữ snapshot RDS). Phần
> `bootstrap/` (hosted zone, ACM, ECR, bucket, Budgets) giữ nguyên, nên dựng lại không phải đụng tới DNS.
>
> **Gói Free tự đóng tài khoản** khi hết credit hoặc tròn 6 tháng kể từ ngày mở, tuỳ điều kiện nào
> đến trước. Cảnh báo Budgets qua email là bắt buộc.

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
6. **Kiểm tra hạn mức vCPU:** Service Quotas → Amazon EC2 → *Running On-Demand Standard (A, C, D, H, I,
   M, R, T, Z) instances* (`L-1216C47A`). Cần **≥ 4** cho 2 máy `t3.small` (8 nếu muốn ASG lên 4 máy).
   Tài khoản mới có thể chỉ được 1–5 — thiếu thì bấm *Request increase* (miễn phí) trước khi apply.

---

## Quy trình triển khai

### 1 · Dựng hạ tầng bằng Terraform

Terraform chia hai phần (lý do: [`kien-truc-aws.md`](kien-truc-aws.md#terraform-chia-hai-phần)).

**Phần lâu dài — làm một lần:**

```bash
cd deploy/terraform/bootstrap
terraform init
terraform apply -var "domain=<tên-miền>" -var "subdomain=app" -var "budget_email=<email nhận cảnh báo>"
```

Tạo bucket state, Route 53 hosted zone, chứng chỉ ACM, ECR, bucket mô hình, role GitHub OIDC và
Budgets. Đầu ra in ra **4 nameserver** của hosted zone. Chứng chỉ ACM chỉ được cấp sau khi bước 2 có
hiệu lực (xác thực qua DNS); nếu `apply` chờ ở bước này, làm bước 2 rồi để nó chạy tiếp.

**Phần dựng/xoá theo nhu cầu:**

```bash
cd deploy/terraform/app
terraform init
terraform apply -var "ssh_public_key=$(cat ~/.ssh/kgs-aws.pub)" -var "admin_cidr=<IP của bạn>/32"
```

Tạo VPC 2 AZ, security group, ALB + 2 target group, launch template + Auto Scaling group, RDS
(khôi phục từ snapshot cuối nếu có), bản ghi alias, CloudWatch, CloudTrail và SNS.

### 2 · Uỷ quyền tên miền con ở PA Việt Nam

Trong trang quản trị DNS của PA Việt Nam, thêm 4 bản ghi **NS** cho `app` trỏ tới 4 nameserver vừa
in ra. **Không sửa bất kỳ bản ghi nào khác** — MX, SPF, DKIM, DMARC của mail giữ nguyên.

Kiểm tra sau vài phút:

```bash
nslookup -type=NS app.<tên-miền>
```

### 3 · Bí mật trong SSM Parameter Store

Làm một lần (tham số không bị xoá khi `destroy` phần `app/`). Mọi khoá nằm dưới `/kgs/prod/`, đúng tên
biến môi trường .NET đọc (dấu `:` viết thành `__`).

```bash
put() { aws ssm put-parameter --name "/kgs/prod/$1" --value "$2" \
        --type SecureString --overwrite --region ap-southeast-1; }

put "ConnectionStrings__PostgresDb" \
    "Host=<endpoint RDS>;Port=5432;Database=kgs;Username=<người dùng chính>;Password=...;SSL Mode=Require"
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
put "Groq__ApiKey"                     "..."   # trợ lý KiGi; thiếu thì trợ lý trả 503
put "Gemini__ApiKey"                   "..."   # giọng nói KiGi; thiếu thì ẩn nút micro
put "Analytics__ViewerHashSalt"        "$(openssl rand -hex 16)"
put "KGS_MODELS_BUCKET"                "<bucket mô hình, đầu ra bootstrap>"   # fetch-models.sh đọc
```

> **Quan trọng:** migration tự chạy `CREATE EXTENSION postgis`, nên chuỗi kết nối phải dùng **người
> dùng chính** của RDS (có vai trò `rds_superuser`). Người dùng thường làm migration dừng ngay bước đầu.
>
> **Mail:** EC2 chặn cổng 25 ra ngoài; dùng cổng 587 hoặc 465 của máy chủ mail PA Việt Nam.
>
> **Cấu hình không bí mật** đặt thẳng trong `docker-compose.prod.yml`, không cần đưa vào Parameter Store:
> `ASPNETCORE_ENVIRONMENT=Production`, `Valuation__BaseUrl=http://ml:8000`, `RunMigrations=true`.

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
| Secret | `VITE_MAPBOX_TOKEN` | Mapbox token (thiếu thì bản đồ dùng Leaflet) |
| Variable | `AWS_REGION` | `ap-southeast-1` |
| Variable | `ECR_REGISTRY` | đầu ra Terraform |
| Variable | `ASG_NAME` | đầu ra Terraform |
| Variable | `APP_DOMAIN` | `app.<tên-miền>` |

`VITE_API_BASE_URL` không cần khai báo: workflow build web với `/api` (cùng tên miền với giao diện,
nên không phải cấu hình CORS).

### 6 · Chạy thử

Actions → Deploy → Run workflow. Thứ tự đúng: test → build 3 image → đẩy ECR → ghi tag vào Parameter
Store → instance refresh (thay máy #1, chờ ALB báo khoẻ, thay máy #2). Mỗi máy mất khoảng 5 phút.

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
| Bật HA cơ sở dữ liệu | Trong `deploy/terraform/app`: `terraform apply -var "rds_multi_az=true"` — làm **trước** tuần demo. Gói Free chưa chắc cho Multi-AZ: thử một lần sớm |
| Tắt sau demo | `terraform apply -var "rds_multi_az=false"` |
| Tắt hạ tầng khi không dùng | Trong `deploy/terraform/app`: `terraform destroy` (RDS để lại snapshot cuối). **Không** destroy `bootstrap/` |

---

## Khi có sự cố

| Triệu chứng | Nguyên nhân thường gặp |
|---|---|
| ALB trả 502 / 503 | Chưa có máy nào khoẻ trong target group. Xem EC2 → Target groups → Targets; SSH vào máy, `docker compose logs api` |
| Instance refresh dừng / tự huỷ | Máy mới không khoẻ trong grace period: sai chuỗi kết nối RDS, nhóm bảo mật RDS chưa cho EC2 vào, hoặc thiếu tham số trong Parameter Store |
| `terraform apply` treo ở chứng chỉ ACM | Bản ghi NS ở PA Việt Nam chưa có hiệu lực |
| SSH báo *Connection timed out* | IP của bạn đã đổi (mạng gia đình thường đổi IP) → chạy lại `terraform apply` với `admin_cidr` mới |
| MobaXterm cảnh báo host key đã đổi | ASG vừa thay máy, đây là máy mới — chấp nhận khoá mới |
| ASG không dựng đủ máy | Hạn mức vCPU (`L-1216C47A`) thấp hơn số máy × 2 — xin nâng trong Service Quotas |
| `/api/valuation/model-info` báo `loaded: false` | Bucket mô hình rỗng hoặc thiếu `avm.txt`; chạy lại `fetch-models.sh` |
| Container `ml` bị giết liên tục | Hết RAM; kiểm tra `free -h`, swap phải được bật trong user data |
| Migration dừng ở `CREATE EXTENSION postgis` | Chuỗi kết nối không dùng người dùng chính của RDS |
| Link xác nhận email / đặt lại mật khẩu báo token không hợp lệ | Khoá ASP.NET Data Protection không được lưu chung (phải lưu vào cơ sở dữ liệu) |
| Thông báo realtime lúc có lúc không | Client SignalR chưa nối thẳng WebSocket (`skipNegotiation`), hoặc thông báo phát từ máy kia khi chưa có backplane |

## Truy cập máy chủ bằng SSH (MobaXterm)

Máy do Auto Scaling group dựng nên **IP công khai đổi mỗi khi máy được thay**. Tra IP hiện tại:

```bash
aws ec2 describe-instances --region ap-southeast-1   --filters "Name=tag:aws:autoscaling:groupName,Values=<tên ASG>" "Name=instance-state-name,Values=running"   --query "Reservations[].Instances[].[Placement.AvailabilityZone,PublicIpAddress]" --output table
```

MobaXterm → **Session → SSH**:

| Mục | Giá trị |
|---|---|
| Remote host | IP công khai của máy (lệnh trên) |
| Specify username | `ec2-user` |
| Port | `22` |
| Advanced SSH settings → Use private key | `~/.ssh/kgs-aws` (hoặc tệp `.ppk` từ MobaKeyGen) |

Hoặc từ terminal: `ssh -i ~/.ssh/kgs-aws ec2-user@<IP máy>`.

Trên máy, ứng dụng nằm ở `/opt/kgs`:

```bash
cd /opt/kgs && docker compose ps          # trạng thái 3 container
docker compose logs -f api                # log API
free -h                                   # RAM / swap
```

**Bảo mật:** cổng 22 chỉ mở cho IP trong `admin_cidr`, chỉ chấp nhận đăng nhập bằng khoá (tắt mật khẩu
và root). Không bao giờ đặt `admin_cidr` là `0.0.0.0/0`. Pipeline CI/CD **không** dùng SSH — nó thay
máy bằng instance refresh, nên không cần mở cổng 22 cho GitHub. Sửa tay trên một máy sẽ mất khi máy
bị thay; mọi thay đổi lâu dài phải đi qua mã và pipeline.

## Quay lui một bản

Mọi ảnh gắn thẻ theo SHA của commit; quay lui là chạy lại workflow triển khai với SHA cũ (workflow ghi
lại tag cũ vào Parameter Store và chạy instance refresh). Mã quay lui được, nhưng migration cơ sở dữ liệu thì
không — mọi migration nên tương thích ngược.
