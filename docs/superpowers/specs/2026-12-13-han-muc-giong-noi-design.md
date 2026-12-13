# Theo dõi hạn mức Gemini của KiGi trong trang Quản trị — thiết kế

Ngày: 13/12/2026 · Nhánh: `final_bctn_bigfortune` · Người dùng đã đồng ý ("ok").

## Mục đích

Quản trị viên nhìn một chỗ là biết KiGi đã dùng bao nhiêu hạn mức Gemini (miễn phí) và có sắp
hết không — nhất là trước và trong buổi bảo vệ 30/12.

## Ràng buộc đã biết

- Google **không** cho đọc hạn mức còn lại bằng khoá API (chỉ xem trên AI Studio, hoặc Cloud
  Monitoring cần tài khoản dịch vụ GCP). Vì vậy chỉ hiện **số hệ thống tự đếm**, so với giới hạn
  quản trị viên nhập vào cấu hình (lấy từ AI Studio). Không tự đặt con số giới hạn.
- Âm thanh đi thẳng trình duyệt ↔ Gemini; máy chủ chỉ cấp token tạm. Số token/thời lượng chỉ trình
  duyệt biết → trình duyệt báo lại khi kết thúc phiên.
- Không đổi cấu hình AWS. Bảng mới đi qua migration EF như mọi bảng khác; script chép dữ liệu
  máy → RDS không chép bảng này (nhật ký sử dụng là của bản chạy thật).

## Cách làm đã chọn

Các cách đã cân nhắc:
1. **Chỉ đếm ở máy chủ** (số phiên, số lần bị từ chối) — đơn giản, tin cậy, nhưng không có phút/token.
2. **Máy chủ đếm + trình duyệt báo tóm tắt phiên** — có thêm phút nói, token, số lượt. ← **chọn**
3. Đọc hạn mức thật qua Google Cloud Monitoring — cần dựng tài khoản dịch vụ GCP, quá nặng lúc này.

## Thiết kế

**Ghi nhận (máy chủ).** Mỗi lần gọi `POST /api/voice/session` ghi một dòng nhật ký phiên với kết quả:
thành công · Gemini từ chối vì hết hạn mức (429) · Gemini lỗi khác · bị bộ giới hạn tần suất của
BigFortune chặn. Phiên thành công trả thêm mã phiên cho trình duyệt.

**Tóm tắt phiên (trình duyệt).** Khi phiên kết thúc vì bất kỳ lý do gì, trình duyệt gửi một lần:
thời lượng (giây), số lượt nói, số lần gọi công cụ, tổng token Gemini báo về, lỗi (nếu có). Gửi
bằng cách không bị mất khi đóng tab. Máy chủ chỉ nhận một lần cho mỗi mã phiên, chỉ trong thời gian
gần lúc tạo phiên, và chặn giá trị vô lý (thời lượng vượt thời lượng tối đa của phiên, token quá
lớn, số âm). Không lưu nội dung lời nói, không lưu IP.

**Hiển thị (trang Tổng quan quản trị).** Thẻ "Trợ lý giọng nói KiGi":

```
Trợ lý giọng nói KiGi                       Hôm nay    7 ngày
Phiên đã mở                    12 / 100*       12        41
Phút nói chuyện                                18        57
Token Gemini                                  210k      690k
Gemini từ chối (hết hạn mức)                    0         2
Bị chặn do mở quá nhiều phiên                   1         3
Lần cuối Gemini báo hết hạn mức: 11/12 20:14
[cột 14 ngày: số phiên mỗi ngày]
* giới hạn theo cấu hình — lấy từ AI Studio
```

- Ngày tính theo giờ Việt Nam.
- Có cấu hình giới hạn ngày (phiên và/hoặc token) thì hiện "x / giới hạn", từ 80% đổi màu cảnh báo.
  Không cấu hình thì chỉ hiện số đếm.
- Chưa có dữ liệu thì ghi rõ "Chưa có phiên nào kể từ khi bắt đầu theo dõi".
- Chỉ quản trị viên xem được.

## Ngoài phạm vi

- Đọc hạn mức thật từ Google; cảnh báo qua email; theo dõi hạn mức Groq (trợ lý gõ tay) — có thể
  làm sau cùng khuôn này.
- Lượt dùng từ bộ đánh giá `eval/kigi` (gọi TTS thẳng, không qua máy chủ) không được đếm phần TTS.

## Để người làm tự quyết

- Tên bảng/trường, cách ghi lần bị bộ giới hạn chặn, cách gửi tóm tắt khi đóng tab.
- `usageMetadata.totalTokenCount` của Gemini Live là luỹ kế hay theo lượt: kiểm chứng bằng bộ
  đánh giá `eval/kigi` trước khi chọn cách cộng.
- Thẻ dùng thư viện biểu đồ trang Tổng quan đang dùng.
