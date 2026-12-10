# CHƯƠNG 5. KIỂM THỬ VÀ ĐÁNH GIÁ

Chương này đánh giá BigFortune như một hệ thống tích hợp: kết quả các bộ kiểm thử tự động, kiểm thử chức năng theo ca sử dụng, đo các yêu cầu phi chức năng theo tiêu chí ở mục 2.2.3, rồi đối chiếu kết quả với mục tiêu của đồ án. Thực nghiệm của từng giải pháp đã trình bày ở Chương 4; bảng ca kiểm thử và ma trận truy vết đầy đủ nằm ở Phụ lục E.

## 5.1. MỤC TIÊU, PHƯƠNG PHÁP VÀ MÔI TRƯỜNG KIỂM THỬ

Kiểm thử nhằm hai mục tiêu: chứng minh mỗi yêu cầu chức năng có ca kiểm thử hoặc ít nhất được kiểm tra mã, và kiểm chứng các tiêu chí đo của yêu cầu phi chức năng bằng số liệu thật. Dựa trên cách phân biệt kiểm thử đơn vị, kiểm thử thành phần, kiểm thử hệ thống và kiểm thử theo yêu cầu của Sommerville (2015), đồ án tổ chức bốn mức kiểm thử ở Bảng 5.1.

**Bảng 5.1.** Các mức kiểm thử, công cụ và minh chứng

| Mức kiểm thử | Đối tượng | Công cụ | Môi trường, minh chứng |
|---|---|---|---|
| Đơn vị | Lớp quy tắc tĩnh, dịch vụ với phụ thuộc giả, hàm thuần phía giao diện và dịch vụ học máy | xUnit, Vitest, pytest | Máy phát triển và CI; mục 5.2 |
| Tích hợp API | Điểm cuối REST, kênh SignalR, cơ sở dữ liệu PostgreSQL + PostGIS | Kịch bản Python đo truy vấn và kiểm thử yêu cầu phi chức năng | `bigfortune_eval`, API bản Release cổng 5298; mục 4.1, 5.4 |
| Chức năng theo ca sử dụng | Luồng chính và luồng âm tính của các UC trọng tâm | Gọi API; Playwright trên Microsoft Edge cho bước giao diện | `bigfortune_eval`; mục 5.3 và mục E.1 Phụ lục E |
| Phi chức năng | NFR-01 đến NFR-13 | Đo độ trễ, `EXPLAIN`, kịch bản kiểm thử, kiểm tra mã | `bigfortune_eval`; mục 5.4 và mục E.2 Phụ lục E |

*(Nguồn: Tác giả, 2026)*

Môi trường đánh giá là cơ sở dữ liệu `bigfortune_eval`, tách khỏi bản phát triển, chứa 23.926 tin cho thuê là **dữ liệu mô phỏng** do `SeedCorpusController` sinh và được duyệt hàng loạt; <!-- nguon: EVAL_SO_TIN --> số đo tìm kiếm vì vậy phản ánh cách sinh dữ liệu, không phản ánh thị trường thật. Máy chủ thư được trỏ về `127.0.0.1:1` nên mọi thư gửi đi đều thất bại tại chỗ. Kết quả ở mục 5.3 và 5.4 lấy từ môi trường cục bộ này; độ trễ đo với một người dùng, trên một máy cài cả API và PostgreSQL 18 (Intel Core i5-10300H, RAM 23,8 GB; thiết kế triển khai dùng PostgreSQL 16), nên không phải thông lượng dưới tải. <!-- nguon: MAY_PG, AWS_PG, MAY_CPU, MAY_RAM --> Số liệu của các giải pháp ở mục 5.5 có nguồn riêng: tập kiểm tra của mô hình định giá, lần chạy Colab đã lưu của chỉ số giá và bộ câu đánh giá trợ lý AI.

## 5.2. KIỂM THỬ TỰ ĐỘNG

Ba bộ kiểm thử tự động được chạy lại hai lần ngày 10/12/2026: lần đầu trên mã đã gồm hai bản sửa lỗi PR #82 và PR #85 (PR, pull request: yêu cầu hợp nhất mã), lần sau khi hợp nhất thêm PR #86 và PR #87 (mục 5.3, 5.4). <!-- nguon: TEST_NGAY_1012 --> Bảng 5.2 ghi kết quả lần sau.

**Bảng 5.2.** Kết quả kiểm thử tự động theo thành phần

| Thành phần | Khung kiểm thử | Phạm vi chính | Số ca | Đạt |
|---|---|---|---|---|
| Máy chủ API (`kgs-api/kgs-api.Tests`) | xUnit | 33 lớp: luật nhu cầu và ghép đôi, kết quả báo vi phạm, quản trị, trợ lý AI, truy hồi tin, đơn vị hành chính, ngắt mạch định giá, phiên giọng nói, ràng buộc một tin sống, `Retry-After` | 272 | 272 <!-- nguon: TEST_BE_LOP_1012B, TEST_BE_TONG_1012B --> |
| Ứng dụng web (`quanly-tai-san`) | Vitest | 11 tệp: công cụ và vòng đời phiên KiGi, âm thanh PCM, nháp và trạng thái nhu cầu, mã hoá địa chỉ, trục biểu đồ chỉ số giá, hình học toà nhà, thanh điều hướng | 60 | 60 <!-- nguon: TEST_FE_TEP_1012B, TEST_FE_TONG_1012B --> |
| Dịch vụ học máy (`ml-service`) | pytest | 2 tệp: chuẩn hoá dữ liệu vào, chỉ số giá và dự báo | 49 | 49 <!-- nguon: TEST_ML_TONG_1012B, TEST_ML_TEP_1012 --> |
| Tổng | | | 381 | 381 <!-- nguon: TEST_TONG_1012B --> |

*(Nguồn: Tác giả, 2026, nhật ký chạy kiểm thử lần hai ngày 10/12/2026)*

Toàn bộ 381 ca đạt. <!-- nguon: TEST_TONG_1012B --> Lần chạy đầu cùng ngày có 360 ca, cũng đạt hết. <!-- nguon: TEST_TONG_1012 --> So với ngày 03/12/2026, phía máy chủ tăng 5 ca và phía giao diện tăng 4 ca nhờ PR #82, #85; <!-- nguon: TEST_BE_TANG_1012, TEST_FE_TANG_1012 --> giữa hai lần chạy ngày 10/12/2026 tăng thêm 14 ca của PR #87 và 7 ca của PR #86. <!-- nguon: TEST_BE_TANG_1012B, TEST_FE_TANG_1012B --> Các ca tăng thêm đều là kiểm thử hồi quy viết kèm bản sửa lỗi ở mục 5.3, 5.4.

Phần lớn ca phía máy chủ kiểm lớp quy tắc ở tầng miền nên chạy trong vài giây mà không cần cơ sở dữ liệu; đổi lại, truy vấn SQL chỉ được kiểm bằng kịch bản ở mục 5.4, chưa có bộ kiểm thử tích hợp tự động. Cả ba bộ kiểm thử nằm trong 5 job của `ci.yml` (mục 4.9), chạy tự động ở mỗi PR và mỗi lần đẩy lên nhánh chính; riêng Vitest được bổ sung ở PR #89, sau các lần chạy trên. <!-- nguon: CI_JOB --> Lần chạy CI của PR này đạt đủ 381 ca, nên NFR-12 đạt. <!-- nguon: CI_KIEM_THU -->

## 5.3. KIỂM THỬ CHỨC NĂNG THEO CA SỬ DỤNG

Bộ kiểm thử chức năng gồm 20 ca, chạy ngày 03/12/2026 trên môi trường đánh giá, mỗi ca có mã TC (test case) riêng, tiền điều kiện, các bước và kết quả mong đợi viết trước khi chạy; 18 ca đạt ở lần chạy đầu. <!-- nguon: KTCN_TONG, KTCN_DAT --> Các ca liên quan gọi dịch vụ thật của bên thứ ba, mỗi dịch vụ vài lần: Groq (dịch câu tìm kiếm), Gemini (cấp phiên KiGi) và Cloudinary (tải ảnh). Bảng 5.3 tóm tắt theo nhóm ca sử dụng; bảng đầy đủ ở mục E.1 Phụ lục E.

**Bảng 5.3.** Kết quả kiểm thử chức năng theo nhóm ca sử dụng

| Nhóm (ca sử dụng) | Ca kiểm thử | Số ca | Đạt lần đầu | Ghi chú |
|---|---|---|---|---|
| Tìm kiếm và AI (UC01, UC02, UC03) | TC-01 đến TC-06, TC-20 | 7 | 6 | TC-03 không đạt do thiết kế ca, thay bằng TC-04 <!-- nguon: KTCN_NHOM_TIM, KTCN_NHOM_TIM_DAT --> |
| Tài khoản (UC05) | TC-07 | 1 | 0 | Lỗi sản phẩm, đã sửa ở PR #82, chạy lại đạt <!-- nguon: KTCN_NHOM_MOT --> |
| Đăng tin (UC13) | TC-08 | 1 | 1 | Chặn gửi duyệt khi chưa có ảnh <!-- nguon: KTCN_NHOM_MOT --> |
| Kiểm duyệt tin (UC20) | TC-09 đến TC-11 | 3 | 3 | Gồm duyệt tin không ở trạng thái chờ (409) <!-- nguon: KTCN_NHOM_QT --> |
| Nhu cầu và ghép đôi (UC07, UC09, UC17, UC21) | TC-12 đến TC-17 | 6 | 6 | Gồm ẩn danh, trả lời hai lần, lời mời hết hạn <!-- nguon: KTCN_NHOM_NC --> |
| Tương tác (UC08, UC10) | TC-18, TC-19 | 2 | 2 | Gồm gửi trùng, tự gửi cho tin của mình <!-- nguon: KTCN_NHOM_TT --> |

*(Nguồn: Tác giả, 2026, chi tiết ở mục E.1 Phụ lục E)*

Hai ca không đạt có bản chất khác nhau. TC-03 dịch đúng câu "phòng trọ dưới 4 triệu ở Bình Thạnh cho nuôi mèo" thành bộ lọc, nhưng dữ liệu mô phỏng không có tin nào dưới ngưỡng đó; kỳ vọng "có ít nhất một tin" là sai sót của người thiết kế ca, nên ca được giữ là không đạt và TC-04 lặp lại với ngưỡng có dữ liệu. TC-07 là lỗi sản phẩm thật: khi gửi thư xác nhận thất bại, đăng ký trả HTTP 500 dù tài khoản đã được lưu. PR #82 sửa `AuthService.RegisterAsync` để bắt lỗi gửi thư mà vẫn trả phản hồi đăng ký, kèm kiểm thử `RegisterEmailFailureTests`. Ca được chạy lại ngày 10/12/2026 với máy chủ thư vẫn bị chặn và đạt, nên sau lần chạy lại có 19 trên 20 ca đạt. <!-- nguon: KTCN_CHAY_LAI_NGAY, KTCN_DAT_SAU, KTCN_TONG -->

Ngoài bộ ca trên, các lỗi khác được phát hiện trong quá trình đánh giá. Khi chụp ảnh giao diện, trục tung biểu đồ chỉ số giá lặp và cắt cụt nhãn; PR #82 thêm hàm chọn bước chia `priceAxis`. Khi đối chiếu mã với quy tắc BR-12 ở Chương 2, tin bị gỡ trong lúc chờ duyệt rồi được khôi phục lại lên thẳng trạng thái hiển thị, bỏ qua kiểm duyệt; PR #85 sửa `AdminRules`. Ảnh giao diện chụp ngày 03/12/2026 còn cho thấy hai lỗi hiển thị: khối sàn của tầng đang chọn trong mô hình toà nhà 3D tràn ra ngoài khung toà nhà, và thanh đầu trang hiện hai mục "Tìm nhà"; PR #86 sửa cả hai và hai ảnh đã được chụp lại. Mỗi bản sửa đều kèm kiểm thử hồi quy; PR #82 và #85 có trước cả hai lần chạy lại ở mục 5.2, còn PR #86 được hợp nhất giữa hai lần.

## 5.4. ĐÁNH GIÁ YÊU CẦU PHI CHỨC NĂNG

Các tiêu chí đo ở mục 2.2.3 được kiểm bằng ba nguồn: số đo truy vấn ở mục 4.1, đánh giá trợ lý AI ở mục 4.2, và một bộ kiểm thử bổ sung chạy hai lần ngày 10/12/2026 bằng một kịch bản Python trên môi trường đánh giá (mục E.2 Phụ lục E). Kịch bản trỏ dịch vụ định giá tới một máy chủ cục bộ chỉ nhận kết nối mà không trả lời, kết nối SignalR bằng WebSocket, và chèn ảnh của tin kiểm thử bằng SQL. Lần chạy 1 có 8 trên 10 ca bổ sung đạt. <!-- nguon: NFR_CA_TONG, NFR_CA_DAT --> Xét theo yêu cầu, lần này NFR-03 đạt một phần và NFR-11 không đạt; cả hai được sửa ở PR #87, và lần chạy 2 đạt cả 10 ca. <!-- nguon: NFR2_CA_DAT --> Bảng 5.4 tổng hợp kết quả hiện tại, tức lần chạy 2.

**Bảng 5.4.** Kết quả đánh giá yêu cầu phi chức năng

| Mã | Tiêu chí đo | Cách đo | Kết quả | Đánh giá |
|---|---|---|---|---|
| NFR-01 | p95 dưới 1 giây, mỗi loại truy vấn ít nhất 50 lần | Đo HTTP trên dữ liệu mô phỏng (mục 4.1) | p95 bán kính 68,9 ms, vùng đi lại 488,2 ms, vùng kèm vòng tròn bao 348,9 ms, lớp giá 77,8 ms <!-- nguon: DO_BANKINH_P95, DO_VUNG_P95, DO_VUNGVONG_P95, DO_LUOIGIA_P95 --> | Đạt |
| NFR-02 | Truy vấn vị trí dùng chỉ mục không gian | `EXPLAIN` từng loại truy vấn | Bán kính và vùng kèm vòng tròn bao dùng GiST; truy vấn chỉ có `within` quét tuần tự | Một phần |
| NFR-03 | Vượt ngưỡng tạo tin nhận 429, tìm kiếm vẫn 200 | Kịch bản: 11 lần tạo tin liên tiếp | Lần thứ 11 nhận 429 kèm `Retry-After` 100 giây (không bảo đảm đã có lượt), tìm kiếm 200 <!-- nguon: NFR2_RETRY_AFTER --> | Đạt |
| NFR-04 | Token làm mới đã xoay vòng bị từ chối | Kịch bản: dùng lại token cũ; đăng xuất mọi thiết bị | Dùng lại bị từ chối và cả chuỗi token bị thu hồi; sau đăng xuất mọi thiết bị, làm mới bị từ chối | Đạt |
| NFR-05 | Không đăng nhập 401, tài khoản thường 403 | Kịch bản trên 5 bộ điều khiển quản trị <!-- nguon: ADMIN_CONTROLLERS --> | Đúng 401, 403; quản trị viên 200 | Đạt |
| NFR-06 | Chỉ trả token tạm; phiên tối đa 3 phút <!-- nguon: PHIEN_GIONG_NOI --> | TC-06; kiểm tra mã | Phản hồi chỉ gồm token tạm, thời hạn, tên mô hình | Đạt |
| NFR-07 | Nhu cầu khớp không lộ danh tính; không lưu IP thô | TC-13; đọc `ListingViewTracker` | Phản hồi chỉ có bí danh; lượt xem lưu giá trị băm | Đạt |
| NFR-08 | Chờ tối đa 5 giây, ngắt mạch, chức năng khác không ảnh hưởng <!-- nguon: TO_DINH_GIA --> | Kịch bản: dịch vụ định giá không trả lời | 503 sau 5.056,3 ms; lần sau 503 sau 3,0 ms; tìm kiếm 200 <!-- nguon: NFR2_08_LAN1, NFR2_08_LAN2 --> | Đạt |
| NFR-09 | Chờ tối đa 20 giây, lỗi thì gợi ý bộ lọc <!-- nguon: TO_TRO_LY --> | Đọc `GroqChatClient`, `AssistantBar.tsx` | Thời gian chờ và thông báo gợi ý dùng bộ lọc có trong mã | Chỉ kiểm tra mã |
| NFR-10 | Mô hình chỉ trả bộ lọc | Kiểm tra mã; bộ 43 câu (mục 4.2) <!-- nguon: EVAL_TRO_LY_SO_CAU --> | Kết quả luôn lấy từ điểm cuối tìm kiếm | Đạt |
| NFR-11 | BR-01 đúng khi gửi duyệt đồng thời | Kịch bản: 4 lần cho mỗi trường hợp <!-- nguon: NFR11_SO_LAN --> | Cả bất động sản và tin cho căn: luôn đúng một tin sống; mọi yêu cầu thua nhận 409 (8/8), không có 500 <!-- nguon: NFR2_409 --> | Đạt |
| NFR-12 | Kiểm thử tự động khi tích hợp; 100% ca đạt | Mục 5.2 | 381/381 đạt trên máy phát triển và trong CI <!-- nguon: TEST_TONG_1012B, CI_KIEM_THU --> | Đạt |
| NFR-13 | Thông điệp lỗi rõ; phiên khác cập nhật không tải lại | Kịch bản API và SignalR; kiểm tra mã giao diện | 400 "Cần ít nhất 1 ảnh trước khi gửi duyệt."; sự kiện tới phiên quản trị và chủ tin | Một phần |

*(Nguồn: Tác giả, 2026, chi tiết ở mục 4.1 và mục E.1, E.2 Phụ lục E)*

**Tranh chấp khi gửi duyệt (NFR-11).** Ở lần chạy 1, hai yêu cầu gửi duyệt tin cho cả bất động sản đến gần như cùng lúc đều được nhận ở 3/4 lần, <!-- nguon: NFR11A_VI_PHAM --> vì cả hai cùng qua bước kiểm tra ở tầng dịch vụ và chỉ mục duy nhất `UX_Listings_OneLivePerSlot` coi các giá trị căn rỗng là khác nhau. PR #87 tạo lại chỉ mục với `NULLS NOT DISTINCT`; lần chạy 2 không còn lần nào có hai tin sống. <!-- nguon: NFR2_11A_VI_PHAM --> Trước lần chạy 2, ba tin trùng do lần chạy 1 để lại phải được đóng thì chỉ mục mới tạo được (mục E.2 Phụ lục E). <!-- nguon: NFR2_DONG_TIN -->

**Ánh xạ lỗi.** Với tin cho căn, chỉ mục cũ chặn đúng nhưng yêu cầu thua nhận 500 ở 3/4 lần; <!-- nguon: NFR11B_500 --> PR #87 đổi lỗi vi phạm chỉ mục thành 409 kèm thông báo tiếng Việt. Kết quả 409 ở lần chạy 2 không cho biết tầng dịch vụ hay chỉ mục đã chặn; việc đổi mã 23505 thành 409 được kiểm riêng bằng `ListingSlotConstraintTests`. Mỗi trường hợp chỉ thử 4 lần, nên kết quả chạy thật là minh chứng trên mẫu nhỏ; bảo đảm chính đến từ ràng buộc của cơ sở dữ liệu. <!-- nguon: NFR11_SO_LAN -->

**Giới hạn tần suất (NFR-03).** Ở lần chạy 1, yêu cầu đạt một phần vì phản hồi 429 thiếu `Retry-After`: bộ giới hạn cửa sổ trượt không cung cấp giá trị mà mã cần đọc. PR #87 tính giá trị này bằng độ dài một phân đoạn. Đây chỉ là mốc thử lại sớm, không phải cam kết có lượt: nếu phân đoạn vừa trượt ra không chứa lượt nào, lần thử lại vẫn nhận 429.

**Phiên đăng nhập và SignalR.** Sau khi đăng xuất mọi thiết bị, token truy cập cũ vẫn dùng được tới khi hết hạn, tối đa 60 phút; đây là đánh đổi của JWT phi trạng thái đã nêu ở Chương 3. <!-- nguon: TOKEN_TRUY_CAP --> Với NFR-13, phiên quản trị thứ hai nhận sự kiện sau 26,9 ms khi có tin gửi duyệt, chủ tin nhận thông báo duyệt sau 59,7 ms, <!-- nguon: NFR2_13_GUI, NFR2_13_CHU --> nhưng sự kiện hàng đợi sau khi duyệt đến sau 2.119,1 ms vì chỉ phát khi yêu cầu duyệt kết thúc, mà yêu cầu này phải chờ bước gửi thư thất bại của môi trường đánh giá. <!-- nguon: NFR2_13_AD --> Việc giao diện tự tải lại dữ liệu khi nhận sự kiện mới được kiểm tra mã.

## 5.5. TỔNG HỢP KẾT QUẢ CÁC GIẢI PHÁP

Bảng 5.5 tóm tắt chỉ số chính của từng giải pháp đã đo ở Chương 4, kèm mục chứa chi tiết.

**Bảng 5.5.** Tổng hợp kết quả các giải pháp

| Giải pháp | Chỉ số chính | Mục |
|---|---|---|
| Tìm kiếm hợp nhất, vùng đi lại | Ở Trung tâm Quận 1, 14,0% tin trong vòng tròn không tới được trong 15 phút, 7,3% tin tới được nằm ngoài vòng tròn <!-- nguon: ISO_Q1_TL_VT, ISO_Q1_TL_ISO, ISO_PHUT --> | 4.1 |
| Trợ lý AI và KiGi | Khớp hoàn toàn từ 79% lên 91% trên bộ 43 câu; KiGi mới kiểm bước cấp phiên <!-- nguon: EVAL_120B_TRUOC_KHOP, EVAL_120B_SAU_KHOP, EVAL_TRO_LY_SO_CAU --> | 4.2 |
| Ghép đôi và sàng lọc nhu cầu | 83 ca kiểm thử đơn vị; 6 ca chức năng đạt <!-- nguon: TEST_NHU_CAU_TONG, KTCN_NHOM_NC --> | 4.3 |
| Định giá tự động | MdAPE 17,44% so với 26,83% của mô hình nền tốt nhất; độ phủ khoảng 80% nhóm cao 78,7% <!-- nguon: AVM_MDAPE, AVM_BASE_RIDGE, AVM_COVER_CAO --> | 4.4 |
| Chỉ số giá hedonic | Dao động 2,36 điểm/tuần so với 4,23 điểm/tuần của trung vị thô; sai số kiểm tra lùi 2,723% nên không đưa ra dự báo <!-- nguon: NB02_DAO_DONG_HEDONIC, NB02_DAO_DONG_THO, NB02_SAI_SO_LUI --> | 4.5 |
| Toà nhà và căn 3D | Dựng hình từ đường viền và danh sách căn, không cần tệp mô hình; có kiểm thử `BuildingModelTests` | 4.6 |
| Kiểm soát chất lượng thông tin | Mọi tin công khai qua kiểm duyệt có lưu vết (TC-09 đến TC-11, TC-19); không dùng học máy | 4.7 |

*(Nguồn: Tác giả, 2026, tổng hợp từ Chương 4)*

## 5.6. MỨC ĐỘ HOÀN THÀNH MỤC TIÊU

Bảng 5.6 đối chiếu các mục tiêu của đề cương với kết quả đạt được; phần điều chỉnh phạm vi đã giải trình ở Mở đầu.

**Bảng 5.6.** Mức độ hoàn thành mục tiêu đề cương

| Mục tiêu đề cương | Mức đáp ứng | Minh chứng |
|---|---|---|
| 1. Hạ tầng thu thập, xử lý, tổ chức dữ liệu | Một phần: quy trình chuẩn hoá và chia dữ liệu từ một nguồn công khai, phục vụ định giá, chỉ số giá; chưa có tầng lưu trữ và điều phối dữ liệu riêng | 4.4.1, 4.5 |
| 2. Tìm kiếm theo yếu tố không gian nâng cao, so với tìm theo khoảng cách | Đạt: thực nghiệm vùng đi lại so với vòng tròn; độ trễ đạt NFR-01 | 4.1, 5.4 |
| 3a. Định giá tham khảo | Đạt cho tin bán; có khoảng giá hiệu chỉnh và ngắt mạch; vị trí mới ở mức tên địa danh | 4.4, 5.4 |
| 3b. Độ tin cậy thông tin tin đăng | Một phần: kiểm duyệt, báo vi phạm, minh bạch chi phí, cảnh báo giá lệch; không dùng học máy | 4.7, 5.3 |
| Phân hệ: Đối tác và Giao dịch, Tài chính, Vận hành | Điều chỉnh: loại khỏi phạm vi | Mở đầu |
| Sản phẩm: có khả năng vận hành thực tế | Một phần: đóng gói container, CI, mã hạ tầng và quy trình triển khai; kiểm thử trên môi trường cục bộ | 3.6, 4.9, 5.2 |

*(Nguồn: Tác giả, 2026)*

Ma trận truy vết đầy đủ ở mục E.3 Phụ lục E nối mỗi yêu cầu chức năng tới ca sử dụng, thành phần thiết kế ở Chương 3, tệp mã và ca kiểm thử. Cả 35 yêu cầu đều có ca sử dụng, thành phần thiết kế và mã hiện thực; 10 yêu cầu có ca kiểm thử phủ phần chính, 22 yêu cầu được kiểm thử một phần vì còn hành vi nêu trong yêu cầu chưa có ca kiểm, 3 yêu cầu chỉ kiểm tra mã là so sánh tin, gợi ý giá khi đăng và thống kê hiệu quả tin. <!-- nguon: YC_FR, TRUY_DA_KIEM, TRUY_MOT_PHAN, TRUY_CHI_MA --> Phần chưa kiểm thử chủ yếu là các nhánh phụ của vòng đời tin, nhu cầu và kiểm duyệt (đẩy tin, gia hạn, từ chối, duyệt hàng loạt), thao tác xử lý báo vi phạm và khoá tài khoản qua API, luồng phụ thuộc dịch vụ ngoài (thư, đăng nhập Google, hội thoại giọng nói) và phần hiển thị.

## 5.7. TIỂU KẾT

Chương 5 cho thấy 381 ca kiểm thử tự động đều đạt, 19 trên 20 ca kiểm thử chức năng đạt sau khi sửa lỗi đăng ký, và phần lớn yêu cầu phi chức năng được kiểm chứng bằng số đo hoặc kịch bản chạy thật. <!-- nguon: TEST_TONG_1012B, KTCN_DAT_SAU, KTCN_TONG --> Các lỗi sản phẩm mà quá trình đánh giá phát hiện, gồm cả lỗi BR-01 khi gửi duyệt đồng thời và thiếu tiêu đề `Retry-After`, đều đã được sửa qua PR #82, #85, #86, #87 và kiểm thử lại. Các điểm còn yếu được ghi trung thực: truy vấn chỉ có vùng đi lại chưa dùng chỉ mục không gian, token truy cập còn hiệu lực tới khi hết hạn sau khi đăng xuất, việc giao diện tự cập nhật theo sự kiện (NFR-13) và cách trợ lý AI xử lý lỗi (NFR-09) mới được kiểm tra mã, và hơn nửa số yêu cầu chức năng mới được kiểm thử một phần. Các mục tiêu tìm kiếm không gian và định giá tham khảo đạt; mục tiêu dữ liệu, độ tin cậy thông tin và khả năng vận hành đạt một phần.
