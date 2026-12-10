# Bản thảo báo cáo tốt nghiệp BigFortune

Thư mục chứa bản thảo Markdown các chương của báo cáo tốt nghiệp, số liệu nguồn và công cụ kiểm tra.

## Quy ước

- Tên hệ thống viết là **BigFortune**; không dùng `KGS` ngoài tên thư mục/đường dẫn trong dấu backtick.
- Mọi con số lấy qua `so-lieu/NGUON.md`, giữ nguyên giá trị và kèm chú `<!-- nguon: MÃ -->` ngay sau câu chứa số.
- Hình/bảng đặt chú thích dạng `**Hình C.N.**` / `**Bảng C.N.**` và phải được nhắc trong văn bản trước chú thích.
- Chạy kiểm tra trước mỗi lần commit:

```
python docs/bao-cao/tools/kiem_tra.py <tệp.md ...>
```

## Tệp hỗ trợ

- `so-lieu/NGUON.md`: bảng số liệu đã kiểm
- `thuat-ngu.md`: thuật ngữ, viết tắt
- `tham-khao.md`: tài liệu tham khảo IEEE
- `anh-xa-hinh-bang.md`: ánh xạ hình/bảng v4 sang v5
- `tools/kiem_tra.py`: công cụ kiểm tra (test: `tools/test_kiem_tra.py`)

## Trạng thái các chương

| Chương | Nội dung | Trạng thái |
|---|---|---|
| Mở đầu | | chưa viết |
| Chương 1 | | chưa viết |
| Chương 2 | Phân tích yêu cầu (`chuong-2.md`), rút gọn theo cấu trúc 5 chương | bản thảo vòng 2 — chờ duyệt |
| Chương 3 | | chưa viết |
| Chương 4 | | chưa viết |
| Kết luận | | chưa viết |
| Phụ lục | `phu-luc.md`: Phụ lục A (bổ sung phân tích yêu cầu: A.1–A.7); B–E bổ sung sau | Phụ lục A: bản thảo vòng 2 — chờ duyệt |
