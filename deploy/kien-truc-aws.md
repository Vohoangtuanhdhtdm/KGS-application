# Kiến trúc triển khai AWS — ghi chú đi kèm sơ đồ

Sơ đồ: [`kien-truc-aws.drawio`](kien-truc-aws.drawio). Vùng `ap-southeast-1` (Singapore).

## Vì sao không có ALB / CloudFront / WAF

Tài khoản đang ở gói Free (trả bằng credit). AWS đã từ chối quyền dùng CloudFront vì chưa có lịch sử
thanh toán; load balancer bị chặn theo cùng điều kiện; WAF chỉ gắn được vào ALB/CloudFront/API Gateway.
HA vì vậy được làm ở tầng DNS bằng Route 53. Terraform giữ công tắc `use_alb` để chuyển sang ALB khi
tài khoản được mở khoá.

## Thành phần

| Lớp | Thành phần |
|---|---|
| DNS | PA Việt Nam giữ DNS gốc + mail; chỉ uỷ quyền `app.<tên-miền>` (bản ghi NS) sang Route 53 |
| Định tuyến | Route 53 multivalue answer: 2 bản ghi A (2 Elastic IP), mỗi bản ghi gắn một health check HTTPS `/health` |
| Máy chủ | 2 × EC2 `t3.small` ở 2 AZ, public subnet, mỗi máy một ASG (min = max = 1); Docker: Caddy + web + api + ml |
| Dữ liệu | RDS PostgreSQL + PostGIS `db.t4g.micro`, private subnet 2 AZ; Single-AZ thường ngày, Multi-AZ khi demo |
| Lưu trữ | ECR (image web, api, ml) · S3 (mô hình ML, chứng chỉ TLS dùng chung, Terraform state) |
| CI/CD | GitHub Actions (OIDC) → ECR → SSM Run Command cập nhật ASG A, chờ `/health`, rồi ASG B |
| Giám sát, bảo mật | CloudWatch, CloudTrail, SNS, SSM Parameter Store, IAM, Budgets |
| Quản trị máy | SSH bằng khoá (MobaXterm), cổng 22 chỉ mở cho IP quản trị; CI/CD vẫn dùng SSM Run Command |

## Những điểm bắt buộc khi hiện thực (từ đợt review)

1. **Health check Route 53:** đặt *Host name* = `app.<tên-miền>` và bật *Enable SNI* — Caddy không bắt tay TLS
   với IP trần. Health check không kiểm chứng chỉ. Metric và alarm của health check chỉ có ở `us-east-1`
   → SNS topic cho các alarm đó phải ở `us-east-1`.
2. **Thời gian chuyển máy thực tế ~2–3 phút** (3 lần kiểm × 30 giây + TTL 60 giây); máy khách còn IP kia
   có thể tự thử lại sớm hơn.
3. **Elastic IP + ASG:** user data gọi `aws ec2 associate-address --allow-reassociation`; role cần
   `ec2:AssociateAddress`. Subnet phải tự gán IPv4 công khai để máy mới gọi được EC2 API trước khi gắn EIP.
4. **Chứng chỉ Let's Encrypt:** giới hạn 5 chứng chỉ / cùng tên / 7 ngày. Lưu chứng chỉ trên S3
   (module lưu trữ S3 của Caddy) để hai máy và các lần thay máy dùng chung, không xin lại.
   Caddy build kèm `caddy-dns/route53`; quyền Route 53 giới hạn vào bản ghi `_acme-challenge`.
5. **IMDSv2** với hop limit 2 để container Caddy dùng được instance role.
6. **Tự phát hiện ứng dụng hỏng:** health check của ASG chỉ xem trạng thái máy; thêm script tự kiểm
   `/health` để đánh dấu máy unhealthy cho ASG thay.
7. **Ứng dụng không giữ trạng thái:** JWT + chia sẻ khoá ASP.NET Data Protection giữa hai máy.
8. **t3 ở chế độ Standard** (không Unlimited) để tránh phí CPU; 2 GB RAM cho 4 container là chật →
   thêm swap. (`t3.medium` không nằm trong danh sách Free plan.)
9. **Security group:** EC2 mở 80/443 cho Internet; **22 chỉ cho `admin_cidr`** (IP quản trị /32,
   không bao giờ `0.0.0.0/0`); RDS chỉ nhận 5432 từ SG của EC2.
10. **SSH:** cặp khoá ed25519 tạo trên máy quản trị, Terraform chỉ nhận khoá công khai (`aws_key_pair`);
    sshd tắt `PasswordAuthentication` và `PermitRootLogin`. SSM agent vẫn giữ vì CI/CD dùng Run Command
    (GitHub Actions không SSH vào máy — nếu làm vậy phải mở 22 cho cả dải IP của GitHub).
    Khi ASG dựng máy mới, host key đổi → MobaXterm sẽ cảnh báo; chấp nhận khoá mới là đúng.
11. **OIDC GitHub:** trust giới hạn `repo:<owner>/<repo>:ref:refs/heads/<nhánh>`.
12. Bật Multi-AZ **trước** tuần demo (không gián đoạn nhưng tăng tải I/O khi tạo standby).

## Chi phí (giá niêm yết ap-southeast-1, 730 giờ/tháng)

| Hạng mục | Mỗi tháng |
|---|---|
| EC2 `t3.small` × 2 ($0,0264/giờ) | $38,54 |
| Elastic IP × 2 ($0,005/giờ) | $7,30 |
| RDS `db.t4g.micro` Single-AZ / Multi-AZ | $18,25 / $37,23 |
| RDS 20 GB lưu trữ Single-AZ / Multi-AZ | $2,76 / $5,52 |
| Route 53 hosted zone + 2 health check HTTPS | $3,50 |
| **Tổng (chưa gồm EBS gốc, log, truyền dữ liệu)** | **~$70 / ~$92** |
