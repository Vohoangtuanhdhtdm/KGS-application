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
