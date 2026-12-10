# KẾT LUẬN VÀ KIẾN NGHỊ

## KẾT LUẬN

Đồ án đã phân tích, thiết kế, hiện thực và đánh giá BigFortune, nền tảng web hỗ trợ tìm kiếm và kết nối hai chiều giữa người tìm nhà và người đăng tin. Kết quả theo từng mục tiêu, với mức đáp ứng đã đối chiếu ở mục 5.6, như sau:

- **Mục tiêu 1, hạ tầng dữ liệu: đạt một phần.** Quy trình chuẩn hoá địa danh, loại tin lỗi, bỏ tin trùng và chia dữ liệu theo thời gian cho 637.598 tin rao bán dùng để huấn luyện mô hình định giá và dựng chỉ số giá. <!-- nguon: AVM_ROWS_TOTAL --> Chưa có tầng lưu trữ và điều phối dữ liệu riêng.
- **Mục tiêu 2, tìm kiếm không gian nâng cao: đạt.** Người dùng tìm được trong vùng đến được sau một số phút, kết hợp với mọi bộ lọc khác. Trên dữ liệu mô phỏng ở Trung tâm Quận 1, 14,0% số tin trong vòng tròn bán kính tương đương không tới được trong 15 phút, còn 7,3% số tin tới được nằm ngoài vòng tròn; mức lệch khác nhau giữa các điểm gốc. <!-- nguon: ISO_Q1_TL_VT, ISO_PHUT, ISO_Q1_TL_ISO --> Các loại truy vấn vị trí đã đo đều có phân vị 95 của độ trễ dưới một giây.
- **Mục tiêu 3a, định giá tham khảo: đạt cho tin bán.** Mô hình LightGBM có trung vị sai số phần trăm tuyệt đối 17,44%, so với 26,83% của mô hình nền tốt nhất. <!-- nguon: AVM_MDAPE, AVM_BASE_RIDGE --> Khoảng giá 80% sau hiệu chỉnh có độ phủ thực đo từ 75,2% đến 79,3% tuỳ mức tin cậy, hơi thấp hơn mục tiêu. <!-- nguon: AVM_MUC_PHU, AVM_COVER_THAP, AVM_COVER_TB -->
- **Mục tiêu 3b, độ tin cậy của tin đăng: đạt một phần.** Mọi tin công khai đều qua kiểm duyệt có lưu vết; nền tảng có báo vi phạm, hiện tổng chi phí cố định và cảnh báo giá nằm ngoài khoảng tham khảo. Phần này dùng quy tắc và quy trình, không dùng học máy.
- **Sản phẩm: đạt một phần.** Ba thành phần được đóng gói bằng container, có quy trình tích hợp liên tục, mã hạ tầng và quy trình triển khai; kiểm thử thực hiện trên môi trường cục bộ. Toàn bộ 381 ca kiểm thử tự động đạt; 19 trên 20 ca kiểm thử chức năng đạt sau khi sửa lỗi đăng ký. <!-- nguon: TEST_TONG_1012B, KTCN_DAT_SAU, KTCN_TONG -->

Ba phân hệ Đối tác và Giao dịch, Tài chính, Vận hành đã được đưa ra khỏi phạm vi như giải trình ở Mở đầu.

Đồ án có bốn đóng góp chính. Thứ nhất, một định nghĩa "khớp" duy nhất được dùng chung cho tìm kiếm, trợ lý AI, thư báo tin mới và ghép đôi, nên các chức năng không trả kết quả mâu thuẫn nhau. Thứ hai, khi tìm kiếm, mô hình ngôn ngữ chỉ dịch câu thành bộ lọc và đầu ra luôn được mã kiểm tra lại, nên kết quả chỉ gồm tin có trong cơ sở dữ liệu; tỷ lệ câu khớp hoàn toàn tăng từ 79% lên 91% trên bộ 43 câu. <!-- nguon: EVAL_120B_TRUOC_KHOP, EVAL_120B_SAU_KHOP, EVAL_TRO_LY_SO_CAU --> Thứ ba, khoảng giá tham khảo được hiệu chỉnh từ dữ liệu thay cho độ rộng đặt tay. Thứ tư, quy trình ghép đôi cho người có nhà chủ động mời nhưng chỉ mở danh tính người tìm khi họ đồng ý.

Về ứng dụng, bộ lọc theo vùng đi lại và tổng chi phí phù hợp với người thuê nhà có nơi làm việc hoặc học tập cố định; giá tham khảo và chỉ số giá giúp người mua, người bán đối chiếu mặt bằng giá rao; quy trình ghép đôi ẩn danh có thể áp dụng cho các nền tảng tin rao khác.

## HẠN CHẾ

**Về dữ liệu giá.** Mô hình định giá và chỉ số giá học từ giá rao bán của một đợt dữ liệu ngắn, không phải giá giao dịch, và chưa áp dụng cho tin thuê. Số vòng huấn luyện chạm trần 3.000 nên mô hình còn có thể cải thiện; <!-- nguon: AVM_BEST_ITER --> chuỗi chỉ số chỉ có 17 trong 19 tuần đủ mẫu, chưa đủ để dự báo. <!-- nguon: NB02_TUAN_DU_MAU -->

**Về đánh giá.** Số đo tìm kiếm dùng dữ liệu mô phỏng, trên một máy với một người dùng, nên không phản ánh phân bố thị trường hay khả năng chịu tải. Trong 35 yêu cầu chức năng, 20 yêu cầu mới được kiểm thử một phần và 3 yêu cầu chỉ được kiểm tra mã. <!-- nguon: YC_FR, TRUY_MOT_PHAN, TRUY_CHI_MA --> Khảo sát nền tảng chỉ xem một số ít trang công khai; trợ lý giọng nói KiGi chưa được đánh giá chất lượng nhận dạng.

**Về kỹ thuật.** Truy vấn chỉ có vùng đi lại, không kèm vòng tròn bao, chưa dùng được chỉ mục không gian. Nếu hai quản trị viên quyết định về cùng một tin thật sự đồng thời, hệ thống chưa chặn được vì bản ghi tin chưa có mã tương tranh lạc quan.

**Về chức năng.** Tìm từ khoá mới ở mức khớp từ, chưa hiểu nghĩa. Nền tảng chưa tự phát hiện tin trùng lặp, bất thường và chưa có điểm tin cậy cho từng tin.

## KIẾN NGHỊ VÀ HƯỚNG PHÁT TRIỂN

Từ các hạn chế trên, đồ án kiến nghị những hướng phát triển sau:

1. **Mở rộng dữ liệu giá.** Thu thập tin rao định kỳ từ nhiều nguồn và tổ chức thành kho dữ liệu phân tích tách khỏi cơ sở dữ liệu của ứng dụng, để hoàn thành mục tiêu 1. Khi chuỗi giá đủ dài, kiểm tra lại sai số dự báo trước khi hiển thị; khi có giá giao dịch, dùng để đo độ lệch của giá rao.
2. **Cải thiện mô hình định giá.** Tăng trần số vòng và huấn luyện tới khi dừng sớm thật sự kích hoạt, dùng tập hiệu chỉnh tách khỏi tập dừng sớm, rồi so với mô hình hiện tại trên cùng tập kiểm tra. Chỉ mở rộng sang định giá thuê khi có dữ liệu tin thuê đủ lớn.
3. **Xây dựng điểm tin cậy cho tin đăng.** Phát hiện tin trùng lặp và tin có giá bất thường, kết hợp với khoảng giá tham khảo và lịch sử kiểm duyệt đã lưu để xếp thứ tự ưu tiên cho quản trị viên.
4. **Nâng cao tìm kiếm.** Để máy chủ tự tính vòng tròn bao cho mọi truy vấn theo vùng, nhờ đó luôn dùng được chỉ mục. Thử tìm kiếm theo ngữ nghĩa trên phần mô tả tin và chỉ áp dụng nếu kết quả tốt hơn cách khớp từ hiện có.
5. **Tăng độ chắc chắn của hệ thống.** Thêm mã tương tranh cho bản ghi tin; viết kiểm thử tích hợp tự động với PostGIS và kiểm thử cho các nhánh mới đạt một phần; đo tải với nhiều người dùng đồng thời và thử nghiệm với người dùng thật, gồm cả trợ lý giọng nói.

Với các nền tảng tin rao, đồ án kiến nghị hiện tổng chi phí cố định hàng tháng ngay trong danh sách tin cho thuê và ghi rõ giá tham khảo được tính từ giá rao hay giá giao dịch, để người dùng so sánh đúng.
