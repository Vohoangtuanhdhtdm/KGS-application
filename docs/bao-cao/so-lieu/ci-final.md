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

## Bổ sung 11/12/2026: Vitest chạy trong CI (PR #89)

Truy vấn: `gh run view 48667070841 --log`. Sự kiện `pull_request`, commit `d3980a6`, nhánh `ci/chay-vitest` gộp vào `final_bctn_bigfortune` (merge `7547b8c`). Thời điểm chạy theo giờ GitHub (UTC): 2026-12-10T22:54Z. Cả 5 job success.

| Job | Bước kiểm thử | Kết quả trong log |
| --- | --- | --- |
| API · .NET 8 | `dotnet test` | Total tests 272, Passed 272 |
| Giao diện · React + TanStack | `npm test` (Vitest, Node 22) | 11 tệp, 60 ca đạt |
| Định giá · Python 3.12 | pytest | 49 passed |
