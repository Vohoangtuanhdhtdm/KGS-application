# Trạng thái CI (nhánh final_bctn_bigfortune)

Truy vấn: `gh run list --branch final_bctn_bigfortune --limit 3` và `gh run view <id>`, ngày 2026-12-03.

Đầu nhánh hiện tại là `bbe6c4a` (chỉ thêm tài liệu báo cáo, chưa đẩy lên GitHub nên chưa có lần chạy CI riêng). Lần chạy gần nhất của nhánh là trên commit merge PR #81 (`8d2437c`).

| Lần chạy | Workflow | Sự kiện | Commit | Kết luận | Thời gian |
| --- | --- | --- | --- | --- | --- |
| 47021902424 | Deploy | push | `8d2437c` (merge PR #81) | success | 1m49s |

Các job của lần chạy 47021902424:

| Job | Kết luận |
| --- | --- |
| test / Hạ tầng · Terraform | success |
| test / Định giá · Python 3.12 | success |
| test / Giao diện · React + TanStack | success |
| test / API · .NET 8 | success |
| test / Ảnh web · nginx | success |
| Đóng gói (matrix) | skipped |
| Thay máy (instance refresh) | skipped |

Hai job cuối bị bỏ qua theo thiết kế của workflow, không phải lỗi.

Lần chạy CI cuối của PR #81 (46842468150, commit `ee56c4b`, nhánh `feat/aws-alb-terraform`): 5/5 job success. Lần chạy trước đó (46841795544) failure, đã được sửa ở lần sau.
