# Đánh giá hội thoại KiGi

Chạy KiGi qua đúng đường của trình duyệt, không cần micro: mỗi câu người dùng được đọc thành
giọng bằng Gemini TTS (có bộ nhớ đệm), đổi về PCM 16 kHz rồi phát vào Gemini Live bằng token tạm
từ `/api/voice/session` (lời dặn + công cụ khoá cứng ở máy chủ), theo kiểu "chạm để nói":
`activityStart` → khung 100 ms theo thời gian thực → 1,2 giây lặng → `activityEnd`. Công cụ chạy
đúng `runCapNhatNhuCau` / `moKetQua` của ứng dụng và gọi API thật.

- `scenarios.ts` — 12 kịch bản: thuê trọ, mua nhà, tỉnh mới (Nha Trang, Biên Hòa), 0 căn, khu vực
  chưa có tin, lạc đề, xin tư vấn tài chính, điều chỉnh nối tiếp, giữ nguyên con số, "xem luôn",
  mở kết quả khi chưa nói gì, im lặng.
- `kigi.eval.ts` — bộ chạy; ghi `results.json` và `results.md` (lời nghe được, lời gọi công cụ,
  lời KiGi, độ trễ, các điểm chấm tự động).

Điểm chấm tự động chỉ là gợi ý (đúng công cụ, mo_ta giữ tên/số, tiêu chí sau lượt, có đọc số
căn). Lời KiGi vẫn cần người đọc lại: bịa thông tin, đọc ngược gợi ý, nói quá dài.

## Chạy

```bash
# API Development với hạn mức trợ lý nới rộng (cấu hình "kgs-api-eval" trong .claude/launch.json):
dotnet run --project kgs-api/kgs-api --launch-profile https -- --RateLimits:Assistant=2000 --RateLimits:Voice=200

# Từ quanly-tai-san/
KIGI_OUT=/tmp/kigi npx vitest run -c eval/kigi/vitest.config.ts
KIGI_ONLY=s01-tro-govap,s04-khong-co-can KIGI_OUT=/tmp/kigi npx vitest run -c eval/kigi/vitest.config.ts
```

Tốn hạn mức miễn phí của Gemini (Live + TTS) và Groq. TTS miễn phí có hạn mức ngày thấp: bộ chạy
tự chuyển sang mô hình TTS khác khi gặp 429, và dùng lại âm thanh đã đọc trong `KIGI_CACHE`.

## Kết quả 13/12/2026

| Lỗi tìm thấy                                                                                   | Sửa                                                                       |
| ---------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- |
| 0 căn: KiGi đọc ngược gợi ý nới ("có 1 phòng với giá đến 2,5 triệu" thay vì "bỏ giá thì có 1") | Công cụ trả câu soạn sẵn `goi_y_noi.cau_noi`, KiGi đọc nguyên văn         |
| Đồng ý xem khi 0 căn → mở trang trống                                                          | `mo_ket_qua` mở bộ lọc đã nới và báo `da_bo`; không có gợi ý thì không mở |
| "Nha Trang", "Biên Hòa" bị hiểu là tỉnh → "chưa có tin"                                        | Máy chủ nhận tên thành phố trực thuộc tỉnh là cấp quận                    |
| "khoảng 8 tỷ đổ lại" → 7,2–8,8 tỷ                                                              | "đổ lại / trở xuống" là trần, "trở lên" là sàn                            |
| "khoảng 120 m²" → đúng 120–120 m² → 0 căn                                                      | Một con số diện tích hiểu là ±15%; diện tích thành một cách nới           |
| Khu vực chưa lọc được mà vẫn đọc số căn cả nước                                                | Lời dặn: không đọc so_can khi khu vực nằm trong chua_loc_duoc             |
| Đã nói "xem luôn" mà KiGi vẫn hỏi lại                                                          | Lời dặn: so_can > 0 thì gọi mo_ket_qua ngay                               |
