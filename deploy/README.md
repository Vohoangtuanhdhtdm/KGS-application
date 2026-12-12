# Triển khai KGS lên AWS

Hạ tầng dựng bằng Terraform (`deploy/terraform/`), triển khai bằng GitHub Actions
(`.github/workflows/deploy.yml`). Sau khi dựng xong một lần, mỗi lần đẩy mã lên nhánh
`final_bctn_bigfortune` là hệ thống tự cập nhật: thay lần lượt từng máy sau load balancer, không
gián đoạn dịch vụ.

---

## Kiến trúc

Sơ đồ: [`kien-truc-aws.drawio`](kien-truc-aws.drawio) · Ghi chú thiết kế, phạm vi HA và các điểm bắt
buộc: [`kien-truc-aws.md`](kien-truc-aws.md).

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

CI/CD: GitHub Actions (OIDC) → test → build 3 ảnh → ECR → ghi tag vào Parameter Store
       → ASG instance refresh: thay từng máy, chờ ALB báo khoẻ rồi mới thay máy tiếp theo
```

**Mail:** tên miền gốc và mail server vẫn ở PA Việt Nam, không đụng tới. Chỉ thêm bản ghi NS cho
tên miền con `app`.

### Tệp trong thư mục này

| Tệp | Vai trò |
|---|---|
| `terraform/bootstrap/` | Hạ tầng lâu dài: hosted zone, ACM, ECR, bucket, role GitHub OIDC, CloudTrail, Budgets |
| `terraform/app/` | Hạ tầng dựng/xoá theo nhu cầu: VPC, security group, ALB, ASG, RDS, CloudWatch, SNS |
| `terraform/app/user-data.sh.tftpl` | Chạy khi máy mới khởi động: cài Docker, swap, khoá SSH, gọi `start.sh` |
| `start.sh` | Trên máy: đọc tag + bí mật từ Parameter Store, tải mô hình, `docker compose up`, chờ lành |
| `docker-compose.prod.yml` | 3 container web, api, ml (trên máy là `/opt/kgs/docker-compose.yml`) |
| `fetch-models.sh` | Đồng bộ mô hình định giá từ S3 |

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

> **Credit có hạn ($183 lúc 2026-11-30, chưa đủ 2 tháng chạy liên tục).** Phần `app/` chỉ dựng khi
> làm việc hoặc demo, xong thì `terraform destroy` (giữ snapshot RDS). Phần `bootstrap/` giữ
> nguyên (vài đô mỗi tháng), nên dựng lại không phải đụng tới DNS.
>
> **Gói Free tự đóng tài khoản** khi hết credit hoặc tròn 6 tháng kể từ ngày mở, tuỳ điều kiện nào
> đến trước. Budgets (do bootstrap tạo) gửi cảnh báo qua email ở 50 / 80 / 100%.

---

## Chuẩn bị một lần

1. Cài công cụ: `winget install Amazon.AWSCLI Hashicorp.Terraform`
2. Đăng nhập AWS: `aws configure` (vùng `ap-southeast-1`).
3. Biết tên miền gốc ở PA Việt Nam; tên miền con mặc định là `app.<tên-miền>`.
4. Tạo cặp khoá SSH trên máy của bạn (khoá riêng không rời máy; Terraform chỉ nhận khoá công khai):

   ```bash
   ssh-keygen -t ed25519 -f ~/.ssh/kgs-aws -C "kgs-admin"
   ```

   Hoặc **Tools → MobaKeyGen** trong MobaXterm (EdDSA/Ed25519, lưu khoá riêng `.ppk`, chép phần
   *Public key for pasting into OpenSSH authorized_keys*).
5. Lấy IP công khai hiện tại của bạn (mở `https://checkip.amazonaws.com`).
6. **Kiểm tra hạn mức vCPU:** Service Quotas → Amazon EC2 → *Running On-Demand Standard (A, C, D, H, I,
   M, R, T, Z) instances* (`L-1216C47A`). Cần **≥ 4** cho 2 máy `t3.small` (8 nếu muốn ASG lên 4 máy).
   Thiếu thì *Request increase* (miễn phí, có thể mất vài ngày).

---

## Dựng lần đầu

Làm đúng thứ tự: phần `app/` cần ảnh đã có trong ECR và bí mật đã có trong Parameter Store, nếu không
máy mới khởi động sẽ không lành và `apply` chờ tới khi hết giờ.

### 1 · Bootstrap (một lần)

```bash
cd deploy/terraform/bootstrap
terraform init
# Dựng hosted zone trước để có nameserver (ACM cần NS ở PA thì mới xác thực được):
terraform apply -target=aws_route53_zone.app -var "domain=<tên-miền>" -var "budget_email=<email>"
terraform output nameservers
```

### 2 · Uỷ quyền tên miền con ở PA Việt Nam

Trong trang quản trị DNS của PA Việt Nam, thêm 4 bản ghi **NS** cho `app` trỏ tới 4 nameserver vừa in
ra, TTL 86400. **Không sửa bản ghi nào khác** — MX, SPF, DKIM, DMARC của mail giữ nguyên. Kiểm tra:

```bash
nslookup -type=NS app.<tên-miền>
```

Khi đã thấy 4 nameserver của AWS, chạy nốt bootstrap (chờ ACM cấp chứng chỉ, thường vài phút):

```bash
terraform apply -var "domain=<tên-miền>" -var "budget_email=<email>"
terraform output   # ghi lại: tfstate_bucket, artifacts_bucket, ecr_registry, github_deploy_role_arn
```

State của bootstrap nằm ở `deploy/terraform/bootstrap/terraform.tfstate` trên máy bạn (đã
`.gitignore`) — giữ tệp này cẩn thận.

### 3 · Bí mật trong Parameter Store

Làm một lần (không bị xoá khi `destroy` phần `app/`). Khoá nằm dưới `/kgs/prod/`, đúng tên biến môi
trường .NET đọc (dấu `:` viết thành `__`). **Chuỗi kết nối RDS không cần nhập** — phần `app/` tự ghi.

```bash
put() { aws ssm put-parameter --name "/kgs/prod/$1" --value "$2" \
        --type SecureString --overwrite --region ap-southeast-1; }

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
```

> **Mail:** EC2 chặn cổng 25 ra ngoài; dùng cổng 587 hoặc 465 của máy chủ mail PA Việt Nam.
>
> **Cấu hình không bí mật** nằm sẵn trong `docker-compose.prod.yml`: `ASPNETCORE_ENVIRONMENT`,
> `Valuation__BaseUrl=http://ml:8000`, `RunMigrations=true`.

### 4 · Tải mô hình định giá lên S3

Mô hình (~39 MB) không nằm trong ảnh Docker; mỗi máy tải về khi khởi động.

```bash
aws s3 sync ml-service/models/ "s3://<artifacts_bucket>/models/"
```

### 5 · Khai báo trong GitHub

Settings → Secrets and variables → Actions. Role triển khai chỉ tin đúng
`repo:Vohoangtuanhdhtdm@121412803/KGS-application@1353085000:ref:refs/heads/final_bctn_bigfortune`
(dạng *immutable subject* mà kho này đang bật, kèm mã số chủ kho và kho; đổi kho thì sửa
`github_owner_id`, `github_repository_id` trong `terraform/bootstrap/variables.tf`).

| Loại | Tên | Giá trị |
|---|---|---|
| Secret | `AWS_DEPLOY_ROLE_ARN` | đầu ra bootstrap `github_deploy_role_arn` |
| Secret | `VITE_GOOGLE_CLIENT_ID` | Google OAuth Client ID |
| Secret | `VITE_MAPBOX_TOKEN` | Mapbox token (thiếu thì bản đồ dùng Leaflet) |
| Variable | `AWS_REGION` | `ap-southeast-1` |
| Variable | `ECR_REGISTRY` | đầu ra bootstrap `ecr_registry` |
| Variable | `ARTIFACTS_BUCKET` | đầu ra bootstrap `artifacts_bucket` |
| Variable | `ASG_NAME` | `kgs-app` |
| Variable | `APP_DOMAIN` | `app.<tên-miền>` |

`VITE_API_BASE_URL` không cần khai báo: workflow build web với `/api` (cùng tên miền với giao diện,
nên không cần CORS).

### 6 · Dựng ảnh lần đầu

Actions → **Deploy** → Run workflow (nhánh `final_bctn_bigfortune`). Lượt này chạy test, dựng 3 ảnh,
đẩy ECR và ghi tag; bước thay máy tự bỏ qua vì phần `app/` chưa có.

### 7 · Dựng phần app

```bash
cd deploy/terraform/app
terraform init -backend-config="bucket=<tfstate_bucket>"
terraform apply \
  -var "domain=<tên-miền>" \
  -var "ssh_public_key=$(cat ~/.ssh/kgs-aws.pub)" \
  -var "admin_cidr=<IP của bạn>/32" \
  -var "alert_email=<email>"
```

Mất khoảng 15–20 phút (RDS lâu nhất). `apply` chỉ xong khi 2 máy đã khoẻ sau ALB. AWS gửi thư xác nhận
đăng ký SNS tới `alert_email` — bấm link để nhận cảnh báo.

Lần đầu này nên thử luôn Multi-AZ (`-var "rds_multi_az=true"`) để biết gói Free có cho phép không,
rồi tắt lại.

### 8 · Kiểm tra

```bash
curl https://app.<tên-miền>/health                       # {"status":"ok"}
curl https://app.<tên-miền>/api/listings/areas           # JSON danh sách khu vực
curl https://app.<tên-miền>/api/valuation/model-info     # loaded: true
curl -I https://app.<tên-miền>/tin-dang                  # 200 (giao diện SPA)
```

---

## Hằng ngày

| Việc | Cách làm |
|---|---|
| Triển khai bản mới | Đẩy mã (hoặc merge PR) vào `final_bctn_bigfortune`. Mỗi máy mất ~5–7 phút để thay |
| Quay lui | Actions → Deploy → Run workflow, `image_tag` = SHA bản cũ (phải còn trong 15 bản gần nhất) |
| Tắt hạ tầng | Trong `deploy/terraform/app`: `terraform destroy` với các `-var` như lúc apply. RDS để lại snapshot cuối — ghi lại tên in ở đầu ra `rds_final_snapshot`. **Không** destroy `bootstrap/` |
| Bật lại | `terraform apply` như bước 7, thêm `-var "rds_snapshot_id=<tên snapshot cuối>"` để giữ dữ liệu |
| Bật HA cơ sở dữ liệu khi demo | `terraform apply ... -var "rds_multi_az=true"` — làm **trước** tuần demo |
| Tắt sau demo | `terraform apply ... -var "rds_multi_az=false"` |
| Cập nhật AMI Amazon Linux | `terraform apply ... -replace=aws_launch_template.app` (AMI được ghim để apply thường không tự thay máy) |

Danh sách snapshot: `aws rds describe-db-snapshots --query "DBSnapshots[].[DBSnapshotIdentifier,SnapshotCreateTime]" --output table`

---

## Truy cập máy chủ bằng SSH (MobaXterm)

Máy do Auto Scaling group dựng nên **IP công khai đổi mỗi khi máy được thay**. Tra IP hiện tại:

```bash
aws ec2 describe-instances --region ap-southeast-1 \
  --filters "Name=tag:aws:autoscaling:groupName,Values=kgs-app" "Name=instance-state-name,Values=running" \
  --query "Reservations[].Instances[].[Placement.AvailabilityZone,PublicIpAddress]" --output table
```

MobaXterm → **Session → SSH**:

| Mục | Giá trị |
|---|---|
| Remote host | IP công khai của máy (lệnh trên) |
| Specify username | `ec2-user` |
| Port | `22` |
| Advanced SSH settings → Use private key | `~/.ssh/kgs-aws` (hoặc tệp `.ppk` từ MobaKeyGen) |

Hoặc từ terminal: `ssh -i ~/.ssh/kgs-aws ec2-user@<IP máy>`.

Trên máy, ứng dụng nằm ở `/opt/kgs`. Lệnh `docker compose` cần `sudo`: `start.sh` ghi `.env` và
`app.env` (chứa bí mật) với quyền chỉ `root` đọc được, nên chạy bằng `ec2-user` sẽ báo
`open /opt/kgs/.env: permission denied`.

```bash
cd /opt/kgs && sudo docker compose ps     # trạng thái 3 container
sudo docker compose logs -f api           # log API (cũng có trên CloudWatch Logs, nhóm /kgs/app)
sudo cat /var/log/cloud-init-output.log   # log lúc máy khởi động (user data + start.sh)
free -h                                   # RAM / swap
```

**Bảo mật:** cổng 22 chỉ mở cho IP trong `admin_cidr` (Terraform từ chối mọi giá trị không phải /32),
chỉ chấp nhận đăng nhập bằng khoá (tắt mật khẩu và root). Pipeline CI/CD **không** dùng SSH. Sửa tay
trên một máy sẽ mất khi máy bị thay; mọi thay đổi lâu dài phải đi qua mã và pipeline.

---

## Khi có sự cố

| Triệu chứng | Nguyên nhân thường gặp |
|---|---|
| `terraform apply` bootstrap treo ở chứng chỉ ACM | Bản ghi NS ở PA Việt Nam chưa có hiệu lực |
| `terraform apply` app báo không tìm thấy chứng chỉ / hosted zone | Bootstrap chưa chạy xong, hoặc `domain` khác lúc chạy bootstrap |
| `terraform apply` app chờ lâu rồi lỗi ở Auto Scaling group | Máy mới không khoẻ: chưa có ảnh trong ECR (làm bước 6), thiếu bí mật, hoặc thiếu mô hình. SSH vào máy, xem `/var/log/cloud-init-output.log` |
| ALB trả 502 / 503 | Chưa có máy nào khoẻ trong target group. EC2 → Target groups → Targets |
| Instance refresh thất bại | Máy mới không khoẻ trong thời gian khởi động — xem log khởi động như trên |
| Workflow lỗi ở "Kiểm tra ảnh" khi quay lui | SHA đó chưa từng dựng hoặc đã bị dọn (chỉ giữ 15 bản) |
| SSH báo *Connection timed out* | IP của bạn đã đổi → chạy lại `terraform apply` với `admin_cidr` mới |
| MobaXterm cảnh báo host key đã đổi | ASG vừa thay máy, đây là máy mới — chấp nhận khoá mới |
| ASG không dựng đủ máy | Hạn mức vCPU (`L-1216C47A`) thấp hơn số máy × 2 — xin nâng trong Service Quotas |
| `/api/valuation/model-info` báo `loaded: false` | Bucket chưa có `models/avm.txt` — làm lại bước 4 |
| Container `ml` bị giết liên tục | Hết RAM; kiểm tra `free -h` (swap 2 GB do user data bật) |
| Migration dừng ở `CREATE EXTENSION postgis` | Chuỗi kết nối không dùng người dùng chính của RDS (Terraform đã dùng đúng — kiểm tra có ai sửa tay tham số không) |
| Link xác nhận email / đặt lại mật khẩu báo token không hợp lệ | Khoá Data Protection chưa vào cơ sở dữ liệu (bảng `DataProtectionKeys`) |
| `start.sh` báo tham số chứa dấu nháy đơn | Đổi giá trị đó trong Parameter Store (định dạng env_file không thoát được `'`) |
| Không nhận email cảnh báo | Chưa bấm xác nhận thư đăng ký SNS / Budgets |

---

## Quay lui một bản

Mọi ảnh gắn thẻ theo SHA của commit; quay lui là Run workflow với SHA cũ (workflow ghi lại tag cũ vào
Parameter Store và chạy instance refresh). Mã quay lui được, nhưng migration cơ sở dữ liệu thì
không — mọi migration nên tương thích ngược, vì trong lúc thay máy có lúc bản cũ và bản mới cùng chạy.
