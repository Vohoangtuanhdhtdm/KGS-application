# Bản thảo báo cáo tốt nghiệp BigFortune

Thư mục chứa bản thảo Markdown các chương của báo cáo tốt nghiệp, số liệu nguồn và công cụ kiểm tra.

## Quy ước

- Tên hệ thống viết là **BigFortune**; không dùng `KGS` ngoài tên thư mục/đường dẫn trong dấu backtick.
- Mọi con số lấy qua `so-lieu/NGUON.md`, giữ nguyên giá trị và kèm chú `<!-- nguon: MÃ -->` ngay sau câu chứa số.
- Hình/bảng đặt chú thích dạng `**Hình C.N.**` / `**Bảng C.N.**` và phải được nhắc trong văn bản trước chú thích.
- Trích dẫn từ ba tác giả trở lên dùng "nnk." ngay từ lần đầu: "(Martin & nnk., 2020)", "Martin và nnk. (2020)".
- Văn bản in không dẫn đường dẫn tệp trong `docs/`, `so-lieu/`, `tools/`; dẫn tới mục của Phụ lục.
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

## Trạng thái các phần

| Phần | Nội dung | Trạng thái |
|---|---|---|
| Phần đầu | `phan-dau.md`: bìa, lời cam đoan (dự thảo), danh mục từ viết tắt, danh mục bảng, danh mục hình; các chỗ `[SINH VIÊN BỔ SUNG: …]` do sinh viên hoàn thành | bản thảo vòng 1, chờ duyệt |
| Tóm tắt | `tom-tat.md`, tối đa 500 từ | bản thảo vòng 1, chờ duyệt |
| Mở đầu | `mo-dau.md`: lý do, mục tiêu, đối tượng và phạm vi (gồm điều chỉnh so với đề cương), phương pháp, ý nghĩa, bố cục | bản thảo vòng 1, chờ duyệt |
| Chương 1 | Tổng quan bài toán và công nghệ sử dụng (`chuong-1.md`) | đã duyệt |
| Chương 2 | Phân tích yêu cầu (`chuong-2.md`) | đã duyệt |
| Chương 3 | Thiết kế hệ thống (`chuong-3.md`) | đã duyệt |
| Chương 4 | Hiện thực giải pháp và triển khai (`chuong-4.md`) | đã duyệt |
| Chương 5 | Kiểm thử và đánh giá (`chuong-5.md`) | đã duyệt |
| Kết luận và kiến nghị | `ket-luan.md`: kết luận, hạn chế, kiến nghị và hướng phát triển | bản thảo vòng 1, chờ duyệt |
| Tài liệu tham khảo | `tham-khao.md`: chỉ in hai bảng tiếng Việt và tiếng nước ngoài, cột "Tài liệu (APA)" | đã đối chiếu với trích dẫn trong văn bản |
| Phụ lục | `phu-luc.md`: A (phân tích yêu cầu: A.1–A.8); B (sơ đồ thiết kế: B.1–B.4); C (từ điển dữ liệu); D (hiện thực: D.1–D.3); E (kiểm thử: E.1–E.4) | đã soát số hình, bảng và chỗ dẫn từ thân bài |

Danh mục bảng, hình và từ viết tắt trong `phan-dau.md` dựng từ chú thích và `thuat-ngu.md`; sửa chú thích hoặc thêm từ viết tắt thì cập nhật lại.
