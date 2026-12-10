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
- `tham-khao.md`: tài liệu tham khảo APA
- `anh-xa-hinh-bang.md`: ánh xạ hình/bảng v4 sang v5
- `tools/kiem_tra.py`: công cụ kiểm tra (test: `tools/test_kiem_tra.py`)

## Trạng thái các chương

| Chương | Nội dung | Trạng thái |
|---|---|---|
| Mở đầu | | chưa viết |
| Chương 1 | Tổng quan bài toán và công nghệ sử dụng (`chuong-1.md`): bài toán, khảo sát nền tảng, hướng tiếp cận, công nghệ | bản thảo vòng 1 — chờ duyệt |
| Chương 2 | Phân tích yêu cầu (`chuong-2.md`), rút gọn theo cấu trúc 5 chương | bản thảo vòng 2 — chờ duyệt |
| Chương 3 | Thiết kế hệ thống (`chuong-3.md`): kiến trúc, tương tác, lớp, CSDL, API và bảo mật, triển khai | bản thảo vòng 1 — chờ duyệt |
| Chương 4 | Hiện thực giải pháp và triển khai (`chuong-4.md`): tìm kiếm hợp nhất, trợ lý AI và KiGi, ghép đôi, định giá, chỉ số giá, toà nhà 3D, kiểm soát chất lượng, sản phẩm, CI/CD và mã hạ tầng | bản thảo vòng 1 — chờ duyệt |
| Chương 5 | Kiểm thử và đánh giá (`chuong-5.md`): phương pháp và môi trường, kiểm thử tự động, kiểm thử chức năng, đánh giá NFR, tổng hợp giải pháp, mức độ hoàn thành mục tiêu | bản thảo vòng 1 — chờ duyệt |
| Kết luận | | chưa viết |
| Phụ lục | `phu-luc.md`: Phụ lục A (bổ sung phân tích yêu cầu: A.1–A.7); Phụ lục B (sơ đồ thiết kế bổ sung: B.1–B.4); Phụ lục C (từ điển dữ liệu); Phụ lục D (bổ sung hiện thực: D.1–D.3); Phụ lục E (kết quả kiểm thử chi tiết: E.1–E.4) | Phụ lục A: bản thảo vòng 2 — chờ duyệt; Phụ lục B, C, D, E: bản thảo vòng 1 — chờ duyệt |
