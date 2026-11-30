# Kiến trúc triển khai AWS — ghi chú đi kèm sơ đồ

Sơ đồ: [`kien-truc-aws.drawio`](kien-truc-aws.drawio). Vùng `ap-southeast-1` (Singapore).

## Vì sao chọn ALB, và vì sao vẫn không có CloudFront

- **ALB dùng được:** ngày 2026-11-30 đã tạo thử thành công một Application Load Balancer trên tài khoản
  (gói Free mới; phí ALB trừ vào credit). Vì vậy HA được làm bằng load balancer thay cho cách cũ
  (Route 53 multivalue + Elastic IP), chuyển máy trong vài giây thay vì 2–3 phút.
- **CloudFront bị từ chối:** AWS Support đã từ chối vì tài khoản chưa có lịch sử thanh toán. Ứng dụng
  không cần CDN để đạt mục tiêu CI/CD + HA nên bỏ hẳn; WAF cũng bỏ vì tốn thêm credit.
- **Auto Scaling group làm đúng nghĩa:** một nhóm trải 2 AZ, `min = desired = 2`, `max = 4`, co giãn theo
  CPU trung bình, kiểm tra sức khoẻ bằng health check của ALB (máy ứng dụng hỏng cũng bị thay).

## Thành phần

| Lớp | Thành phần |
|---|---|
| DNS | PA Việt Nam giữ DNS gốc + mail; chỉ uỷ quyền `app.<tên-miền>` (bản ghi NS) sang Route 53; bản ghi alias A → ALB |
| Cân bằng tải | ALB internet-facing ở 2 public subnet; 443 dùng chứng chỉ ACM (xác thực DNS tự động), 80 chuyển hướng sang 443 |
| Định tuyến | `/api/*`, `/hubs/*`, `/health` → target group **api** (cổng 8080); còn lại → target group **web** (nginx, cổng 80) |
| Máy chủ | 1 Auto Scaling group, 2 × EC2 `t3.small` ở 2 AZ, public subnet; Docker: web + api + ml |
| Dữ liệu | RDS PostgreSQL + PostGIS `db.t4g.micro`, private subnet 2 AZ; Single-AZ thường ngày, Multi-AZ khi demo |
| Lưu trữ | ECR (image web, api, ml) · S3 (mô hình ML, Terraform state) · Parameter Store (bí mật, tag image đang chạy) |
| CI/CD | GitHub Actions (OIDC) → test → build → ECR → ghi tag vào Parameter Store → ASG *instance refresh* |
| Giám sát, bảo mật | CloudWatch, CloudTrail, SNS, ACM, IAM, Budgets |
| Quản trị máy | SSH bằng khoá (MobaXterm), cổng 22 chỉ mở cho IP quản trị |

## Những điểm bắt buộc khi hiện thực

1. **Không NAT Gateway** (~$43/tháng): EC2 ở public subnet có IPv4 công khai để kéo image và gọi API
   bên ngoài, nhưng security group chỉ nhận 80/8080 **từ security group của ALB**, nên Internet không
   gọi thẳng vào máy được.
2. **Security group:** ALB mở 80/443 cho Internet; EC2 nhận 80/8080 từ SG ALB và **22 chỉ từ
   `admin_cidr`** (IP /32, không bao giờ `0.0.0.0/0`); RDS chỉ nhận 5432 từ SG EC2.
3. **Health check:** target group api kiểm `/health` (đã có ở `Program.cs`), web kiểm `/`.
   ASG dùng `health_check_type = "ELB"`, grace period ~300 giây (máy mới cần kéo image và mô hình).
4. **Migration chạy một lần:** EF Core 8 không tự khoá khi migrate, hai máy khởi động cùng lúc sẽ chạy
   migration chồng nhau. Bọc `MigrateAsync()` bằng `pg_advisory_lock` của PostgreSQL.
5. **Ứng dụng không giữ trạng thái:** JWT + chia sẻ khoá ASP.NET Data Protection giữa các máy
   (lưu vào cơ sở dữ liệu), nếu không người dùng bị đăng xuất khi ALB chuyển máy.
6. **SignalR qua nhiều máy:** bật sticky session (cookie của ALB) trên target group api để kết nối
   không nhảy máy. Một thông báo phát từ máy A **không tới** người dùng đang nối vào máy B; cần
   backplane (ElastiCache Redis, thêm ~$12/tháng) hoặc chấp nhận người dùng thấy thông báo khi tải lại
   danh sách. Quyết định khi hiện thực.
7. **Instance refresh:** `MinHealthyPercentage = 50` — thay lần lượt từng máy (tắt một, dựng một),
   không vượt hạn mức vCPU. Tag image đọc từ Parameter Store lúc máy khởi động, nên quay lui chỉ là ghi
   lại tag cũ và refresh.
8. **Hạn mức vCPU:** tài khoản mới ~5 vCPU → thực tế chỉ chạy được 2 máy `t3.small`. Muốn `max = 4`
   chạy thật phải xin nâng *Running On-Demand Standard instances* lên 8 vCPU (miễn phí, qua Service Quotas).
9. **t3 ở chế độ Standard** (không Unlimited) để tránh phí CPU; 2 GB RAM cho 3 container là chật →
   thêm swap. (`t3.medium` không nằm trong danh sách Free plan.)
10. **IMDSv2** bắt buộc; instance role chỉ có quyền đọc ECR, đọc `/kgs/prod/*`, đọc bucket mô hình.
11. **SSH:** cặp khoá ed25519 tạo trên máy quản trị, Terraform chỉ nhận khoá công khai (`aws_key_pair`);
    sshd tắt `PasswordAuthentication` và `PermitRootLogin`. Máy do ASG dựng nên **IP công khai đổi**
    mỗi lần thay máy — tra IP hiện tại bằng lệnh trong README; host key cũng đổi.
12. **OIDC GitHub:** trust giới hạn `repo:<owner>/<repo>:ref:refs/heads/<nhánh>`; quyền chỉ gồm đẩy
    ECR, ghi tham số tag image, gọi `autoscaling:StartInstanceRefresh` / `Describe*`.
13. Bật Multi-AZ **trước** tuần demo (không gián đoạn nhưng tăng tải I/O khi tạo standby).

## Chi phí (giá niêm yết ap-southeast-1, 730 giờ/tháng)

| Hạng mục | Mỗi tháng |
|---|---|
| EC2 `t3.small` × 2 ($0,0264/giờ) | $38,54 |
| ALB ($0,0252/giờ) + LCU ($0,008/LCU-giờ, tải thấp) | $18,40 + ~$2 |
| IPv4 công khai: 2 của ALB + 2 của EC2 ($0,005/giờ mỗi địa chỉ) | $14,60 |
| RDS `db.t4g.micro` + 20 GB, Single-AZ / Multi-AZ | $21,01 / $42,75 |
| Route 53 hosted zone (truy vấn alias miễn phí) · ACM | $0,50 · $0 |
| **Tổng (chưa gồm EBS gốc, log, truyền dữ liệu)** | **~$95 / ~$117** |

Credit hiện có **$183,16** (2026-11-30) → chạy liên tục được chưa tới 2 tháng. Chỉ dựng hạ tầng khi
làm việc hoặc demo (`terraform apply`), xoá khi xong (`terraform destroy`, giữ snapshot RDS).
