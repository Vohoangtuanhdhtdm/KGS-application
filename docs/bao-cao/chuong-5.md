# CHƯƠNG 5. KIỂM THỬ VÀ ĐÁNH GIÁ

Chương này đánh giá BigFortune như một hệ thống tích hợp: kết quả các bộ kiểm thử tự động, kiểm thử chức năng theo ca sử dụng, đo các yêu cầu phi chức năng theo tiêu chí ở mục 2.2.3, rồi đối chiếu kết quả với mục tiêu của đồ án. Kết quả thực nghiệm của từng giải pháp đã trình bày ở Chương 4 nên ở đây chỉ được tham chiếu; danh sách ca kiểm thử, ma trận truy vết và bộ câu đánh giá trợ lý AI đầy đủ nằm ở Phụ lục E.

## 5.1. MỤC TIÊU, PHƯƠNG PHÁP VÀ MÔI TRƯỜNG KIỂM THỬ

Kiểm thử nhằm hai mục tiêu: chứng minh mỗi yêu cầu chức năng có ca kiểm thử hoặc ít nhất được kiểm tra mã, và kiểm chứng các tiêu chí đo của yêu cầu phi chức năng bằng số liệu thật. Dựa trên cách phân biệt kiểm thử đơn vị, kiểm thử thành phần, kiểm thử hệ thống và kiểm thử theo yêu cầu của Sommerville (2015), đồ án tổ chức bốn mức ở Bảng 5.1: kiểm thử đơn vị cho lớp quy tắc và hàm thuần; kiểm thử tích hợp gọi điểm cuối thật qua HTTP với cơ sở dữ liệu thật; kiểm thử chức năng hộp đen theo ca sử dụng, kết quả mong đợi viết trước khi chạy; kiểm thử phi chức năng gồm đo độ trễ, đọc kế hoạch thực thi truy vấn, kịch bản kiểm thử và kiểm tra mã.

**Bảng 5.1.** Các mức kiểm thử, công cụ và minh chứng

| Mức kiểm thử | Đối tượng | Công cụ | Môi trường, minh chứng |
|---|---|---|---|
| Đơn vị | Lớp quy tắc tĩnh, dịch vụ với phụ thuộc giả, hàm thuần phía giao diện và dịch vụ học máy | xUnit, Vitest, pytest | Máy phát triển và CI; `so-lieu/test-*-2026-12-10.log` |
| Tích hợp API | Điểm cuối REST, kênh SignalR, cơ sở dữ liệu PostgreSQL + PostGIS | Kịch bản Python `do_truy_van.py`, `kiem_thu_nfr.py` | `bigfortune_eval`, API bản Release cổng 5298 |
| Chức năng theo ca sử dụng | Luồng chính và luồng âm tính của các UC trọng tâm | Gọi API; Playwright trên Microsoft Edge cho bước giao diện | `so-lieu/kiem-thu-chuc-nang.md` |
| Phi chức năng | NFR-01 đến NFR-13 | Đo độ trễ, `EXPLAIN`, kịch bản kiểm thử, kiểm tra mã | `so-lieu/do-truy-van.md`, `so-lieu/kiem-thu-nfr.md` |

*(Nguồn: Tác giả, 2026)*

Môi trường đánh giá là cơ sở dữ liệu riêng `bigfortune_eval`, tách khỏi cơ sở dữ liệu phát triển, chứa 23.926 tin cho thuê là **dữ liệu mô phỏng** do `SeedCorpusController` sinh và được duyệt hàng loạt; <!-- nguon: EVAL_SO_TIN --> số đo tìm kiếm vì vậy phản ánh cách sinh dữ liệu, không phản ánh thị trường thật. Máy chủ thư được trỏ về `127.0.0.1:1` nên mọi thư gửi đi đều thất bại tại chỗ; tài khoản kiểm thử dùng miền `@bigfortune.test`, mật khẩu sinh ngẫu nhiên và không lưu lại. Mọi số đo của chương lấy từ môi trường cục bộ này.

## 5.2. KIỂM THỬ TỰ ĐỘNG

Ba bộ kiểm thử tự động được chạy lại ngày 10/12/2026 trên mã đã gồm hai bản sửa lỗi PR #82 và PR #85 (Bảng 5.2). <!-- nguon: TEST_NGAY_1012 -->

**Bảng 5.2.** Kết quả kiểm thử tự động theo thành phần

| Thành phần | Khung kiểm thử | Phạm vi chính | Số ca | Đạt |
|---|---|---|---|---|
| Máy chủ API (`kgs-api/kgs-api.Tests`) | xUnit | 31 lớp: luật nhu cầu và ghép đôi, kết quả báo vi phạm, quản trị, trợ lý AI, truy hồi tin, đơn vị hành chính, ngắt mạch định giá, phiên giọng nói | 258 | 258 <!-- nguon: TEST_BE_LOP_1012, TEST_BE_TONG_1012, TEST_BE_DAT_1012 --> |
| Ứng dụng web (`quanly-tai-san`) | Vitest | 9 tệp: công cụ và vòng đời phiên KiGi, âm thanh PCM, nháp và trạng thái nhu cầu, mã hoá địa chỉ, trục biểu đồ chỉ số giá | 53 | 53 <!-- nguon: TEST_FE_TEP_1012, TEST_FE_TONG_1012, TEST_FE_DAT_1012 --> |
| Dịch vụ học máy (`ml-service`) | pytest | 2 tệp: chuẩn hoá dữ liệu vào, chỉ số giá và dự báo | 49 | 49 <!-- nguon: TEST_ML_TEP_1012, TEST_ML_TONG_1012, TEST_ML_DAT_1012 --> |
| Tổng | | | 360 | 360 <!-- nguon: TEST_TONG_1012 --> |

*(Nguồn: `docs/bao-cao/so-lieu/test-backend-2026-12-10.log`, `test-frontend-2026-12-10.log`, `test-ml-2026-12-10.log`)*

Toàn bộ 360 ca đạt, đáp ứng NFR-12. <!-- nguon: TEST_TONG_1012 --> So với lần chạy ngày 03/12/2026, phía máy chủ tăng 5 ca và phía giao diện tăng 4 ca, đều là kiểm thử hồi quy viết kèm các bản sửa lỗi ở mục 5.3. <!-- nguon: TEST_BE_TANG_1012, TEST_FE_TANG_1012 --> Phần lớn ca phía máy chủ kiểm lớp quy tắc tĩnh ở tầng miền nên chạy trong vài giây mà không cần cơ sở dữ liệu; đổi lại, các truy vấn SQL chỉ được kiểm ở mức tích hợp (mục 5.4) chứ chưa có bộ kiểm thử tích hợp tự động. Trong 5 job song song của `ci.yml`, chạy ở mỗi yêu cầu hợp nhất mã (pull request) và mỗi lần đẩy lên nhánh chính, bộ xUnit và bộ pytest được chạy tự động (mục 4.9); <!-- nguon: CI_JOB --> job giao diện mới kiểm tra kiểu và dựng ứng dụng, chưa chạy Vitest, nên bộ kiểm thử giao diện hiện vẫn chạy thủ công.

## 5.3. KIỂM THỬ CHỨC NĂNG THEO CA SỬ DỤNG

Bộ kiểm thử chức năng gồm 20 ca, chạy ngày 03/12/2026 trên môi trường đánh giá, mỗi ca có mã TC (test case) riêng, tiền điều kiện, các bước và kết quả mong đợi viết trước khi chạy; 18 ca đạt ở lần chạy đầu. <!-- nguon: KTCN_TONG, KTCN_DAT --> Bảng 5.3 tóm tắt theo nhóm ca sử dụng; bảng đầy đủ ở mục E.1 Phụ lục E.

**Bảng 5.3.** Kết quả kiểm thử chức năng theo nhóm ca sử dụng

| Nhóm (ca sử dụng) | Ca kiểm thử | Số ca | Đạt lần đầu | Ghi chú |
|---|---|---|---|---|
| Tìm kiếm và AI (UC01, UC02, UC03) | TC-01 đến TC-06, TC-20 | 7 | 6 | TC-03 không đạt do thiết kế ca, thay bằng TC-04 <!-- nguon: KTCN_NHOM_TIM, KTCN_NHOM_TIM_DAT --> |
| Tài khoản (UC05) | TC-07 | 1 | 0 | Lỗi sản phẩm, đã sửa ở PR #82, chạy lại đạt <!-- nguon: KTCN_NHOM_MOT --> |
| Đăng tin (UC13) | TC-08 | 1 | 1 | Chặn gửi duyệt khi chưa có ảnh <!-- nguon: KTCN_NHOM_MOT --> |
| Kiểm duyệt tin (UC20) | TC-09 đến TC-11 | 3 | 3 | Gồm duyệt tin không ở trạng thái chờ (409) <!-- nguon: KTCN_NHOM_QT --> |
| Nhu cầu và ghép đôi (UC07, UC09, UC17, UC21) | TC-12 đến TC-17 | 6 | 6 | Gồm ẩn danh, trả lời hai lần, lời mời hết hạn <!-- nguon: KTCN_NHOM_NC --> |
| Tương tác (UC08, UC10) | TC-18, TC-19 | 2 | 2 | Gồm gửi trùng, tự gửi cho tin của mình <!-- nguon: KTCN_NHOM_TT --> |

*(Nguồn: `docs/bao-cao/so-lieu/kiem-thu-chuc-nang.md`)*

Hai ca không đạt có bản chất khác nhau. TC-03 dịch đúng câu "phòng trọ dưới 4 triệu ở Bình Thạnh cho nuôi mèo" thành bộ lọc, nhưng dữ liệu mô phỏng không có tin nào dưới ngưỡng đó; kỳ vọng "có ít nhất một tin" là sai sót của người thiết kế ca, nên ca được giữ là không đạt và TC-04 lặp lại với ngưỡng có dữ liệu. TC-07 là lỗi sản phẩm thật: khi gửi thư xác nhận thất bại, đăng ký trả HTTP 500 dù tài khoản đã được lưu. Nguyên nhân là `AuthService.RegisterAsync` không bắt ngoại lệ của bước gửi thư; bản sửa ở PR #82 bắt lỗi, ghi cảnh báo, vẫn trả phản hồi đăng ký và thêm kiểm thử hồi quy `RegisterEmailFailureTests`. Ca được chạy lại ngày 10/12/2026 với máy chủ thư vẫn bị chặn và đạt, nên sau lần chạy lại có 19 trên 20 ca đạt. <!-- nguon: KTCN_CHAY_LAI_NGAY, KTCN_DAT_SAU, KTCN_TONG -->

Ngoài bộ ca trên, hai lỗi khác được phát hiện trong quá trình đánh giá. Khi chụp ảnh giao diện, trục tung biểu đồ chỉ số giá lặp và cắt cụt nhãn do miền trục là số thập phân và lề âm; PR #82 thêm hàm chọn bước chia `priceAxis` cùng kiểm thử `priceAxis.test.ts`. Khi đối chiếu mã với quy tắc BR-12 ở Chương 2, tin bị gỡ trong lúc chờ duyệt rồi được khôi phục lại lên thẳng trạng thái hiển thị, bỏ qua kiểm duyệt; PR #85 sửa `AdminRules` và thêm kiểm thử cho các trường hợp gỡ tay. Cả ba lỗi đều được sửa kèm kiểm thử hồi quy trước lần chạy lại ở mục 5.2.

## 5.4. ĐÁNH GIÁ YÊU CẦU PHI CHỨC NĂNG

Các tiêu chí đo ở mục 2.2.3 được kiểm bằng ba nguồn: số đo truy vấn ở mục 4.1, đánh giá trợ lý AI ở mục 4.2, và một bộ kiểm thử bổ sung chạy ngày 10/12/2026 bằng `docs/bao-cao/tools/kiem_thu_nfr.py` trên môi trường đánh giá. Kịch bản tự khởi động API, trỏ dịch vụ định giá tới một máy chủ cục bộ chỉ nhận kết nối mà không trả lời, kết nối kênh SignalR bằng WebSocket như ứng dụng web, và ghi từng bước vào `so-lieu/kiem-thu-nfr.json`; ảnh của tin kiểm thử được chèn bằng SQL thay vì tải lên dịch vụ bên ngoài. Trong 10 ca bổ sung có 8 ca đạt. <!-- nguon: NFR_CA_TONG, NFR_CA_DAT --> Bảng 5.4 tổng hợp kết quả; "chỉ kiểm tra mã" nghĩa là chưa có kiểm thử chạy thật cho tiêu chí đó.

**Bảng 5.4.** Kết quả đánh giá yêu cầu phi chức năng

| Mã | Tiêu chí đo | Cách đo | Kết quả | Đánh giá |
|---|---|---|---|---|
| NFR-01 | p95 dưới 1 giây, mỗi loại truy vấn ít nhất 50 lần | Đo HTTP trên dữ liệu mô phỏng (mục 4.1) | p95 bán kính 68,9 ms, vùng đi lại 488,2 ms, vùng kèm vòng tròn bao 348,9 ms, lớp giá 77,8 ms <!-- nguon: DO_BANKINH_P95, DO_VUNG_P95, DO_VUNGVONG_P95, DO_LUOIGIA_P95 --> | Đạt |
| NFR-02 | Truy vấn vị trí dùng chỉ mục không gian | `EXPLAIN` từng loại truy vấn | Bán kính và vùng kèm vòng tròn bao dùng GiST; truy vấn chỉ có `within` quét tuần tự | Một phần |
| NFR-03 | Vượt ngưỡng tạo tin nhận 429, tìm kiếm vẫn 200 | Kịch bản: 11 lần tạo tin liên tiếp | Lần thứ 11 nhận 429, tìm kiếm 200; phản hồi thiếu tiêu đề `Retry-After` <!-- nguon: NFR03_LAN_CHAN --> | Một phần |
| NFR-04 | Token làm mới đã xoay vòng bị từ chối | Kịch bản: dùng lại token cũ; đăng xuất mọi thiết bị | Dùng lại bị từ chối và cả chuỗi token bị thu hồi; sau đăng xuất mọi thiết bị, làm mới bị từ chối | Đạt |
| NFR-05 | Không đăng nhập 401, tài khoản thường 403 | Kịch bản trên 5 bộ điều khiển quản trị <!-- nguon: ADMIN_CONTROLLERS --> | Đúng 401, 403; quản trị viên 200 | Đạt |
| NFR-06 | Chỉ trả token tạm; phiên tối đa 3 phút <!-- nguon: PHIEN_GIONG_NOI --> | TC-06; kiểm tra mã | Phản hồi chỉ gồm token tạm, thời hạn, tên mô hình | Đạt |
| NFR-07 | Nhu cầu khớp không lộ danh tính; không lưu IP thô | TC-13; đọc `ListingViewTracker` | Phản hồi chỉ có bí danh; lượt xem lưu giá trị băm | Đạt |
| NFR-08 | Chờ tối đa 5 giây, ngắt mạch, chức năng khác không ảnh hưởng <!-- nguon: TO_DINH_GIA --> | Kịch bản: dịch vụ định giá không trả lời | 503 sau 5.088,1 ms; lần sau 503 sau 26,6 ms; tìm kiếm 200 <!-- nguon: NFR08_LAN1, NFR08_LAN2 --> | Đạt |
| NFR-09 | Chờ tối đa 20 giây, lỗi thì gợi ý bộ lọc <!-- nguon: TO_TRO_LY --> | Đọc `GroqChatClient`, `AssistantBar.tsx` | Thời gian chờ và thông báo gợi ý dùng bộ lọc có trong mã | Chỉ kiểm tra mã |
| NFR-10 | Mô hình chỉ trả bộ lọc | Kiểm tra mã; bộ 43 câu (mục 4.2) <!-- nguon: EVAL_TRO_LY_SO_CAU --> | Kết quả luôn lấy từ điểm cuối tìm kiếm | Đạt |
| NFR-11 | BR-01 đúng khi gửi duyệt đồng thời | Kịch bản: 4 lần cho mỗi trường hợp <!-- nguon: NFR11_SO_LAN --> | Cả bất động sản: hai tin cùng được nhận ở 3/4 lần; tin cho căn: luôn đúng một tin, nhưng yêu cầu bị chặn trả 500 ở 3/4 lần <!-- nguon: NFR11A_VI_PHAM, NFR11B_500 --> | Không đạt |
| NFR-12 | 100% ca kiểm thử tự động đạt | Mục 5.2 | 360/360 đạt; CI chưa chạy bộ Vitest <!-- nguon: TEST_TONG_1012 --> | Đạt |
| NFR-13 | Thông điệp lỗi rõ; phiên khác cập nhật không tải lại | Kịch bản API và SignalR; kiểm tra mã giao diện | 400 "Cần ít nhất 1 ảnh trước khi gửi duyệt."; sự kiện tới phiên quản trị và chủ tin | Một phần |

*(Nguồn: `docs/bao-cao/so-lieu/do-truy-van.md`, `kiem-thu-nfr.md`, `kiem-thu-chuc-nang.md`)*

Bốn phát hiện cần ghi rõ. Thứ nhất, NFR-11 không đạt với tin cho cả bất động sản: chỉ mục duy nhất `UX_Listings_OneLivePerSlot` trên cặp tài sản và căn coi giá trị căn rỗng là khác nhau, nên khi hai yêu cầu gửi duyệt đến gần như cùng lúc, cả hai cùng qua bước kiểm tra ở tầng dịch vụ; với tin cho căn, chỉ mục chặn đúng nhưng ngoại lệ vi phạm ràng buộc chưa được đổi thành 409. Thứ hai, mã đặt `Retry-After` từ siêu dữ liệu của lượt bị từ chối, nhưng bộ giới hạn cửa sổ trượt không cung cấp giá trị này nên tiêu đề không xuất hiện, khác với thiết kế ở mục 3.5.2. Thứ ba, sau khi đăng xuất mọi thiết bị, token truy cập cũ vẫn dùng được tới khi hết hạn tối đa 60 phút; đây là đánh đổi của JWT phi trạng thái đã nêu ở Chương 3. <!-- nguon: TOKEN_TRUY_CAP --> Thứ tư, ở NFR-13, phiên quản trị thứ hai nhận sự kiện sau 22,0 ms khi có tin gửi duyệt và chủ tin nhận thông báo duyệt sau 82,0 ms; <!-- nguon: NFR13_GUI, NFR13_CHU --> sự kiện hàng đợi sau khi duyệt đến sau 2.132,5 ms vì bộ lọc `[SignalAdmins]` chỉ phát khi yêu cầu duyệt kết thúc, mà yêu cầu này phải chờ bước gửi thư thất bại của môi trường đánh giá. <!-- nguon: NFR13_AD --> Việc giao diện tự tải lại dữ liệu khi nhận sự kiện (`src/lib/realtime.tsx`) mới được kiểm tra mã.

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
| 1. Hạ tầng thu thập, xử lý, tổ chức dữ liệu | Một phần: quy trình chuẩn hoá và chia dữ liệu phục vụ định giá, chỉ số giá; chưa có tầng lưu trữ và điều phối dữ liệu riêng | 4.4.1, 4.5 |
| 2. Tìm kiếm theo yếu tố không gian nâng cao, so với tìm theo khoảng cách | Đạt: thực nghiệm vùng đi lại so với vòng tròn; độ trễ đạt NFR-01 | 4.1, 5.4 |
| 3a. Định giá tham khảo | Đạt cho tin bán; có khoảng giá hiệu chỉnh và ngắt mạch | 4.4, 5.4 |
| 3b. Độ tin cậy thông tin tin đăng | Một phần: kiểm duyệt, báo vi phạm, minh bạch chi phí, cảnh báo giá lệch; không dùng học máy | 4.7, 5.3 |
| 4. Phân hệ Đối tác và Giao dịch, Tài chính, Vận hành | Điều chỉnh: loại khỏi phạm vi | Mở đầu |
| 5. Sản phẩm có khả năng vận hành thực tế | Một phần: đóng gói container, CI, mã hạ tầng và quy trình triển khai; kiểm thử trên môi trường cục bộ | 3.6, 4.9, 5.2 |

*(Nguồn: Tác giả, 2026)*

Ma trận truy vết đầy đủ ở mục E.3 Phụ lục E nối mỗi yêu cầu chức năng tới ca sử dụng, thành phần thiết kế ở Chương 3, tệp mã và ca kiểm thử. Cả 35 yêu cầu đều có ca sử dụng, thành phần thiết kế và mã hiện thực; 23 yêu cầu có ca kiểm thử phủ đủ, 9 yêu cầu được kiểm thử một phần, 3 yêu cầu chỉ kiểm tra mã là so sánh tin, gợi ý giá khi đăng và thống kê hiệu quả tin. <!-- nguon: YC_FR, TRUY_DA_KIEM, TRUY_MOT_PHAN, TRUY_CHI_MA --> Phần chưa kiểm thử chủ yếu là luồng phụ thuộc dịch vụ ngoài (thư, đăng nhập Google, hội thoại giọng nói) và phần hiển thị thuần giao diện.

## 5.7. TIỂU KẾT

Chương 5 cho thấy 360 ca kiểm thử tự động đều đạt, 19 trên 20 ca kiểm thử chức năng đạt sau khi sửa lỗi đăng ký, và phần lớn yêu cầu phi chức năng được kiểm chứng bằng số đo hoặc kịch bản chạy thật. <!-- nguon: TEST_TONG_1012, KTCN_DAT_SAU, KTCN_TONG --> Quá trình đánh giá phát hiện và sửa ba lỗi sản phẩm, đồng thời chỉ ra các điểm còn yếu được ghi trung thực: BR-01 chưa được bảo đảm khi gửi duyệt đồng thời tin cho cả bất động sản, thiếu tiêu đề `Retry-After`, truy vấn chỉ có vùng đi lại chưa dùng chỉ mục không gian. Các mục tiêu tìm kiếm không gian và định giá tham khảo đạt; mục tiêu dữ liệu, độ tin cậy thông tin và khả năng vận hành đạt một phần.
