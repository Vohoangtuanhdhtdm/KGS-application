# Kiến trúc triển khai AWS — ghi chú đi kèm sơ đồ

Sơ đồ: [`kien-truc-aws.drawio`](kien-truc-aws.drawio). Vùng `ap-southeast-1` (Singapore).

## Vì sao chọn ALB, và vì sao vẫn không có CloudFront

- **ALB dùng được:** ngày 2026-11-30 đã tạo thử thành công một Application Load Balancer trên tài khoản
  (gói Free mới; phí ALB trừ vào credit). Vì vậy HA được làm bằng load balancer thay cho cách cũ
  (Route 53 multivalue + Elastic IP): máy hỏng bị loại khỏi ALB sau ~20 giây (health check 10 giây ×
  2 lần) thay vì 2–3 phút chờ DNS.
- **CloudFront bị từ chối:** AWS Support đã từ chối vì tài khoản chưa có lịch sử thanh toán. Ứng dụng
  không cần CDN để đạt mục tiêu CI/CD + HA nên bỏ hẳn; WAF cũng bỏ vì tốn thêm credit.
- **Auto Scaling group làm đúng nghĩa:** một nhóm trải 2 AZ, `min = desired = 2`, `max = 4`, co giãn theo
  CPU trung bình, kiểm tra sức khoẻ bằng health check của ALB (máy ứng dụng hỏng cũng bị thay).

## Phạm vi HA (đã chốt 2026-11-30)

Hệ thống chịu được **hỏng một máy hoặc một AZ** trong vùng Singapore; không có dự phòng liên vùng (DR).

| Tầng | Ngày thường | Khi demo |
|---|---|---|
| Route 53, ALB, ECR, S3, Parameter Store | HA (dịch vụ do AWS vận hành nhiều AZ) | HA |
| EC2 + ASG | HA — ALB bỏ máy hỏng sau ~20 giây, ASG dựng máy thay ~5 phút | HA |
| RDS | **Single-AZ — điểm lỗi đơn duy nhất** (chấp nhận để tiết kiệm credit) | **Multi-AZ** — chuyển sang standby ~1–2 phút |

Quyết định: chỉ bật Multi-AZ khi demo; thử bật ngay lần dựng đầu tiên để biết gói Free có cho phép.
Giới hạn đã biết: trong lúc instance refresh chỉ còn 1 máy phục vụ; khi một máy hỏng, máy còn lại gánh
toàn bộ tải.

**Kiểm chứng khi demo:** (1) terminate một EC2 trong khi `curl` mỗi giây — không lỗi, ASG dựng máy mới;
(2) RDS *Reboot with failover* — gián đoạn ~1–2 phút rồi tự hồi phục; (3) đẩy một commit trong khi
`curl` — instance refresh không gây lỗi.

## Thành phần

| Lớp | Thành phần |
|---|---|
| DNS | PA Việt Nam giữ DNS gốc + mail; chỉ uỷ quyền `app.<tên-miền>` (bản ghi NS) sang Route 53; bản ghi alias A → ALB |
| Cân bằng tải | ALB internet-facing ở 2 public subnet; 443 dùng chứng chỉ ACM (xác thực DNS), 80 chuyển hướng sang 443 |
| Định tuyến | `/api/*`, `/hubs/*`, `/health` → target group **api** (cổng 8080); còn lại → target group **web** (nginx, cổng 80) |
| Máy chủ | 1 Auto Scaling group, 2 × EC2 `t3.small` ở 2 AZ, public subnet; Docker: web + api + ml |
| Dữ liệu | RDS PostgreSQL + PostGIS `db.t4g.micro`, private subnet 2 AZ; Single-AZ thường ngày, Multi-AZ khi demo |
| Lưu trữ | ECR (image web, api, ml) · S3 (mô hình ML, Terraform state) · Parameter Store (bí mật, tag image đang chạy) |
| CI/CD | GitHub Actions (OIDC) → test → build → ECR → ghi tag vào Parameter Store → ASG *instance refresh* |
| Giám sát, bảo mật | CloudWatch, CloudTrail, SNS, ACM, IAM, Budgets |
| Quản trị máy | SSH bằng khoá (MobaXterm), cổng 22 chỉ mở cho IP quản trị |

## Terraform chia hai phần

Để tắt hạ tầng khi không dùng mà không phải làm lại DNS mỗi lần:

| Phần | Gồm | Vòng đời |
|---|---|---|
| `deploy/terraform/bootstrap/` | bucket state, Route 53 hosted zone, chứng chỉ ACM, ECR (có lifecycle policy), bucket hiện vật (mô hình + script máy chủ), tham số tag ảnh, role GitHub OIDC, CloudTrail, Budgets | Dựng **một lần**, giữ suốt dự án (vài đô mỗi tháng) |
| `deploy/terraform/app/` | VPC, security group, ALB, launch template + ASG, RDS (khôi phục từ snapshot nếu có), chuỗi kết nối trong Parameter Store, bản ghi alias, CloudWatch Logs + alarm, SNS | `apply` khi làm việc / demo, `destroy` khi xong |

Nếu hosted zone nằm chung với phần bị `destroy`, mỗi lần dựng lại sẽ ra **4 nameserver mới** — phải sửa
lại NS ở PA Việt Nam, chờ lan truyền và xác thực lại ACM.

## Những điểm bắt buộc khi hiện thực

Đánh dấu ✅ là đã hiện thực trong mã (Terraform, `deploy/`, code ứng dụng).

1. ✅ **Không NAT Gateway** (~$43/tháng): EC2 ở public subnet có IPv4 công khai để kéo image và gọi API
   bên ngoài, nhưng security group chỉ nhận 80/8080 **từ security group của ALB**, nên Internet không
   gọi thẳng vào máy được. (Điều này cũng là lý do an toàn khi `Program.cs` tin mọi `X-Forwarded-*`.)
2. ✅ **Security group:** ALB mở 80/443 cho Internet; EC2 nhận 80/8080 từ SG ALB và **22 chỉ từ
   `admin_cidr`** (IP /32, không bao giờ `0.0.0.0/0`); RDS chỉ nhận 5432 từ SG EC2.
3. ✅ **Health check:** target group api kiểm `/health` (`Program.cs`), web kiểm `/`; chu kỳ 10 giây,
   2 lần lỗi là loại. ASG dùng `health_check_type = "ELB"`, grace period 420 giây (máy mới cần kéo
   image và mô hình).
4. ✅ **Khởi động lần đầu chỉ một máy làm:** EF Core 8 không tự khoá khi migrate, và ngay sau migrate là
   seed vai trò/admin và backfill địa chỉ. Bọc **cả migrate + seed + backfill** trong một
   `pg_advisory_lock` (giữ trên cùng một kết nối).
5. ✅ **Khoá ASP.NET Data Protection dùng chung:** mặc định `AddDataProtection()` không lưu khoá ra ngoài, nên
   khoá mất mỗi lần container được tạo lại. Đăng nhập không bị ảnh hưởng (JWT ký bằng `TokenKey`,
   refresh token trong DB), nhưng **link xác nhận email / đặt lại mật khẩu** tạo ở máy này sẽ báo
   "token không hợp lệ" ở máy kia hoặc sau mỗi lần thay máy. Sửa: `PersistKeysToDbContext` +
   `SetApplicationName("kgs")`.
6. ✅ (nối thẳng WebSocket; backplane chưa làm) **SignalR qua nhiều máy:** cho client nối thẳng WebSocket (`skipNegotiation: true`,
   `transport: WebSockets` trong `src/lib/realtime.tsx`) để khỏi cần sticky session. Một thông báo phát
   từ máy A **không tới** người dùng nối vào máy B; cần backplane (ElastiCache Valkey ~$14/tháng,
   Redis ~$17,5/tháng) hoặc chấp nhận — client đã tự làm mới dữ liệu khi kết nối lại. Quyết định khi
   hiện thực.
7. ✅ **Instance refresh:** `MinHealthyPercentage = 50`, giữ `MaxHealthyPercentage` mặc định 100 (tắt một
   rồi mới dựng một → không vượt hạn mức vCPU; trong lúc thay chỉ còn 1 máy phục vụ). Không bật
   `SkipMatching`, vì launch template không đổi — chỉ tag trong Parameter Store đổi.
8. **Hạn mức vCPU:** tuỳ tài khoản, tài khoản mới có thể chỉ 1–5 vCPU. **Kiểm tra trước khi apply**:
   Service Quotas → EC2 → *Running On-Demand Standard (A, C, D, H, I, M, R, T, Z) instances*
   (`L-1216C47A`). Cần ≥ 4 cho 2 máy `t3.small`, 8 cho `max = 4`; xin nâng miễn phí.
9. ✅ **t3 ở chế độ Standard** (không Unlimited) để tránh phí CPU; 2 GB RAM cho 3 container là chật →
   thêm swap. Nếu vẫn thiếu RAM: `c7i-flex.large` (4 GB) cũng nằm trong danh sách Free plan, giá cao hơn.
10. ✅ **IMDSv2** bắt buộc, hop limit 1 (chỉ máy chủ gọi AWS API, container không gọi). Instance role chỉ
    đọc ECR, đọc `/kgs/prod/*` và `/kgs/deploy/image_tag`, đọc bucket hiện vật, ghi CloudWatch Logs.
11. ✅ **SSH:** cặp khoá ed25519 tạo trên máy quản trị, Terraform chỉ nhận khoá công khai (`aws_key_pair`);
    sshd tắt `PasswordAuthentication` và `PermitRootLogin`. Máy do ASG dựng nên **IP công khai đổi**
    mỗi lần thay máy — tra IP hiện tại bằng lệnh trong README; host key cũng đổi.
12. ✅ **OIDC GitHub:** audience `sts.amazonaws.com`, trust giới hạn
    `repo:<owner>@<owner_id>/<repo>@<repo_id>:ref:refs/heads/<nhánh>` — dạng *immutable subject* mà
    kho đang bật, kèm mã số chủ kho và kho nên kho đổi tên hay kho trùng tên tạo lại sau này không
    giả danh được (nếu job dùng `environment:` thì subject thành `...:environment:<tên>`); quyền chỉ gồm đẩy ECR, ghi tham số tag image, gọi
    `autoscaling:StartInstanceRefresh` / `Describe*`.
13. **Multi-AZ trên gói Free chưa được kiểm chứng** (tài liệu AWS không nói rõ). Thử bật một lần trước
    tuần demo; Terraform cần `apply_immediately = true`, nếu không sẽ chờ cửa sổ bảo trì.
14. ✅ (đọc IP thật; rate limiter vẫn theo từng máy) **Ghi chú khi có 2 máy:** giới hạn tần suất (rate limiter) đang nằm trong bộ nhớ từng máy nên hạn
    mức thực tế gấp đôi; `AccountController` và `ListingViewTracker` đọc thẳng `X-Forwarded-For` (khách
    giả được) — nên dùng `HttpContext.Connection.RemoteIpAddress` đã được `UseForwardedHeaders` xử lý.

## Chi phí (giá niêm yết ap-southeast-1, 730 giờ/tháng)

| Hạng mục | Mỗi tháng |
|---|---|
| EC2 `t3.small` × 2 ($0,0264/giờ) | $38,54 |
| ALB ($0,0252/giờ) + LCU ($0,008/LCU-giờ, tải thấp) | $18,40 + ~$2 |
| IPv4 công khai: 2 của ALB + 2 của EC2 ($0,005/giờ mỗi địa chỉ) | $14,60 |
| RDS `db.t4g.micro` + 20 GB, Single-AZ / Multi-AZ | $21,01 / $42,75 |
| Route 53 hosted zone (truy vấn alias miễn phí) · ACM · CloudTrail (trail đầu) · Budgets | $0,50 · $0 · ~$0 · $0 |
| **Tổng theo bảng** | **~$95 / ~$117** |
| Chưa tính: ổ EBS gốc 2 máy, ECR/S3, CloudWatch Logs và alarm, truyền dữ liệu | **thực tế ~$100 / ~$122** |

Credit hiện có **$183,16** (2026-11-30) → chạy liên tục được chưa tới 2 tháng. Chỉ dựng phần `app/` khi
làm việc hoặc demo, `destroy` khi xong (giữ snapshot RDS).

> **Gói Free tự đóng tài khoản** khi hết credit hoặc tròn 6 tháng kể từ ngày mở (tuỳ điều kiện nào đến
> trước); tài nguyên không truy cập được và bị xoá sau 90 ngày nếu không nâng cấp. Budgets cảnh báo
> qua email là bắt buộc, không phải tuỳ chọn.
