# Rà soát báo cáo BigFortune v4

**Phạm vi rà soát**
- Tệp: `docs/bao-cao/word/BaoCao_BigFortune_v4.docx`.
- Đọc toàn bộ thân bài, từ Mở đầu đến Kết luận và kiến nghị (70 trang).
- Số trang ghi trong bảng là số trang Ả Rập của thân bài.

**Cách rà soát**
- Quét tự động các lỗi sau:
  - câu dài
  - câu bị động kiểu "được … bởi"
  - từ cảm tính
  - từ viết tắt chưa có trong danh mục
  - hình và bảng chưa được dẫn trước khi xuất hiện
  - kiểu đặt dấu thanh
- Đọc thủ công từng chương để kiểm tra lập luận và tính nhất quán.

**Kết quả quét tự động: các điểm đã ổn**
- Không có "chúng ta", "bạn" hay mở bài sáo rỗng.
- Không dùng dấu gạch ngang dài.
- Dấu thanh thống nhất theo kiểu cũ (hóa, tòa, khóa).
- Mọi từ viết tắt dùng trong thân bài đều có trong danh mục.
- Mọi tham chiếu "Hình/Bảng/mục" đều trỏ tới đối tượng có thật.

Các mục dưới đây được xếp theo mức độ ảnh hưởng: nội dung, rồi thuật ngữ, văn phong, hình và bảng.

## A. Nội dung và tính nhất quán của lập luận

| # | Vị trí | Câu gốc (trích) | Vấn đề | Đề xuất sửa |
|---|---|---|---|---|
| A1 | 3.1.1, tr. 25, Bảng 3.1 | "Bảng 3.1 đối chiếu từng khoảng trống đã xác định tại mục 1.2.2" | Mục 1.2.2 nêu 4 khoảng trống, nhưng Bảng 3.1 có 6 dòng. Hai dòng "Khó diễn đạt nhu cầu bằng nhiều trường lọc" và "Chất lượng thông tin tin đăng" không có ở 1.2.2. Dòng cuối lại viết như một danh từ, không phải một khoảng trống. | Viết "đối chiếu các hạn chế ở mục 1.1 và khoảng trống ở mục 1.2.2 với…". Đổi dòng cuối thành "Chất lượng tin đăng phụ thuộc hoàn toàn vào người đăng". Hoặc bổ sung hai khoảng trống này vào 1.2.2. |
| A2 | 3.1.2 tr. 25; 3.3.1 tr. 30; Kết luận tr. 66 | "dùng chung cho tìm kiếm, thông báo tin mới và ghép đôi" … "Hình 3.3 minh họa năm nơi" | Số chức năng dùng chung bộ lọc không thống nhất: 3.1.2 nêu 3, 3.3.1 liệt kê 4 nhưng hình ghi "năm nơi", Kết luận nêu 4. | Liệt kê đủ năm nơi ngay trong 3.3.1, theo đúng Hình 3.3, rồi dùng cùng danh sách ở 3.1.2 và Kết luận. |
| A3 | Mở đầu, Ý nghĩa thực tiễn, tr. 4 | "theo kiến trúc có tính sẵn sàng cao (High Availability) tạo nền tảng cho khả năng mở rộng…" | Câu này khẳng định quá mức so với chính báo cáo: cơ sở dữ liệu chạy một vùng (3.8), và khả năng chịu lỗi chưa được kiểm chứng (5.8). | "Hệ thống được triển khai trên AWS với nhiều máy chủ ứng dụng trên hai vùng sẵn sàng. Khả năng chịu lỗi và co giãn của kiến trúc chưa được kiểm chứng bằng thực nghiệm (mục 5.8)." |
| A4 | 3.8, tr. 44 | "tầng ứng dụng được thiết kế để tiếp tục hoạt động khi mất một máy chủ hoặc một vùng sẵn sàng" | Cơ sở dữ liệu chỉ chạy một vùng, nên mất đúng vùng đó thì toàn hệ thống ngừng. Câu hiện tại dễ bị hiểu là cả hệ thống chịu được mất một vùng. | Thêm: "Tuy nhiên, khi mất vùng sẵn sàng chứa cơ sở dữ liệu, hệ thống ngừng phục vụ cho tới khi cơ sở dữ liệu được khôi phục." |
| A5 | 3.9, tr. 45 | "trên nền kiến trúc phân tầng gồm máy chủ API, ứng dụng web và dịch vụ học máy" | Nhầm hai khái niệm. Phân tầng là cấu trúc bên trong máy chủ API (3.2.2), còn ba thành phần thuộc kiến trúc tổng thể (3.2.1). | "…trên nền kiến trúc gồm ứng dụng web, máy chủ API phân tầng và dịch vụ học máy tách riêng…" |
| A6 | 3.3.5, tr. 36, công thức (3.1) | "Với mỗi mức tin cậy, gọi r₁ ≤ … ≤ rₙ là phần dư \|log y − log ŷ\|" | Các ký hiệu y, ŷ, n và ⌈·⌉ chưa được giải thích. "Mức tin cậy" (nhóm thấp, trung bình, cao) dễ bị nhầm với mức tin cậy 1 − α. | Thêm sau công thức: "trong đó y là giá rao, ŷ là giá dự đoán, n là số tin của nhóm trong tập hiệu chỉnh, ⌈·⌉ là phép làm tròn lên". Đổi "mức tin cậy" thành "nhóm tin cậy" trong đoạn này. |
| A7 | 3.3.7, tr. 37 | "chỉ số của tuần t là 100 · e^(βt − β0)" | Ký hiệu βt và β0 chưa được giải thích. | "…trong đó βt là hệ số của biến giả tuần t và β0 là hệ số của tuần gốc." |
| A8 | 4.1, tr. 46 | "hồ sơ di chuyển bằng ô tô của Mapbox, hồ sơ mà giao diện dùng chung cho xe máy và ô tô" | Đây là giới hạn quan trọng vì phương tiện phổ biến ở Việt Nam là xe máy, nhưng 5.2, 5.8 và Hạn chế đều không nhắc. | Thêm một gạch đầu dòng ở 5.8 và một câu ở Hạn chế: vùng đi lại cho xe máy được xấp xỉ bằng hồ sơ ô tô, nên có thể sai lệch ở đường hẻm và giờ cao điểm. |
| A9 | 3.4.3, tr. 39 | "mã căn có giá trị rỗng, trong khi PostgreSQL mặc định coi các giá trị rỗng là khác nhau" | Sai thuật ngữ: đây là giá trị NULL. "Rỗng" dễ bị hiểu là chuỗi rỗng, một khái niệm khác. | "…mã căn mang giá trị NULL, trong khi PostgreSQL mặc định coi các giá trị NULL là khác nhau… chỉ mục được khai báo để coi các giá trị NULL là bằng nhau…" |
| A10 | 3.3.4, tr. 34 | "tạo yêu cầu xem nhà theo đúng quy trình hỏi thuê thông thường" | Ghép đôi áp dụng cho cả mua bán, không chỉ cho thuê. | "…theo đúng quy trình gửi yêu cầu xem nhà thông thường…" |
| A11 | 2.3.2, tr. 21–22 | "Ba ca trọng tâm khác được mô tả tóm tắt dưới đây" | Ba đoạn này thực tế bao năm ca (UC02; UC07, UC17, UC09; UC20) và không ghi mã ca, nên khó truy vết sang phụ lục. | "Ba nhóm ca trọng tâm khác…". Ghi mã ca ở câu đầu mỗi đoạn, ví dụ "Ca tìm bằng ngôn ngữ tự nhiên (UC02)…". |
| A12 | 5.3, tr. 57 | "Ba mô hình trên Groq được so sánh trước và sau khi bổ sung…" | Mô hình openai/gpt-oss-20b chỉ có kết quả lần "Trước". Câu "Mô hình dự phòng cuối cùng chưa được đánh giá lại" không nêu đó là mô hình nào. | "Ba mô hình được chạy trước khi bổ sung quy tắc. Hai mô hình đầu được chạy lại sau khi bổ sung." Nêu tên mô hình dự phòng chưa được đánh giá lại. |
| A13 | 5.8, tr. 63 | "Khác biệt này cần được thông báo rõ cho người dùng khi bật nhận thông báo…" | Không rõ đây là tính năng đã có hay là kiến nghị. | Nếu chưa có, chuyển câu này sang mục Kiến nghị. Nếu đã có, viết "Giao diện thông báo cho người dùng…". **Bạn cần xác nhận.** |
| A14 | 5.9, tr. 63; 5.10, tr. 64; Kết luận, tr. 65 | "Mục tiêu nâng cao độ tin cậy thông tin (mục tiêu 3b)" | Ba nơi gọi mục tiêu theo ba cách: 5.9 chỉ đánh số mục tiêu 3b, Kết luận đánh số 1, 2, 3a, 3b và Sản phẩm. 5.9 không kết luận rõ mức đạt của Sản phẩm, trong khi 5.10 ghi "khả năng vận hành đạt một phần". | Dùng cùng cách gọi "mục tiêu 1, 2, 3a, 3b, sản phẩm" trong 5.9 và ghi rõ "sản phẩm: đạt một phần" như Kết luận. |
| A15 | 4.7, tr. 52 | "Các khoản phí, tiền cọc và nội quy được lưu thành điều kiện thuê để hiển thị tổng chi phí cố định." | Nội dung này thuộc hỗ trợ ra quyết định (3.3.7) và đã nêu ở đó. Đặt trong mục kiểm soát chất lượng làm lệch chủ đề. | Bỏ câu này khỏi 4.7. |
| A16 | 3.3.6, tr. 36 | "Mỗi tin được gắn nhãn chính chủ hoặc môi giới." | Không nói ai gắn nhãn và nhãn có được kiểm chứng không. Nếu người đăng tự khai, đây không phải biện pháp kiểm soát chất lượng. | "Mỗi tin hiển thị nhãn chính chủ hoặc môi giới do người đăng khai báo." **Bạn cần xác nhận cách gắn nhãn.** |
| A17 | 3.1.3, tr. 26 | "điều khoản sử dụng của Mapbox không cho phép lưu trữ vùng đẳng thời để tái sử dụng" | Ràng buộc then chốt này chưa có trích dẫn. | Dẫn nguồn trang điều khoản hoặc tài liệu Isochrone API của Mapbox có nêu điều này. **Bạn cần kiểm tra nguồn.** |
| A18 | 1.4, tr. 10–11; 2.1, tr. 14 | "hai trụ cột chính là tìm kiếm thông minh và kết nối…" | "Thông minh" là từ cảm tính và không kiểm chứng được. | "tìm kiếm theo khả năng tiếp cận và ngôn ngữ tự nhiên" hoặc "tìm kiếm mở rộng". |
| A19 | Mở đầu, Ý nghĩa thực tiễn, tr. 4 | "nâng cao trải nghiệm người dùng"; "góp phần thúc đẩy ứng dụng công nghệ số trong lĩnh vực bất động sản" | Lời khẳng định chung chung. Đồ án không có đánh giá với người dùng. | Bỏ câu cuối. Thay "nâng cao trải nghiệm người dùng" bằng "cho phép người dùng nêu nhu cầu bằng một câu thay vì điền nhiều trường lọc". |
| A20 | 3.5, tr. 40 | "Về các nguyên lý SOLID (Martin, 2018), …" | Đoạn chỉ minh họa ba trong năm nguyên lý. | "Về các nguyên lý trách nhiệm đơn nhất, phân tách giao diện và đảo ngược phụ thuộc trong bộ SOLID (Martin, 2018), …" |

## B. Thuật ngữ không nhất quán

| # | Vị trí | Biến thể đang dùng | Vấn đề | Đề xuất |
|---|---|---|---|---|
| B1 | Mở đầu tr. 4; 2.1 tr. 14; FR-02/03; NFR-01/02; Bảng 2.4; 3.3.2 | "vùng đẳng thời", "vùng đi lại", "vùng tiếp cận (theo thời gian di chuyển)", "Isochrone" | Bốn cách gọi cho cùng một khái niệm. Bảng 2.4 dùng "vùng đi lại" trước khi thuật ngữ được định nghĩa ở 3.3.2. | Định nghĩa một lần ở 1.3.2: "vùng đẳng thời (isochrone), trong đồ án gọi là vùng đi lại". Sau đó chỉ dùng "vùng đi lại" và bỏ câu định nghĩa lặp ở 3.3.2. |
| B2 | NFR-04, Bảng 3.2, Bảng 5.6 so với 3.6.1; Bảng 1.2, NFR-06 so với 3.3.3, 3.6.2, 4.2 | "token làm mới" / "mã làm mới"; "token tạm" / "mã truy cập tạm thời" | 3.6.2 dùng "mã truy cập của người dùng" để chỉ JWT, trùng tên với mã tạm thời của phiên Gemini nên dễ gây nhầm. | Giữ "token", một thuật ngữ quen dùng, và thống nhất ba tên gọi: "token truy cập", "token làm mới", "token tạm thời của phiên giọng nói". |
| B3 | FR-20/21, 2.1 so với 2.3.2 so với 3.3.4, 3.7.2, 4.3 | "đối sánh chính xác / gần đúng", "khớp đủ / gần khớp", "khớp hoàn toàn / gần khớp"; "đối sánh", "ghép đôi", "so khớp" | Nhiều tên gọi cho cùng một chức năng và cùng một mức độ khớp. | Dùng "ghép đôi" cho chức năng và "khớp hoàn toàn / gần khớp" cho mức độ. Giữ "so khớp" chỉ trong cụm "tiêu chí so khớp". |
| B4 | 1.1, 1.4 tr. 11, Mở đầu | "người tìm kiếm", "người tìm bất động sản", "chủ sở hữu", "người có nhà", "chủ nhà" | Không khớp tên tác nhân ở 2.2.1. | Dùng "người tìm nhà" và "người đăng tin". Chỉ dùng "chủ sở hữu" khi nói về quyền sở hữu. |
| B5 | 1.3.4 tr. 9 so với 1.5.2 tr. 13 | "cây quyết định tăng cường độ dốc (gradient boosting decision tree)" / "cây tăng cường độ dốc (gradient boosting)" | LightGBM được giới thiệu hai lần, với hai tên gọi và hai lần trích Ke & nnk. (2017). | Ở 1.5.2 chỉ viết "LightGBM (mục 1.3.4) xử lý trực tiếp cột phân loại và giá trị thiếu…". |
| B6 | 1.3.4 tr. 9; 5.4 tr. 57 | "Chuẩn về AVM của International Association of Assessing Officers (2018)" | Tên tổ chức tiếng Anh dài nằm giữa câu tiếng Việt và lặp lại hai lần. | Lần đầu viết "(International Association of Assessing Officers [IAAO], 2018)", lần sau "(IAAO, 2018)". Bổ sung IAAO vào danh mục viết tắt. |
| B7 | Bảng 5.3 tr. 57 | Tiêu đề cột "Precision", "Recall" | Văn bản dùng "độ chính xác", "độ phủ". | Đổi tiêu đề cột thành "Độ chính xác", "Độ phủ". |
| B8 | 4.8, tr. 52 | "tích hợp và triển khai liên tục CI/CD (Continuous Integration / Continuous Delivery)" | "Delivery" là chuyển giao liên tục. Quy trình này tự triển khai lên AWS nên đúng hơn là "Deployment". | "(Continuous Integration / Continuous Deployment)" |
| B9 | 3.2.2; Bảng 3.2; 3.6.1; 3.8; Bảng 5.6 | "tiêm qua hàm khởi tạo", "hỏi vòng", "backplane", "độ lệch đồng hồ", "khóa bảo vệ dữ liệu", "vùng sẵn sàng", "tin sống", "yêu cầu thua" | Thuật ngữ chưa kèm tiếng Anh ở lần đầu xuất hiện, hoặc là cách nói khẩu ngữ. | Lần đầu viết: "tiêm phụ thuộc (dependency injection)", "hỏi vòng (polling)", "vùng sẵn sàng (Availability Zone)", "độ lệch đồng hồ (clock skew)". Trong Bảng 5.6 sửa thành "luôn có đúng một tin ở trạng thái Chờ duyệt hoặc Đã duyệt; mọi yêu cầu bị chặn nhận 409". |

## C. Văn phong

| # | Vị trí | Câu gốc (trích) | Vấn đề | Đề xuất sửa |
|---|---|---|---|---|
| C1 | Toàn văn | 112 câu dài trên 40 từ, 23 câu dài trên 55 từ. Dài nhất: Đối tượng nghiên cứu (74 từ), Mục tiêu tổng quát (77), Lý do chọn đề tài (72), 1.3.5 (73), 5.9 (65), 3.5 Adapter (62), 3.2.2, 3.3.5, 4.8 (61) | Câu quá dài, khó theo dõi. | Tách mỗi câu thành 2–3 câu. Ví dụ ở C2 và C3. |
| C2 | 1.3.5, tr. 10 (73 từ) | "Trên cơ sở này, sổ tay về chỉ số giá nhà ở của Eurostat … trình bày phương pháp hồi quy với biến giả thời gian: logarit của giá được hồi quy … khi đó hệ số của biến giả phản ánh…" | Một câu chứa ba ý. | "Trên cơ sở này, sổ tay về chỉ số giá nhà ở của Eurostat và các tổ chức quốc tế trình bày phương pháp hồi quy với biến giả thời gian (Eurostat & nnk., 2013). Theo phương pháp này, logarit của giá được hồi quy theo các đặc điểm và các biến giả cho từng kỳ. Hệ số của biến giả phản ánh mức thay đổi giá khi các đặc điểm được giữ cố định." |
| C3 | 5.9, tr. 63 (65 từ) | "Kiểm duyệt có lưu vết, báo vi phạm, công khai tổng chi phí và cảnh báo giá đã được hiện thực … nhưng đề cương hướng tới … trong khi đồ án chưa có…" | Một câu chứa ba vế đối lập. | "Kiểm duyệt có lưu vết, báo vi phạm, công khai tổng chi phí và cảnh báo giá đã được hiện thực bằng quy tắc và quy trình (mục 3.3.6). Tuy nhiên, đề cương hướng tới ứng dụng học máy cho bài toán này. Đồ án chưa có thành phần phát hiện tin bất thường, tin trùng lặp hay chỉ báo tin cậy tổng hợp." |
| C4 | 3.3.5, tr. 35 | "mô hình được phục vụ bởi một dịch vụ học máy tách riêng" | Câu bị động kiểu "được … bởi". | "một dịch vụ học máy tách riêng phục vụ mô hình và cô lập lỗi với phần còn lại của hệ thống" |
| C5 | 3.4.2, tr. 39 | "cả hai đều được hỗ trợ bởi chỉ mục không gian GiST" | Câu bị động kiểu "được … bởi". | "cả hai đều dùng chỉ mục không gian GiST trên cột tọa độ" |
| C6 | 5.8, tr. 63 | "luật sàng lọc có thể bị vượt qua bởi những cách viết mới chưa được dự liệu" | Câu bị động kiểu "bị … bởi". | "những cách viết mới chưa được dự liệu có thể vượt qua luật sàng lọc" |
| C7 | 3.3.5, tr. 35–36 | Đoạn 1: "Thứ hai, khoảng giá được hiệu chỉnh … dự đoán phù hợp chia tách". Đoạn 2: "Khoảng giá được xác định theo phương pháp dự đoán phù hợp chia tách (mục 1.3.4), cho khoảng dự đoán có bảo đảm về độ phủ…" | Đoạn 2 nhắc lại ý của đoạn 1 và định nghĩa đã có ở 1.3.4. | Mở đầu đoạn 2 bằng "Theo phương pháp ở mục 1.3.4, với mỗi nhóm tin cậy, gọi…" và bỏ phần định nghĩa lặp. |
| C8 | Kiến nghị 4, tr. 67 | "Để máy chủ tự tính vòng tròn bao cho mọi truy vấn theo vùng đi lại, nhờ đó luôn tận dụng được chỉ mục không gian." | Câu thiếu vế chính. | "Chuyển việc tính vòng tròn bao sang máy chủ cho mọi truy vấn theo vùng đi lại, nhờ đó truy vấn luôn dùng được chỉ mục không gian." |
| C9 | Bảng 2.3 BR-17, tr. 20; 3.3.4, tr. 34 | "khi lời nhắn chứa liên kết, thông tin liên hệ riêng, nội dung rao vặt, tài khoản chưa xác thực thư điện tử hoặc người dùng công bố quá ba nhu cầu…" | Danh sách trộn đặc điểm của lời nhắn với đặc điểm của tài khoản, khiến câu sai ngữ pháp. | "…khi lời nhắn chứa liên kết, thông tin liên hệ riêng hoặc nội dung rao vặt, khi tài khoản chưa xác thực thư điện tử, hoặc khi người dùng công bố quá ba nhu cầu trong 24 giờ." |
| C10 | 1.3.4, tr. 9–10 | "LightGBM là một hiện thực của họ thuật toán này, sử dụng thuật toán dựa trên biểu đồ tần suất…" | Lặp từ "thuật toán". | "LightGBM hiện thực họ thuật toán này với cách chia nút dựa trên biểu đồ tần suất (histogram), cùng hai kỹ thuật…" |
| C11 | 2.2.1, tr. 16 | "Các dịch vụ tích hợp được xem xét thông qua giao diện trao đổi dữ liệu với hệ thống." | Câu mơ hồ. | "Các dịch vụ bên ngoài chỉ được mô tả qua giao diện trao đổi dữ liệu với hệ thống, không phân tích cấu trúc bên trong." |
| C12 | 4.2, tr. 47 | "Câu quá ngắn không được gửi tới mô hình." | Không nói ngưỡng "quá ngắn" là bao nhiêu. | Nêu ngưỡng thật trong mã: "Câu có ít hơn [CẦN BỔ SUNG: số ký tự] ký tự…" |
| C13 | Bảng 1.2, tr. 12 | "Phụ thuộc mã chạy ở trình duyệt" | Đánh đổi được nêu quá mơ hồ. | Nêu cụ thể hệ quả, ví dụ trang trống khi trình duyệt tắt JavaScript hoặc phải tải mã lần đầu. Chỉ viết điều đúng với hệ thống. |
| C14 | 2.1, tr. 14 | "Tìm kiếm thông minh: Người dùng có thể…" | Sau dấu hai chấm viết hoa, khác với 3.1.3 (viết thường). | Thống nhất viết thường sau dấu hai chấm. |

## D. Hình, bảng và trình bày

| # | Vị trí | Hiện trạng | Vấn đề | Đề xuất |
|---|---|---|---|---|
| D1 | 2.2.3, tr. 18 | Bảng 2.2 xuất hiện ngay sau đoạn dẫn | Đây là bảng duy nhất chưa được dẫn trong văn bản trước khi xuất hiện. | Thêm vào cuối đoạn dẫn: "Bảng 2.2 trình bày 13 yêu cầu phi chức năng cùng tiêu chí đo." |
| D2 | Hình 5.1, tr. 59 | "… toàn quốc (sổ tay 02, lần chạy Colab đã lưu)" | Chú thích chứa tên tệp và chi tiết nội bộ, trái nguyên tắc bỏ tên tệp khỏi thân bài. | "Hình 5.1. Chỉ số giá hedonic và trung vị thô theo tuần trên phạm vi toàn quốc". Nếu cần, chuyển chi tiết về lần chạy sang Phụ lục C. |
| D3 | Bảng 5.7 và một bảng khác | Chỉ hai bảng có dòng "(Nguồn: …)" | Cách ghi nguồn không đồng nhất giữa các bảng. | Hoặc ghi nguồn cho mọi bảng và hình do tác giả lập, hoặc bỏ dòng nguồn ở cả hai bảng này. Làm theo quy định của trường. |
| D4 | 5.10, tr. 64 | Trang 64 chỉ có 4 dòng cuối của tiểu kết, dòng cuối bị giãn chữ ("và  tính  độc  lập…") | Đoạn cuối mang dấu ngắt section nên Word căn đều cả dòng cuối. | Rút gọn câu 59 từ trong 5.10 để tiểu kết nằm gọn ở trang 63, đồng thời bớt một trang thân bài. Hoặc chuyển dấu ngắt section sang một đoạn trống riêng. |
| D5 | Bảng 5.1, tr. 55 | "PostgreSQL + PostGIS" | Ký hiệu "+" trong văn bản. | "PostgreSQL và PostGIS" |

## Kết quả áp dụng (15/12/2026)

Các sửa đổi đã được ghi trực tiếp vào `BaoCao_BigFortune_v4.docx`. Bản trước khi sửa được giữ ở thư mục tạm của phiên.

**Số trang sau khi sửa:** thân bài vẫn 70 trang. Để bù phần chữ tăng thêm, câu về Thủ Đức trong Kết luận đã được bỏ. Câu này đã có ở mục 5.2.

**Đã sửa toàn bộ các mục sau:**
- Nội dung: A1–A12, A14, A15, A18–A20.
- Thuật ngữ: B1–B9.
  - Sửa cả ở Tóm tắt.
  - Thêm IAAO vào danh mục viết tắt.
- Văn phong: C2–C11, C14.
  - Tách thêm các câu dài ở Lý do chọn đề tài, Đối tượng nghiên cứu, 3.2.2, 3.5 và 4.8.
- Hình và bảng: D1, D2, D5.
  - D4: tiểu kết 5.10 đã được rút gọn.

**Bốn điểm cần xác nhận, đã kiểm tra trong mã nguồn hoặc nguồn tham khảo:**
- **A13:** Giao diện đặt tên gợi ý cho bộ lọc đã lưu theo bán kính của vòng tròn bao, không theo số phút đi lại.
  - Câu ở 5.8 được viết lại theo đúng hành vi này.
- **A16:** Nhãn chính chủ / môi giới do người đăng tự khai.
  - Nguồn: chú thích của trường `PosterType` trong mã.
  - Mục 3.3.6 đã ghi rõ điều này.
- **A17:** Tài liệu Isochrone API của Mapbox (Mapbox, n.d.-a) chỉ nêu "Results must be displayed on a Mapbox map using one of the Mapbox libraries or SDKs." Tài liệu không nói rõ việc cấm lưu trữ.
  - Ràng buộc ở 3.1.3 được viết lại theo đúng câu này và có trích dẫn.
  - Trang Product Terms (bản PDF) chưa được đọc.
- **C12:** Ngưỡng là 2 ký tự.
  - Nguồn: ràng buộc độ dài tối thiểu của trường `Message` trong yêu cầu gửi trợ lý AI.

**Chưa sửa:**
- **C1:** Còn khoảng 15 câu dài 55–61 từ, như 1.5.2, 3.3.7 và 5.1. Các câu này vẫn đọc được.
- **D3:** Dòng nguồn của bảng. Cần theo quy định của trường.
- **Hình 3.3** (từ bộ sơ đồ v6) vẫn chứa tên lớp và tên phương thức trong mã. Muốn bỏ thì phải sửa tệp drawio gốc, và việc này cần bạn đồng ý.
- Câu về Mapbox ở 3.3.2, 5.8 và mục Hạn chế vẫn viết "điều khoản của Mapbox".
  - Cách viết này phù hợp với yêu cầu hiển thị nêu trên.
  - Nếu muốn chặt chẽ hơn, có thể đọc thêm Product Terms.

## Lượt sửa thứ hai (15/12/2026)

Thân bài vẫn 70 trang. PDF đi kèm đã được xuất lại.

**Điều khoản Mapbox (đã chốt)**
- Nguồn: Mapbox Product Terms, bản ngày 20/10/2026.
- Mục 1.9, Default Restrictions, quy định khách hàng không được "export, download, cache or store … results from the Service Offerings".
- Như vậy câu "không được lưu vùng đẳng thời" ở bản gốc là đúng.
- Đã thêm mục "Mapbox. (2026). Mapbox product terms (October 20, 2026)" vào Tài liệu tham khảo, và trích dẫn ở 3.1.3 và 3.3.2.

**Thuật ngữ còn sót, đã thống nhất**
- 1.2.1 và 1.2.2: "đối sánh" → "ghép đôi"; "người tìm kiếm" và "chủ sở hữu" → "người tìm nhà" và "người đăng tin".
- Phụ lục A, Bảng A.6 và Bảng A.22: "khớp đủ" → "khớp hoàn toàn".
- Phụ lục B, Hình B.1 và B.2: "token tạm" và "mã làm mới" → "token tạm thời" và "token làm mới".

**Văn phong**
- Bỏ 4 câu bị động "được … bởi" ở mục A.1 và A.5.
- Thay 5 câu mở đầu bằng "Đây là" (2.1, 3.3.2, 3.3.6, 5.6, A.3).
- Thay "đóng vai trò" ở 1.3.3.
- Tách 14 câu dài, ở Tóm tắt, Lý do chọn đề tài, Mục tiêu, 1.3.6, 1.4, 1.5.2, 3.3.5, 3.3.7, 3.8, 4.4, 5.4 và Kiến nghị.

**Vẫn giữ nguyên**
- Mục tiêu 1–3 trong Mở đầu: giữ nguyên văn theo đề cương.
- Bảng liệt kê ở 5.1 và 4.8: dù dài nhưng là danh sách song song.
- Tên lớp trong Phụ lục A.3 và B: phụ lục ghi rõ là truy vết tới mã nguồn.

## Nhận xét tổng quát

Bản v4 đã đúng cấu trúc yêu cầu, lập luận từ khoảng trống đến giải pháp và đánh giá rõ ràng, giới hạn của kết quả được nêu trung thực. Các lỗi nặng nhất là mâu thuẫn nội dung giữa các mục:
- số khoảng trống (A1)
- số nơi dùng chung bộ lọc (A2)
- lời khẳng định về tính sẵn sàng cao (A3, A4)
- công thức thiếu định nghĩa ký hiệu (A6, A7)

Sau đó là thuật ngữ chưa thống nhất (B1–B3) và khoảng 20 câu quá dài cần tách.

## Hình 3.3 (15/12/2026)

- Đã bỏ tên lớp, tên phương thức và đường dẫn API trong Hình 3.3. Thay vào đó là tên chức năng: trang tìm kiếm công khai, lớp giá/m² trên bản đồ, dịch vụ ghép đôi, tác vụ báo tin mới, dựng truy vấn từ bộ lọc đã lưu và bộ lọc hợp nhất.
- Việc sửa được làm trên bản sao `SoDo_BigFortune_VoHoangTuan_v7_ban-in.drawio` (trang 37). Tệp v6 gốc giữ nguyên.
- Ảnh mới được thay vào v4 với cùng kích thước khung, nên thân bài vẫn 70 trang.

## Rà soát tên lớp trong các hình còn lại (15/12/2026)

Đã sửa trong v7 (các trang 17, 19, 20, 38, 39) và thay ảnh trong v4. Thân bài vẫn 70 trang.

- **Hình 2.4:** sáu trạng thái chỉ còn tên tiếng Việt, đã bỏ tên enum.
- **Hình 3.1:** `useGeminiLive` đổi thành "Mô-đun giọng nói"; `NotificationsHub` đổi thành "Kênh thông báo thời gian thực".
- **Hình 3.2:** các tầng được mô tả bằng lời; ghi chú ngoại lệ đã bỏ tên lớp.
- **Hình 4.4:**
  - Bỏ tên tệp mã, tệp mô hình, thư mục `models/`, `ValuationService`, `EstimateAsync` và `HttpClient`.
  - Bỏ tên bộ dữ liệu trên Hugging Face, vì nguồn đã được trích dẫn trong thân bài.
- **Hình 4.7:**
  - Bỏ `ci.yml`, `deploy.yml`, tên tệp kịch bản, tên nhánh, đường dẫn Parameter Store và tên thư mục.
  - Giữ tên công cụ (dotnet, npm, pytest, terraform), vì đó là tên công nghệ.

Giữ nguyên tên lớp ở các sơ đồ UML mức thiết kế: Hình 2.3, 3.4, 3.5, 3.6, 3.7.

## Rà soát tên lớp trong hình phụ lục (15/12/2026)

Đã sửa 8 hình mức phân tích trong v7 (các trang 8, 11, 12, 14, 15, 16, 18, 30) và thay ảnh trong v4. Thân bài vẫn 70 trang.

- **A.6:** ghi chú "ghi sự kiện kiểm duyệt", bỏ tên lớp `ListingModerationEvent`.
- **A.7, A.8:**
  - Lớp thực thể đổi sang tên tiếng Việt: Tài sản, Tin đăng, Ảnh tin, Sự kiện kiểm duyệt, Thông báo, Nhu cầu, Lần mở nhu cầu, Lời mời, Yêu cầu xem nhà.
  - Ghi chú ánh xạ tới lớp thiết kế được thay bằng câu dẫn tới Chương 3 và Hình B.10.
- **A.10, A.11:** trạng thái ghi bằng tiếng Việt; bỏ tên thực thể, tên sự kiện và tên quy tắc trong mã.
- **A.12:** tác vụ được gọi theo chức năng: đóng tin hết hạn, báo tin mới, dọn ảnh, dọn phiên. Bỏ tên trường dữ liệu và tên bảng.
- **A.13:** bỏ tên lớp trong ngoặc ở tiêu đề và tên enum tiếng Anh ở các trạng thái.
- **B.15:**
  - "lưu (thời điểm lưu)".
  - Bỏ tên bảng `SavedListings`.
  - Sửa tham chiếu cũ (Hình 3.8, Bảng 3.2, Bảng C.1–C.4) thành Hình 3.6 và Bảng B.1.

Giữ nguyên tên lớp trong các sơ đồ mức thiết kế: A.14, B.1–B.14, B.17–B.19. Biểu đồ sổ tay C.17, C.21 và C.24 cũng giữ nguyên trạng.

## Rà soát tên lớp trong bảng (15/12/2026)

- Các bảng ở thân bài (Chương 1–5) không có tên lớp.
- Ba bảng phụ lục có tên trong mã và được giữ nguyên theo quyết định của tác giả:
  - **A.22:** truy vết quy tắc nghiệp vụ tới mã nguồn.
  - **B.1:** thiết kế vật lý cơ sở dữ liệu.
  - **B.2:** nhóm điểm cuối API theo bộ điều khiển.

## Chuyển trích dẫn sang IEEE và rà soát lần cuối (15/12/2026)

Trường yêu cầu trích dẫn theo IEEE ([1], [2]) thay cho APA. Yêu cầu này thay cho mục 3 của `quy-dinh-truong.md`.

**Trích dẫn**
- 75 trích dẫn trong thân bài và phụ lục đã chuyển sang [n], đánh số theo thứ tự xuất hiện lần đầu, từ [1] đến [36].
- Trích dẫn kèm vị trí giữ lại vị trí, ví dụ "[3, Điều 4, 6 và 9]".
- Trích dẫn dạng kể tên giữ tên tác giả: "Martin [15]", "Sommerville [36]", "Trần Thị Thanh Thảo [1]", "International Association of Assessing Officers (IAAO) [8]".

**Danh mục tài liệu tham khảo**
- Viết lại theo IEEE thành một danh sách đánh số [1]–[36] theo thứ tự trích dẫn.
- Bỏ hai tiêu đề con "Tài liệu tiếng Việt" và "Tài liệu nước ngoài".
- Tài liệu tiếng Việt dùng "tập, số, tr., [Trực tuyến]. Địa chỉ:"; tài liệu nước ngoài dùng "vol., no., pp., [Online]. Available:".
- Bỏ mục "Khôi, M. (2026)… Luật Đất đai (sửa đổi)" vì thân bài không trích dẫn mục này.
- Bản APA trước khi chuyển được giữ ở `BaoCao_BigFortune_v4_APA.docx`.

**Rà soát lần cuối**
- Kiểm tự động: không còn trích dẫn APA; mọi số [n] đều có trong danh mục; mọi mục trong danh mục đều được trích; thứ tự lần đầu tăng dần.
- Tham chiếu hình, bảng, mục đều có đích; chú thích đánh số liên tục.
- Các số liệu then chốt (381 ca, 35 FR, 13 NFR, 26 BR, 24 UC, bộ 43 câu, 19/20 ca) nhất quán giữa các chương.
- Tách thêm 5 câu dài (3.3.5, tiểu kết Chương 1, 3.3.2, tiểu kết Chương 4, mở đầu Chương 5).
- Còn lại 2 câu trên 55 từ, giữ có chủ ý: mục tiêu chép từ đề cương và chú thích (a)–(c) ở Bảng 1.2.
- Thân bài vẫn 70 trang.
- Người dùng xác nhận (15/12/2026): giữ việc bỏ mục Luật Đất đai (sửa đổi) khỏi danh mục tài liệu tham khảo.

## Thêm tài liệu Terraform (15/12/2026)

- Thêm tài liệu [28]: HashiCorp, "What is Terraform?," Terraform Documentation (developer.hashicorp.com/terraform/intro). Đã kiểm tra trang tải được và đúng tiêu đề.
- Tài liệu cũ về AWS Provider chuyển thành [29]. Các tài liệu sau đó đánh số lại thành [30]–[37] trong cả văn bản và danh mục.
- Trích dẫn Terraform:
  - Bảng công nghệ: "Terraform từ 1.10 [28], [29]".
  - Mục 3.8: "mã Terraform [28]".
  - Mục 4.8: "Terraform [28], [29]".
- `quy-dinh-truong.md`: mục 3, 6, 7, bảng định dạng và bảng đối chiếu đã đổi sang IEEE theo thông báo của trường.
- Thân bài vẫn 70 trang. Danh mục còn 37 tài liệu, tài liệu nào cũng được trích dẫn, thứ tự trích dẫn tăng dần.

## Bỏ chữ "giải pháp" ở Chương 3 và 4 (15/12/2026)

Theo yêu cầu của người dùng, để đúng kiểu báo cáo tốt nghiệp.

**Tên chương và mục đã đổi**

| Trước | Sau |
|---|---|
| Chương 3: Đề xuất giải pháp và thiết kế hệ thống | Chương 3: Thiết kế hệ thống |
| 3.1 Tổng quan giải pháp | 3.1 Tổng quan thiết kế |
| 3.1.1 Định hướng giải pháp | 3.1.1 Định hướng thiết kế |
| 3.1.2 Mô hình giải pháp tổng thể | 3.1.2 Mô hình tổng thể của hệ thống |
| 3.3 Thiết kế các giải pháp trọng tâm | 3.3 Thiết kế các chức năng trọng tâm |
| Chương 4: Hiện thực giải pháp và triển khai | Chương 4: Xây dựng và triển khai hệ thống |
| Bảng 3.1 Khoảng trống và giải pháp đề xuất (cột "Giải pháp đề xuất") | Bảng 3.1 Khoảng trống và hướng xử lý của hệ thống (cột "Hướng xử lý") |
| Bảng 5.7 Tổng hợp kết quả các giải pháp (cột "Giải pháp") | Bảng 5.7 Tổng hợp kết quả các chức năng trọng tâm (cột "Chức năng") |

**Câu chữ trong văn bản**
- Đã đổi "giải pháp" thành "thiết kế", "chức năng (trọng tâm)" hoặc "hướng xử lý" ở các nơi sau:
  - Chương 3 và Chương 4.
  - Bố cục trong Mở đầu.
  - Tiểu kết Chương 2.
  - Các câu ở Chương 5 nhắc tới nội dung Chương 3.
  - Lời dẫn Phụ lục B.
- Giữ một chỗ ở mục 1.2: "các giải pháp hiện có", vì câu này nói về các nền tảng khác.
- Mục lục và danh mục bảng đã cập nhật. Thân bài vẫn 70 trang.
- Mục 1.2: "các giải pháp hiện có" đổi thành "các nền tảng hiện có". Báo cáo không còn chữ "giải pháp".

## Rà soát lần cuối sau các thay đổi (15/12/2026)

**Đạt, không cần sửa**
- Trích dẫn IEEE: 37 tài liệu, 77 chỗ trích; thứ tự lần đầu tăng dần; tài liệu nào cũng được trích.
- Tham chiếu hình, bảng, mục đều có đích; chú thích hình và bảng đánh số liên tục.
- Tiêu đề: không có dấu câu ở cuối, không quá 4 cấp, nhóm con nào cũng có ít nhất 2 mục.
- Định dạng chữ: Times New Roman 13, dãn dòng 1,2, đoạn trên và dưới 6 pt; tên chương cỡ 14, đậm.
- Định dạng bảng và hình: tên bảng và tên hình cỡ 12, đậm; chú thích nguồn cỡ 10, nghiêng; tài liệu tham khảo cỡ 12.
- Lề trái 3,5 cm, lề phải 2 cm.
- Kết luận đối chiếu đủ mục tiêu 1, 2, 3a, 3b và sản phẩm như ở Mở đầu và mục 5.9.
- Báo cáo không còn chữ "giải pháp", "chúng ta", dấu gạch ngang dài hay mở bài sáo rỗng.

**Đã sửa**
- Tóm tắt có 505 từ, vượt mức tối đa 500 từ theo quy định (p08). Đã rút gọn câu khảo sát và bỏ "Bên cạnh đó", còn 495 từ.
- Ba section phụ lục (A.7, B.4–B.8, B.12) có lề trên và dưới 2,75 cm. Đã đổi về 2 cm theo quy định (p09).
- Kết luận: "người có nhà chủ động gửi lời mời" đổi thành "người đăng tin…" cho thống nhất thuật ngữ.

**Giữ có chủ ý**
- Hai câu trên 55 từ: mục tiêu 3 chép từ đề cương và chú thích (a)–(c) ở Bảng 1.2.
- Các mục máy quét báo nhầm:
  - Khoảng trắng quanh ký hiệu toán (công thức nằm trong oMath).
  - "TC" (dùng dạng TC-03).
  - Chữ in hoa trong tiêu đề.
  - Ngày truy cập trong danh mục tài liệu.

Thân bài: 70 trang.

## Hình 2.2: bỏ tác nhân Thành viên (15/12/2026)

Theo yêu cầu, sơ đồ ca sử dụng tổng quát được vẽ lại cho dễ hiểu, không còn tác nhân trung gian Thành viên. Phần vẽ lại nằm ở trang 2 của tệp v7.

**Thay đổi trong sơ đồ**
- Người tìm nhà và Người đăng tin tổng quát hóa trực tiếp từ Khách.
- UC11 (Quản lý hồ sơ cá nhân) và UC12 (Xem thông báo) nối với cả Người tìm nhà và Người đăng tin.
- Dòng chú thích dưới hình đã sửa theo.
- Bản sao lưu trước khi sửa: `v7_truoc_uc.drawio`, đặt trong thư mục tạm.
- Ảnh mới: `docs/bao-cao/hinh/so-do-2-2-v7.png`.

**Thay đổi trong báo cáo**
- Mục 2.2.1:
  - Bỏ gạch đầu dòng "Thành viên (Member)".
  - Người tìm nhà và Người đăng tin nay được mô tả là "người dùng đã đăng nhập".
  - Thêm câu: hai tác nhân này kế thừa mọi ca sử dụng của Khách và cùng dùng hồ sơ cá nhân, thông báo.
- Bảng đặc tả ca sử dụng:
  - Bảng 2.4, A.1, A.2, A.3: "Khách (và mọi thành viên)" thành "Khách, Người tìm nhà, Người đăng tin".
  - Bảng A.8: "Người tìm nhà (mọi thành viên)" thành "Người tìm nhà".
  - Bảng A.9, A.10: "Thành viên" thành "Người tìm nhà, Người đăng tin".
- Mục 3.7: "dùng chung cho mọi thành viên" thành "dùng chung cho Người tìm nhà và Người đăng tin".
- Thân bài vẫn 70 trang.

**Chưa sửa**
- Hình A.1 (trang 3 trong drawio, ca sử dụng Tài khoản) vẫn còn tác nhân Thành viên.
- Hình A.1 (trang 3 drawio v7):
  - Tác nhân Thành viên được thay bằng Người tìm nhà và Người đăng tin. Cả hai cùng nối với Đăng xuất, UC11 và UC12.
  - Tên khung đổi thành "Phân hệ Tài khoản".
  - Tách hai tác nhân SMTP và Google Sign-In bị chồng nhãn.
  - Bản sao lưu: `v7_truoc_a1.drawio`. Ảnh mới: `docs/bao-cao/hinh/pl-a-1-v7.png`.
  - Báo cáo và sơ đồ không còn tác nhân Thành viên.

## Cập nhật toàn bộ hình từ drawio v7 (15/12/2026)

Người dùng đã sửa chú thích và bỏ chữ thừa trong `SoDo_BigFortune_VoHoangTuan_v7_ban-in.drawio`. Bản lưu lúc 14:07 có 52 trang.

- Xuất lại cả 52 trang và thay 47 hình vẽ bằng drawio trong báo cáo: 14 hình thân bài (2.1–2.4, 3.1–3.8, 4.4, 4.7) và 33 hình phụ lục (A.1–A.14, B.1–B.19).
- Ghép trang với hình theo tên trang và nội dung. Mỗi cặp đều được đối chiếu với ảnh cũ: độ khác tối đa 4,7%, đúng với phần chữ đã sửa.
- Giữ chiều rộng khung ảnh như cũ, chiều cao tính theo tỉ lệ ảnh mới.
- Không thay ảnh chụp giao diện (4.1–4.3, 4.5, 4.6, C.1–C.16) và các biểu đồ (5.1, C.17–C.24).
- Năm trang drawio không có hình tương ứng trong báo cáo: Bảng 6.5 và Bảng C.1–C.4. Các bảng này nằm trong Word dưới dạng bảng.
- Thân bài vẫn 70 trang. Đã xem lại trang có Hình 2.2, 3.2, 3.6, 3.7, A.8 và B.14.

## Rà soát lần cuối sau khi cập nhật hình v7 (15/12/2026)

- Kiểm tra tự động đạt:
  - Trích dẫn IEEE: 37 tài liệu, 77 chỗ trích.
  - Tham chiếu hình, bảng đều có chú thích; chú thích đánh số liên tục.
  - Tóm tắt 495 từ; lề đúng quy định ở mọi section.
  - Không còn "giải pháp", "Thành viên", từ cảm tính hay câu bị động "được … bởi".
- Đã sửa: 5 chỗ "báo cáo vi phạm" đổi thành "báo vi phạm", thống nhất với 24 chỗ còn lại.
- Chữ trong hình v7:
  - Không còn "giải pháp" hay tên lớp ngoài các sơ đồ thiết kế.
  - Hình A.6 ghi "chi tiết ở Hình A.4", tham chiếu đúng.
  - Hình A.13: nhãn chuyển trạng thái "thành viên báo" (trang 18 drawio) đã đổi thành "người tìm nhà báo" theo yêu cầu người dùng, khớp Bảng A.8. Đã xuất lại ảnh và thay vào báo cáo.
- Giữ nguyên có chủ ý: dấu "—" trong ô trống của bảng đặc tả; hai câu dài trên 55 từ đã ghi nhận trước.
- Thân bài 70 trang.

## Rà soát in đậm, in nghiêng (15/12/2026)

- Quét mọi đoạn và ô bảng, so định dạng từng đoạn chữ với kiểu đoạn.
- Đã bỏ in đậm ở 3 chỗ vô ý:
  - Mở đầu, gạch đầu dòng Chương 3 và Chương 4: chữ in đậm tràn qua sau dấu hai chấm (phát sinh khi đổi tên chương). Nay chỉ in đậm tên chương.
  - Phụ lục C.2: "lần chạy Colab đã lưu".
- Còn lại đều có chủ ý: bìa, nhãn đầu mục, dòng tiêu đề bảng, tên sách và tạp chí trong tài liệu tham khảo, các kiểu tiêu đề và chú thích. Không có chỗ in nghiêng vô ý.
- Thân bài 70 trang.

## Thay ảnh Hình C.11, C.12 theo giao diện Chỉ số giá mới (16/12/2026)

- Sau khi PR #110 được merge, chụp lại trang `/chi-so-gia` trên máy (độ phân giải gấp đôi, khung 1343 px).
- Hình C.11: đầu trang tới hết khối biểu đồ toàn quốc (tổng quan khu vực, số liệu chính, biểu đồ, điểm đáng chú ý, quy đổi giá).
- Hình C.12: khối "So sánh biến động giá theo khu vực", đủ 20 khu vực.
- Giữ bề rộng 15,5 cm, chiều cao theo tỉ lệ ảnh mới (14,05 cm và 13,81 cm). Chú thích giữ nguyên. Thân bài vẫn 70 trang.

## Rà soát theo quy định trường và xác minh tài liệu tham khảo (16/12/2026)

- Định dạng (khổ, lề, phông, giãn dòng, đề mục, tên bảng/hình, công thức, đánh số trang), Tóm tắt (495/500 từ), danh mục viết tắt (45 mục, đúng thứ tự chữ cái tiếng Việt, đều có dùng) và trích dẫn IEEE (37 tài liệu, trích đủ, đúng thứ tự) đều đạt.
- 37/37 tài liệu tồn tại: 9 tài liệu có DOI hoặc bài hội nghị khớp qua OpenAlex/OpenAIRE; 5 sách khớp Open Library; 23 trang web mở được, tiêu đề khớp. [3] vbpl.vn và [19] omg.org chặn truy cập tự động (403) nhưng văn bản có thật.
- Chưa xác nhận được: số trang 67–101 của [8]; ngày "October 20, 2026" của [30] (trang tải bằng JavaScript).
- Điểm nhỏ còn mở: thứ tự phần đầu khác danh sách của trường; chỉ Bảng 5.7 có dòng "(Nguồn: …)"; [37] thiếu nơi xuất bản; [19], [35] chưa in nghiêng tên tài liệu; "et al." ở [9] đang in nghiêng; [27] đã chuyển sang địa chỉ mới.
- Đã sửa trong v4 (16/12/2026): bỏ in nghiêng "et al." ở [9]; in nghiêng tên tài liệu ở [19] (bỏ ngoặc kép) và "Hugging Face" ở [35]; [27] đổi sang địa chỉ mới, ngày truy cập 16/12/2026; [37] thêm nơi xuất bản "Boston, MA, USA". Thân bài vẫn 70 trang. Bản trước khi sửa lưu ở scratchpad (v4_truoc_tltk.docx/.pdf).
- Sửa quy-dinh-truong.md: ví dụ tên chương là "CĂN GIỮA" (bản scan p10), không phải căn trái.
- Đã sửa trong v4 (16/12/2026), theo bảng định dạng trang 10 của quy định: 45 đoạn chữ cỡ 10 trong Bảng 5.1, 5.3, 5.6, A.22, A.24 nâng lên cỡ 12; mọi ô bảng (tiêu đề cột và cột số ở Bảng 1.2, 5.2–5.5, 5.7) chuyển về căn trái; chú thích (a)–(f) dưới Bảng 1.1 căn trái. Thân bài vẫn 70 trang. Bản trước khi sửa: scratchpad v4_truoc_bang.docx/.pdf.

## Rà soát lần cuối theo quy định (16/12/2026)

- Đạt: bìa phụ không khung; số trang ở chân trang căn giữa, cỡ 13; số La Mã bắt đầu từ phụ bìa (i).
- Còn trống: 8 trang "[SINH VIÊN BỔ SUNG]" (QĐ giao đề tài, BM05, phiếu nhận xét/chấm, biên bản hội đồng, phiếu điểm, phiếu xác nhận điều chỉnh, BM11, xác nhận GVHD); ngày tháng ở Lời cam đoan.
- Bìa chính chưa có khung, trong khi quy định nói phụ bìa "theo mẫu trang bìa nhưng không có khung" (mẫu BM07 không có trong bản scan).
- Viết tắt chưa giải nghĩa ở lần dùng đầu (quy định p08): ECR, HTTP, HTTPS, IP, JSON, OIDC, PCM, RDS, SHA-256, SQL, UTC; AI, API, UML được giải nghĩa muộn hơn lần dùng đầu.
- Đã sửa trong v4 (16/12/2026): thêm giải nghĩa "(tiếng Việt – tiếng Anh)" theo Danh mục từ viết tắt ở lần dùng đầu của AI, API, ECR, HTTP, HTTPS, IP, JSON, OIDC, PCM, RDS, SHA-256, SQL, UML, UTC; bỏ giải nghĩa lặp muộn của AI (mục 1.x) và UML. Thân bài vẫn 70 trang. Bản trước: scratchpad v4_truoc_viettat.docx/.pdf.
- Rà soát câu mơ hồ và câu chỉ thẳng vào mã (16/12/2026): thân bài không còn tên tệp, tên lớp hay đường dẫn mã. Đã viết lại 28 chỗ dùng thuật ngữ cài đặt hoặc mô tả theo mã ở các mục 3.2.1, 3.2.2, 3.3.1, 3.3.3, 3.4.1, 3.4.3, 3.6.1, 3.8, 4.1, 4.6, 4.8, 5.5 và Bảng 5.1, 5.6, 5.7 (thuộc tính đánh dấu trên bộ điều khiển, bộ chặn EF Core, đối tượng yêu cầu, jsonb, uuid, clock skew, Data Protection, advisory lock, cột vector văn bản, STRtree, fill-extrusion, Dockerfile, EXPLAIN, 429/Retry-After, điểm cuối, bộ điều khiển quản trị). Thân bài vẫn 70 trang. Bản trước: scratchpad v4_truoc_vietlai.docx/.pdf. Bảng A.22, B.1, B.2 ở phụ lục giữ tên kỹ thuật theo quyết định trước.

## Bỏ mục "Điều chỉnh phạm vi so với đề cương" (16/12/2026)

- Theo yêu cầu người dùng: xoá tiêu đề mục và 8 đoạn (đoạn dẫn + 7 gạch đầu dòng) ở phần 3 của Mở đầu. Giữ câu "Sản phẩm được xây dựng dưới dạng ứng dụng web…", nay thuộc mục Phạm vi nghiên cứu.
- Bỏ hai chỗ dẫn tới mục đã xoá: câu cuối đoạn đối chiếu đề cương ở mục 5.9 và đoạn "Ba phân hệ … như giải trình ở Mở đầu" ở Kết luận.
- Thân bài còn 69 trang (tổng 149). Bản sao lưu: v4_truoc_bo_dieuchinh.*

## Rà soát lần cuối sau khi bỏ mục điều chỉnh phạm vi (16/12/2026)

- Đạt: trích dẫn [1]–[37] đúng thứ tự xuất hiện, đều được trích; 35 chú thích hình/bảng không trùng, đều được dẫn; mọi "mục x.y" trỏ tới mục có thật; không còn tên tệp mã, gạch dài, "chúng ta", "được … bởi", từ cảm tính; thân bài 69 trang.
- Còn lại:
  1. Đoạn trống thừa giữa hai đoạn "Ý nghĩa khoa học" (Mở đầu, trang 3).
  2. Mục 3.8: "chỉ một bản sao thực hiện việc cập nhật lược đồ" → "chỉ một bản sao cập nhật lược đồ".
  3. Câu "Sản phẩm được xây dựng dưới dạng ứng dụng web…" lặp ý với đoạn "Nội dung." ngay trên.
  4. Lưu ý: Mục tiêu tổng quát (theo đề cương) có "giao dịch", phạm vi chỉ tới bước kết nối; sau khi bỏ mục điều chỉnh chỉ còn câu "Nền tảng hỗ trợ đến bước kết nối giữa hai bên" giải thích.
- Báo giả của công cụ (không phải lỗi): câu bắt đầu "Hình 3.1 trình bày…" bị nhận nhầm là tên hình; "Đ" xếp sau "D" là đúng thứ tự chữ cái tiếng Việt; khoảng trắng quanh công thức toán.
- Đã sửa cả 3 lỗi nhỏ (16/12/2026): bỏ đoạn trống ở "Ý nghĩa khoa học"; mục 3.8 "chỉ một bản sao cập nhật lược đồ"; gộp câu "không bao gồm ứng dụng di động" vào đoạn "Nội dung." và bỏ câu lặp. Thân bài vẫn 69 trang. Bản sao lưu: v4_truoc_sua3.*

## Rà soát lần cuối sau khi sửa 3 lỗi nhỏ (16/12/2026)

- Đạt: trích dẫn [1]–[37] đúng thứ tự; 35 chú thích hình/bảng không trùng, không dẫn hụt; tham chiếu mục đúng; không còn đoạn trống thừa, tên tệp mã, gạch dài, câu "được … bởi", "thực hiện việc"; PDF 149 trang, không lỗi tham chiếu trường; thân bài 69 trang.
- Hai cụm lặp chữ đọc hơi vấp (chưa sửa): "quy trình trình bày ở mục 3.8 và 4.8" (Phạm vi nghiên cứu) và "đề nghị người dùng dùng bộ lọc thông thường" (mục 3.4, NFR-09).
- Đã sửa hai cụm lặp chữ (16/12/2026): "quy trình được trình bày ở mục 3.8 và 4.8"; "đề nghị người dùng sử dụng bộ lọc thông thường". Thân bài 69 trang. Bản sao lưu: v4_truoc_sua2.*

## Sửa theo nhận xét của giảng viên (17/12/2026)

- Kẻ đủ viền cho cả 43 bảng: viền ngoài và đường kẻ trong cả ngang lẫn dọc.
- Chuyển mục 1.5 "Công nghệ sử dụng và cơ sở lựa chọn" sang Chương 3, thành mục 3.2 "Lựa chọn công nghệ", đặt sau phần nguyên tắc và ràng buộc thiết kế. Bảng 3.2 có thêm cột "Yêu cầu đáp ứng" ghi mã FR, NFR, BR. Các mục 3.2–3.9 cũ thành 3.3–3.10; mọi tham chiếu đã được đổi theo.
- Bỏ Chương 5 "Kiểm thử và đánh giá", thay bằng mục 4.9 ngắn: 4.9.1 Kiểm thử, 4.9.2 Đánh giá các chức năng trọng tâm (Bảng 4.1), 4.9.3 Giới hạn và mức độ hoàn thành mục tiêu. Đã xoá các bảng 5.1–5.6 và Hình 5.1; bỏ PPE10/PPE20 và RMSLE khỏi Danh mục từ viết tắt.
- "Kết luận và kiến nghị" thành Chương 5 (5.1 Kết luận, 5.2 Hạn chế, 5.3 Kiến nghị và hướng phát triển). Đã sửa phần Bố cục, Phương pháp và mọi tham chiếu "Chương 5", "mục 5.x".
- Đánh số lại trích dẫn IEEE theo thứ tự xuất hiện: [30] Mapbox thành [21], [21]–[29] thành [22]–[30].
- Thân bài còn 61 trang, tổng 141 trang.
- Bỏ tài liệu [3] (Luật Kinh doanh bất động sản 2023) theo góp ý của giảng viên. Cách trích "[3, Điều 4, 6 và 9]" gộp ba điều luật vào một chỗ. Điều 6 chỉ buộc doanh nghiệp công khai giấy tờ pháp lý, không nói về giá hay chi phí, nên không đỡ được ý của đoạn. Đoạn "Thông tin về giá và chi phí thiếu minh bạch" (mục 1.1) giờ dựa trên khảo sát ở mục 1.2.2 và tài liệu [1]. Tài liệu [4]–[37] được đánh số lại thành [3]–[36].
- Bỏ viền dưới đậm (1,5 pt) ở hàng tiêu đề của mọi bảng (97 ô). Đưa mọi cạnh của 37 bảng về cùng nét mảnh 0,5 pt, như bảng lưới thông thường.

## Rà soát sau tái cấu trúc (17/12/2026)

- Đạt: 36 tài liệu được trích đủ, đúng thứ tự xuất hiện; mọi tham chiếu "mục x.y", "Bảng", "Hình" đều trỏ tới đề mục và chú thích có thật; PDF không có lỗi trường; thân bài 61 trang.
- Đã sửa: Danh mục từ viết tắt "p50 / p95" thành "p95" (p50 không còn dùng sau khi rút gọn đánh giá). Gộp hai câu trùng ý ở 1.5 Tiểu kết.

## Viết lại Mở đầu và đổi tên đề mục (17/12/2026)

- Mở đầu: đánh số đề mục con (2.1, 2.2, 3.1, 3.2, 5.1, 5.2), đổi "Mục tiêu nghiên cứu" thành "Mục tiêu của đề tài", "Đối tượng và phạm vi nghiên cứu" thành "Đối tượng và phạm vi", "Bố cục của đồ án" thành "Bố cục của báo cáo". Viết lại mục tiêu tổng quát, mục tiêu cụ thể (giữ ba nhóm mục tiêu 1, 2, 3a, 3b của đề cương để khớp mục 4.9.3 và 5.1), đối tượng, phương pháp và ý nghĩa khoa học theo văn phong báo cáo kỹ thuật phần mềm.
- 1.3.2 đổi thành "Tìm kiếm không gian theo thời gian di chuyển (Isochrone)"; viết lại đoạn đầu để nối lý thuyết với bài toán tìm nhà; bỏ thuật ngữ "vùng đẳng thời" (1.3.2, 1.4, 1.5), thống nhất dùng "vùng đi lại".
- 2.3 đổi thành "Mô hình hóa và đặc tả ca sử dụng"; dòng Chương 2 ở Bố cục đổi theo.
- 4.5 đổi thành "Xây dựng chỉ số giá rao bán bất động sản theo phương pháp Hedonic".
- Phụ lục C đổi thành "Hình ảnh giao diện và kết quả thực nghiệm".
- PDF: 0 lỗi trường, thân bài 61 trang, tổng 141 trang.
- Đổi tên Phụ lục A thành "Tài liệu phân tích yêu cầu chi tiết", Phụ lục B thành "Tài liệu thiết kế hệ thống chi tiết" cho đồng bộ với Phụ lục C.

## Rà soát lần cuối sau khi viết lại Mở đầu (17/12/2026)

- Trích dẫn: 36 tài liệu, thứ tự IEEE đúng. Tham chiếu mục, bảng, hình: không hỏng. PDF: 0 lỗi trường.
- Sửa: giải nghĩa AWS (Amazon Web Services) ở mục Phạm vi, 3D ở Lý do chọn đề tài, MdAPE ở ô đầu tiên dùng tới trong Bảng 4.1 (đoạn sau bảng chỉ còn viết tắt).
- Sửa: tách câu dài ở gạch đầu dòng "Kiểm thử và thực nghiệm" (Phương pháp thực hiện).

## Sửa lại Mở đầu: bỏ đề mục đánh số (17/12/2026)

- Nhận xét yêu cầu Mở đầu không chia thành đề mục đánh số. Đã bỏ toàn bộ 17 đề mục và gạch đầu dòng phương pháp trong Mở đầu, viết thành văn xuôi liền mạch theo trình tự: lý do chọn đề tài, mục tiêu tổng quát và ba nhóm mục tiêu cụ thể (giữ danh sách 1, 2, 3 để khớp mục 4.9.3 và 5.1), đối tượng, phạm vi (nội dung, không gian, thời gian), phương pháp, ý nghĩa khoa học và thực tiễn, bố cục.
- Mục lục chỉ còn một dòng "Mở đầu". Sửa lỗi in đậm cả dòng ở gạch đầu dòng Chương 2 và Chương 5 của phần bố cục.
- PDF: 0 lỗi trường, thân bài 60 trang, tổng 140 trang.

## Rà soát lần cuối sau khi bỏ đề mục ở Mở đầu (17/12/2026)

- Trích dẫn 36/36, đúng thứ tự IEEE. Tham chiếu mục, bảng, hình: không hỏng. Không còn tên cũ (vùng đẳng thời, Bổ sung hiện thực, Chỉ số giá hedonic ở 4.5).
- Viết tắt: đều giải nghĩa ở lần dùng đầu (SOLID có các nguyên lý viết bằng lời ngay trước). Viền bảng đều 0,5 pt. Không có đoạn in đậm cả đoạn ngoài trang bìa.
- PDF: 140 trang, 0 lỗi trường, không có trang trống, không có đề mục hay tên bảng nằm cuối trang. Không cần sửa thêm.
- Bố cục báo cáo (cuối Mở đầu): bỏ 5 gạch đầu dòng, viết thành một đoạn văn nối các chương theo mạch yêu cầu → thiết kế → hiện thực → kết luận. Thân bài vẫn 60 trang.

## Dùng phần trang còn trống của thân bài (17/12/2026)

- **Bỏ gạch đầu dòng:** 3.1.3 (năm nguyên tắc), 5.1 (đối chiếu mục tiêu) và 5.3 (năm hướng phát triển) chuyển sang đoạn văn liền mạch.
- **Đặc tả ca sử dụng lên thân bài:** bảng UC02, nhóm UC07/UC17/UC09 và UC20 chuyển từ Phụ lục A lên mục 2.3.2 thành Bảng 2.5–2.7; Phụ lục A đánh số lại A.1–A.22.
- **Minh chứng ở Chương 4:** chuyển 4 ảnh từ Phụ lục C vào thân bài, mỗi ảnh có đoạn dẫn: tổng chi phí cố định (Hình 4.2, mục 4.1), KiGi (Hình 4.4, mục 4.2), trang chỉ số giá (Hình 4.9, mục 4.5), hàng đợi kiểm duyệt (Hình 4.11, mục 4.7).
- **Ảnh mới cho mục 4.3 (Hình 4.5):** phía người đăng tin xem nhu cầu ẩn danh phù hợp và nút Mời xem nhà. Chụp trên máy cục bộ với tài khoản chủ nhà demo, khổ 1440×900.
- **Đánh số lại:** Hình 4.x (4.1–4.12) và Phụ lục C (C.1–C.20), kèm mọi chỗ dẫn chiếu.
- **Kết quả kiểm tra:** thân bài 67 trang (trần 70), tổng 144 trang, không lỗi trường, 36/36 trích dẫn đúng thứ tự, không tham chiếu hỏng.
- Rà soát lần cuối sau đợt này: tách 3 câu dài trong các đoạn mới viết (mục 4.1, 4.3, 4.5). Các cảnh báo còn lại đều là báo nhầm đã biết. Thân bài vẫn 67 trang, không lỗi trường.
- 18/12/2026: đổi tên "3.2.1. Công nghệ theo yêu cầu" thành "3.2.1. Cơ sở lựa chọn công nghệ"; "Bảng 3.2. Công nghệ sử dụng và yêu cầu đáp ứng" thành "Bảng 3.2. Công nghệ của các thành phần hệ thống" (người dùng chọn).

## Nhận xét của giảng viên về tên đề mục và thuật ngữ (18/12/2026)

- **Đổi tên 56 đề mục** theo bảng đề xuất (Chương 1–5, Phụ lục A–C), gồm cả tên Chương 2 → "PHÂN TÍCH YÊU CẦU HỆ THỐNG".
- **Mở đầu:** người dùng chọn giữ dạng văn xuôi, không thêm 6 đề mục như giảng viên gợi ý.
- **Thống nhất thuật ngữ:**
  - bộ lọc hợp nhất → bộ lọc dùng chung;
  - chức năng/quy tắc/nhóm ca trọng tâm → chính;
  - định giá tham khảo → ước tính giá bán tham khảo (cả tên UC03);
  - lớp/mô hình lĩnh vực → miền nghiệp vụ;
  - mã hạ tầng → hạ tầng dưới dạng mã (Infrastructure as Code);
  - khoảng trống → hạn chế;
  - tìm kiếm theo khả năng tiếp cận → tìm kiếm theo thời gian di chuyển.
- **Bảng 4.1:** tên chức năng đổi cho khớp các mục ở Chương 4.
- **Mục 10 của giảng viên:**
  - Tóm tắt: "Tổng quan, đồ án" → "Nhìn chung, đồ án".
  - Mở đầu Chương 1: bỏ câu nhắc cơ sở lựa chọn công nghệ.
  - Đoạn dẫn Phụ lục C: bỏ câu nhắc hướng dẫn cài đặt.
  - **Lỗi thật:** chú thích Phụ lục C còn giữ số cũ vì số hình bị tách thành nhiều đoạn chữ trong Word. Đã đánh số lại C.1–C.20 và khớp mọi đoạn dẫn.
- **Drawio v7 (sửa thẳng theo yêu cầu):** trang 2, 4 ("Định giá tham khảo" → "Ước tính giá bán tham khảo") và trang 35 ("Bộ lọc hợp nhất" → "Bộ lọc dùng chung"). Đã xuất lại và thay vào Hình 2.2, Hình 3.3 và Hình A.2. Bản trước khi sửa lưu ở scratchpad `v7_truoc_sua_thuatngu.drawio`.
- **Kết quả kiểm tra:** thân bài 67 trang, tổng 144, không lỗi trường, 36/36 trích dẫn đúng thứ tự.
- Rà soát lần cuối (18/12/2026): thống nhất "định giá" → "ước tính giá"/"ước tính giá bán" ở 38 chỗ (mô hình, dịch vụ, trang, chức năng) cho khớp tên mục mới. Giữ "định giá" ở phần lý thuyết (định giá tự động, AVM, đề mục 1.3.4), tiêu chí khảo sát và tên tài liệu tham khảo. Hình B.16 đổi tên thành "Sơ đồ điều hướng của ứng dụng web" cho khớp mục B.4. Thân bài 67 trang, không lỗi trường, trích dẫn và tham chiếu đều đúng.

## Tái cấu trúc Chương 2 và Chương 3 theo nhận xét giảng viên (18/12/2026)

Thực hiện đúng đề xuất trong `tai-cau-truc-c2-c3.md` (đã được duyệt).

- **Tên chương:** "CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG", "CHƯƠNG 3: THIẾT KẾ KIẾN TRÚC HỆ THỐNG".
- **Chương 2:** gộp lớp miền và trạng thái tin thành 2.4; chuyển thiết kế chức năng (2.5.1–2.5.8), thiết kế hướng đối tượng (2.6), cơ sở dữ liệu (2.7), giao diện (2.8) từ Chương 3 sang.
- **Chương 3:** 3.1 mục tiêu, nguyên tắc, ràng buộc; 3.2 công nghệ; 3.3 kiến trúc tổng thể; 3.4 máy chủ API (3.4.1–3.4.3); 3.5 tích hợp AI, bản đồ, học máy; 3.6 thời gian thực và tác vụ nền; 3.7 truy cập và lưu trữ dữ liệu; 3.8 bảo mật; 3.9 triển khai; 3.10 mở rộng, đánh đổi, giới hạn; 3.11 tiểu kết.
- **Tách đoạn theo góc nhìn:** thời gian chờ Groq, token KiGi, ngắt mạch học máy chuyển sang 3.5; SOLID, Repository/Unit of Work, Bộ chuyển đổi chuyển sang 3.4.3; năm nguyên tắc cũ chia thành hai nguyên tắc chức năng (2.5.1) và ba nguyên tắc kiến trúc (3.1).
- **Mục mới 3.5, 3.6, 3.7, 3.10** chỉ gom nội dung đã có trong báo cáo (Bảng quyết định kiến trúc, mục triển khai cũ, mục chức năng cũ); không thêm số liệu, chức năng hay kết quả mới.
- **Đánh số lại:** Hình 3.3–3.7 → 2.5–2.9, Hình 3.8 → 3.3; Bảng 3.1 → 2.8, Bảng 3.2 → 3.1, Bảng 3.3 → 3.2; công thức (3.1) → (2.1). Đã sửa toàn bộ tham chiếu chéo trong Mở đầu, Chương 1, 4, Phụ lục B.
- **Tài liệu tham khảo:** đánh số lại theo thứ tự trích mới (đổi số các mục cũ 21–30). Nội dung danh mục không đổi.
- **Sửa kèm:** Bảng 2.8 (cũ 3.1) đổi "Khoảng trống" thành "Hạn chế"; giải nghĩa SQL chuyển về lần dùng đầu ở 2.5.2; Hình 2.9 (ERD) đặt sau đoạn giải thích chuẩn hóa để bớt khoảng trống.
- **Kết quả kiểm tra:** thân bài 70 trang (đúng trần), tổng 147; không lỗi trường; 36/36 trích dẫn đúng thứ tự; mọi tham chiếu mục trỏ đúng đề mục. Bản trước khi tái cấu trúc lưu ở scratchpad `truoc_c23.docx`.
- Rà soát sau tái cấu trúc (18/12/2026): 3.5 sửa câu viện dẫn "hai nguyên tắc ở mục 3.1" thành "nguyên tắc cô lập lỗi ở mục 3.1 và NFR-06" (3.1 không có nguyên tắc về khóa bí mật); 2.5.6 đổi "[11], [10]" thành "[10], [11]"; 3.10 bỏ ý lặp về khóa mã hóa (đã có ở 3.6, 3.7, 3.9); tách câu dài ở 3.1. Thân bài 70 trang, không lỗi trường, trích dẫn và tham chiếu đúng.
- Mục lục (18/12/2026): dòng mục lục cấp 2 dài (1.1, 3.10) bị tràn xuống dòng và dòng tràn thụt bằng số mục. Đã đặt thụt treo cho kiểu toc 2 (dòng đầu 283, dòng tràn 850 twip) và toc 3 (dòng đầu 567, dòng tràn 1304 twip), nên dòng tràn thẳng hàng với chữ sau số mục. Vị trí dòng đầu và số trang không đổi; thân bài 70 trang.
- Rà soát toàn bộ (19/12/2026): tách 22 câu dài nhất (từ 50 từ trở lên) ở Mở đầu, 1.3.3, tiểu kết Chương 1–4, 2.3.2, 2.5.5, 2.7.3, 3.1, 3.4.2, 3.4.3, 3.6, 3.9, 4.8, 5.3; không đổi nội dung, giữ nhãn mục tiêu (a), (b). Sửa 2 dấu chấm phẩy (chú thích Bảng khảo sát, đoạn Hình 4.5). Thu nhỏ Hình 2.7 còn 88% (13,6 × 15,0 cm) để hình lên cùng trang với đoạn dẫn, bỏ khoảng trống gần nửa trang. Các khoảng trống còn lại trước Hình 2.5, 2.9, 3.3 do hình lớn, chưa xử lý. Không lỗi trường, 36/36 trích dẫn đúng thứ tự, thân bài 70 trang. Bản trước khi đổi hình: scratchpad truoc_h27.docx.
- Rà soát lập kế hoạch (19/12/2026): sửa cột "Mục" của Bảng 4.1 còn số mục cũ 3.4.1–3.4.7 thành 2.5.2–2.5.8 (sót từ đợt tái cấu trúc). Kế hoạch hoàn thiện ghi ở `ke-hoach-hoan-thien.md`.
- Thực hiện kế hoạch hoàn thiện (19/12/2026):
  - Tóm tắt viết lại còn 491 từ (trước 502), thay câu chung chung bằng số liệu đã có: MdAPE 17,44% so với 26,83%; 79% lên 91% trên bộ 43 câu; 381/381 ca tự động, 19/20 ca chức năng; bỏ "Nhìn chung".
  - Bỏ "SHA-256" khỏi danh mục từ viết tắt (không dùng trong thân bài).
  - 4.9.3 đổi tên "Giới hạn của đánh giá"; đoạn đối chiếu mục tiêu (trùng 5.1) thay bằng một câu dẫn sang 5.1. Sửa câu dẫn ở 5.1 và Mở đầu cho khớp.
  - Mục 1.4 đổi tên "HƯỚNG TIẾP CẬN CỦA ĐỒ ÁN"; câu dẫn đầu Chương 1 bỏ "giải pháp đề xuất".
  - Tách thêm khoảng 50 câu dài (từ 42 âm tiết), sửa 2 câu lỗi ngữ pháp sau khi tách. Còn 8 câu từ 42 âm tiết (đều là câu liệt kê), không còn câu từ 50 âm tiết.
  - Rút gọn Mở đầu (bỏ câu "Cách triển khai này tạo cơ sở…", gọn câu Chương 3 trong bố cục) để thân bài về lại 70 trang.
  - Kiểm tra: không lỗi trường, 36/36 trích dẫn đúng thứ tự, tham chiếu hợp lệ. Bản trước: scratchpad truoc_hoanthien.docx.
- Rà soát lần cuối (19/12/2026): không phát hiện lỗi mới, không sửa gì. Không lỗi trường; 36/36 trích dẫn đúng thứ tự; tham chiếu hợp lệ; Tóm tắt 491 từ; danh mục viết tắt khớp thân bài; mục lục đã cập nhật tên 1.4 và 4.9.3; không còn câu từ 50 âm tiết; thân bài 70 trang, tổng 147 trang.
- Thuật ngữ theo góp ý giảng viên (19/12/2026): "miền nghiệp vụ" đổi thành "mô hình hóa nghiệp vụ" / "mô hình lớp nghiệp vụ" ở 11 chỗ: đề mục 2.4, 2.4.1, A.7; chú thích Hình 2.3, A.14; Mở đầu, 1.3.6 (thêm "(domain model)" ở lần xuất hiện đầu), mở đầu và tiểu kết Chương 2, đoạn đầu 2.4.1, đoạn dẫn Hình A.14. Giữ "tầng miền" (domain layer) ở phần kiến trúc vì là khái niệm khác. Chữ trong ảnh drawio không có cụm này nên không phải xuất lại hình. Thân bài 70 trang. Bản trước: scratchpad truoc_mienv.docx.
- Sửa lỗi chú thích Hình 2.3 (19/12/2026, người dùng phát hiện): lần đổi thuật ngữ trước làm mất trường đánh số SEQ trong chú thích, nên Word hiện "Sơ đồ lớp nghiệp vụ:3". Đã khôi phục đoạn chú thích từ bản trước (giữ trường SEQ) và chỉ bỏ chữ "miền". Danh mục hình 2.1–2.9 đúng thứ tự; cả 36 chú thích thân bài đều còn trường SEQ.
- Bỏ văn phong tài liệu kỹ thuật (19/12/2026, theo yêu cầu người dùng): viết lại 17 chỗ. C.2 bỏ đường dẫn, tên notebook, "lần chạy Colab", tên tệp báo cáo mô hình; chú thích C.13–C.20 bỏ "(sổ tay 01/02)"; C.14 "lần chạy" → "quá trình huấn luyện"; 4.8 bỏ "nhánh", "mã commit", "chạy lại với nhãn"; 4.9.1 bỏ "lần chạy"; 4.4, 5.2, 5.3 "tệp" của bộ dữ liệu → "phần"; lời dẫn Phụ lục B, A.3, B.2 (ProblemDetails), B.11 (thêm tên tiếng Việt cho lớp). Giữ Bảng A.19, B.1, B.2 theo quyết định trước. Thân bài 70 trang. Bản trước: scratchpad truoc_vanphong.docx.
- Ghi chú (19/12/2026): Tóm tắt và Mở đầu trong tệp hiện tại là bản được sửa trực tiếp trong Word sau lượt hoàn thiện (không phải bản 491 từ đã ghi ở trên). Tóm tắt hiện dài 564 từ, vượt mức 500. Đã thêm "(Amazon Web Services)" sau "AWS" ở Tóm tắt.
- Rút gọn Tóm tắt (19/12/2026): từ 564 còn 483 từ, giữ nguyên ý và các khẳng định của bản người dùng sửa trong Word; gộp câu, bỏ chữ thừa và cụm "Nhìn chung". Bản trước: scratchpad truoc_tomtat.docx.
- Rà soát lần cuối sau khi người dùng sửa Mở đầu và 1.3.6 trong Word (19/12/2026): sửa 15 chỗ trong hai phần này. Giải nghĩa viết tắt ở lần đầu trong thân bài (GIS, AI, UML, AWS, 3D) và bỏ giải nghĩa lặp UML ở 1.3.6; tách 7 câu từ 50 âm tiết; bỏ "góp phần" (3 chỗ), "một cách"; "giải pháp kỹ thuật" → "kỹ thuật". Kiểm tra tự động đạt, thân bài 70 trang. Bản trước: scratchpad truoc_modau2.docx.
- Rà soát Phụ lục A và B (19/12/2026): viết lại 37 đoạn dẫn và ô bảng theo văn phong báo cáo (bỏ «include» trần, "gom", "chạm tới", "sống lâu", "nói chuyện trực tiếp", câu kiểu ghi chú); thống nhất thuật ngữ với thân bài: "tin đang sống" → "tin đang hoạt động", "chủ tin"/"chủ tòa"/"chủ nhà" → "người đăng tin", "người hỏi" → "người gửi yêu cầu", "người tìm" → "người tìm nhà", "vai" → "vai trò", "kiểm" → "kiểm tra", "tỉ lệ" → "tỷ lệ"; sửa lỗi "bất động rao bán"; tách 5 câu dài. Định danh trong đoạn văn B.4–B.12 được giữ kèm tên tiếng Việt. Định dạng: bỏ thuộc tính phông Consolas (eastAsia) ở 100 đoạn chữ, bỏ cỡ 11 pt ở 10 định danh trong đoạn văn, bỏ 18 ký tự U+200B ngoài bảng; giữ U+200B trong bảng để ngắt dòng. Giữ nguyên quy tắc nghiệp vụ, cột "Nơi hiện thực", Bảng B.1, B.2. Số hiệu hình A.1–A.14, B.1–B.19, bảng A.1–A.22, B.1–B.2 liên tục, đều được dẫn trước. Còn tồn: chữ trong ảnh sơ đồ A.9, A.11, B.3, B.5, B.6 vẫn có "đang sống", "chủ tin", "chủ nhà", "người hỏi". Bản trước: scratchpad truoc_plab.docx.
- Sửa chữ trong sơ đồ (19/12/2026): drawio v7 trang 13 (Hình A.9: "tin đang sống" → "tin chưa đóng"/"tin đang hoạt động"), 15 (A.11: "chủ tin" → "người đăng tin"), 41 (B.5: "chủ tin", "người hỏi" → "người đăng tin", "người gửi yêu cầu"), 42 (B.6: "chủ tin" → "người đăng tin"). Giữ nguyên các chuỗi trong «» vì là chữ thật trên giao diện và thông báo của hệ thống (Hình B.3 "Mở cho chủ nhà mời", "Đang mở cho chủ nhà"; B.5 "Có người hỏi thuê", "Chủ nhà đã ghi nhận…"). Xuất lại 4 ảnh cùng kích thước, thay vào v4. Bản trước: scratchpad v7_truoc_thuatngu.drawio, truoc_anh_tn.docx.
- Rà soát theo Quy định (19/12/2026): khổ A4 đứng, lề 3,5/2/2/2 cm ở cả 11 phần; Times New Roman 13, căn đều, giãn dòng 1,2, cách đoạn 6/6 pt; tên chương 14 in hoa đậm giữa; mục cấp 1 in hoa đậm, cấp 2 đậm, cấp 3 nghiêng; không đề mục nào có dấu câu cuối, không nhóm nào chỉ có một tiểu mục; tên bảng/hình 12 đậm, không dấu cuối, đánh số liên tục theo chương; chữ trong bảng 12, hàng tiêu đề đậm; chú thích nguồn 10 nghiêng; công thức thụt 2 cm, số (2.1); TLTK 12, 36/36 theo thứ tự IEEE; Tóm tắt 483 từ; thân bài 70 trang. Lỗi tìm thấy và đã sửa: phần Mở đầu không bắt đầu lại số trang (trang Mở đầu ghi 20, TLTK kết thúc ở 89); đã đặt phần này đánh số Ả Rập từ 1, nay Mở đầu = 1, TLTK kết thúc ở trang 70, phụ lục không đánh số. Còn chờ quyết định: thứ tự Danh mục từ viết tắt (quy định đặt sau Danh mục hình, ngay trước Mở đầu). Bản trước: scratchpad truoc_sotrang.docx.
- Người dùng chọn chuyển theo quy định (19/12/2026): Danh mục từ viết tắt dời xuống sau Danh mục hình, ngay trước Mở đầu (trang xviii–xix). Thứ tự phần đầu: Tóm tắt, Mục lục, Danh mục bảng, Danh mục hình, Danh mục từ viết tắt. Số La Mã kết thúc ở cuối Danh mục từ viết tắt, Mở đầu = 1, thân bài 70 trang. Bản trước: scratchpad truoc_vt.docx.
- Rà soát lần cuối toàn báo cáo (19/12/2026): sót thuật ngữ ở thân bài và Bảng 2.6, 2.7 đã sửa 22 chỗ: "người tìm" → "người tìm nhà", "người đăng" → "người đăng tin", "chủ tin" → "người đăng tin", "kiểm" → "kiểm tra", "gom tin" → "nhóm tin", "báo người…" → "thông báo cho người…", viết thường "người tìm nhà và người đăng tin" ở 3.x. Giữ U+200B trong URL của Tài liệu tham khảo để ngắt dòng. 35 câu trên 40 từ, phần lớn trong Mở đầu do người dùng viết, chưa tách. Kiểm tra: 36/36 trích dẫn đúng thứ tự, không tham chiếu hỏng, không lỗi trường, thân bài 70 trang. Bản trước: scratchpad truoc_cuoi.docx.
- Người dùng chọn giữ nguyên các câu trên 40 từ (19/12/2026), không tách.
- Căn chỉnh khung viền (19/12/2026): khung trang bìa trước đây sát chữ (cách 1 pt trên/dưới, 4 pt trái/phải), nay cách đều 12 pt cả bốn phía. Bỏ khung ở trang phụ bìa theo quy định ("Trang phụ bìa: theo mẫu trang bìa nhưng không có khung", p07). Xuất lại PDF (tệp PDF đã bị xóa trước đó). Bản trước: scratchpad truoc_khung.docx.
- Người dùng yêu cầu thêm khung cho trang phụ bìa (19/12/2026): chép đúng khung của trang bìa (viền đôi, cách chữ 12 pt). Bật tùy chọn tài liệu "khung không bao đầu trang/chân trang" để khung phụ bìa không bao số trang "i"; hai khung nay trùng kích thước. Lưu ý: khác với dòng quy định "phụ bìa không có khung" (p07), đây là quyết định của người dùng. Bản trước: scratchpad truoc_khung2.docx.
- Rà soát trước khi in (19/12/2026): đạt quy định về khổ giấy, lề, phông, đề mục, chú thích, đánh số trang (bìa không số; i–xix đến hết Danh mục từ viết tắt; 1–70 từ Mở đầu đến hết TLTK; phụ lục không số), 36/36 trích dẫn, Tóm tắt 483 từ; không có theo dõi thay đổi, ghi chú, chữ ẩn, chữ màu, trang trắng hay lỗi trường. Còn 8 trang giấy tờ hành chính chỉ có dòng giữ chỗ tô vàng "[SINH VIÊN BỔ SUNG: …]" (quyết định giao đề tài, BM05, phiếu nhận xét/chấm, biên bản hội đồng, phiếu điểm, phiếu điều chỉnh, BM11, xác nhận GVHD). 11 ảnh có độ phân giải in 96–142 dpi (Hình 4.1–4.3, 4.6, 4.8, C.12, C.14–C.18): vẫn đọc được, có thể hơi mờ.
- Người dùng chọn xóa dòng giữ chỗ (19/12/2026): bỏ 8 dòng "[SINH VIÊN BỔ SUNG: …]" tô vàng; giữ trang và tiêu đề để kẹp bản giấy có chữ ký. Bản trước: scratchpad truoc_giucho.docx.
