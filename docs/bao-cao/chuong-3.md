# CHƯƠNG 3. THIẾT KẾ HỆ THỐNG

Chương này chuyển kết quả phân tích của Chương 2 thành thiết kế, dùng ký pháp UML 2.5.1 (Object Management Group, 2017). Mã nguồn được dẫn theo đường dẫn trong kho, ví dụ `kgs-api/`[^kgs]; sơ đồ bổ sung ở Phụ lục B, từ điển dữ liệu ở Phụ lục C.

[^kgs]: `KGS` là tên nội bộ trước đây của dự án, còn giữ trong định danh mã nguồn.

## 3.1. KIẾN TRÚC TỔNG THỂ

### 3.1.1. Thành phần và quyết định kiến trúc

Hình 3.1 trình bày các thành phần của BigFortune. Ứng dụng web một trang SPA (Single-Page Application) `quanly-tai-san/` gọi máy chủ API ASP.NET Core 8 `kgs-api/` (Microsoft, n.d.-a) qua HTTP và nhận sự kiện qua SignalR (Microsoft, n.d.-b). Máy chủ API lưu dữ liệu trong PostgreSQL có PostGIS, chạy 4 tác vụ định kỳ bằng Hangfire và gọi dịch vụ học máy `ml-service/` (Python, FastAPI) để định giá và lấy chỉ số giá. <!-- nguon: HANGFIRE_JOBS --> Dịch vụ bên ngoài gồm Groq (mô hình ngôn ngữ lớn LLM, Large Language Model), Gemini Live (trợ lý giọng nói KiGi), Mapbox, Cloudinary, đăng nhập Google và máy chủ thư; Groq và Gemini là dịch vụ bên thứ ba, đồ án không huấn luyện các mô hình này.

![](hinh/so-do-3-1.png)

**Hình 3.1.** Sơ đồ thành phần của BigFortune

Bảng 3.1 tóm tắt các quyết định kiến trúc chính và đánh đổi của từng quyết định.

**Bảng 3.1.** Các quyết định kiến trúc chính

| Vấn đề | Lựa chọn | Đánh đổi |
|---|---|---|
| Kiểu kiến trúc máy chủ | Một khối API phân tầng, một cơ sở dữ liệu | Triển khai, giao dịch đơn giản hơn vi dịch vụ; phải co giãn cả khối |
| Định giá bằng học máy | Dịch vụ Python riêng, gọi HTTP nội bộ có thời gian chờ, ngắt mạch | Thêm tiến trình và độ trễ mạng; được hệ sinh thái Python, cập nhật mô hình độc lập, cô lập lỗi |
| Truy cập dữ liệu | Repository, Unit of Work cho dịch vụ lõi; `ApplicationDbContext` trực tiếp cho quản trị, tác vụ nền, xác thực | Dịch vụ lõi dễ kiểm thử; hai phong cách cùng tồn tại |
| Dữ liệu không gian | PostGIS trong cùng PostgreSQL | Lọc thuộc tính và không gian trong một câu SQL có chỉ mục; phụ thuộc phần mở rộng |
| Thời gian thực | SignalR, sự kiện chỉ báo "có thay đổi", máy khách tự tải lại | Ít tải hơn hỏi vòng, không lộ dữ liệu qua kênh sự kiện; nhiều máy cần backplane |
| Trợ lý giọng nói | Trình duyệt nối thẳng Gemini bằng token tạm dùng một lần | Máy chủ không giữ âm thanh, không lộ khoá; phụ thuộc trình duyệt |
| Phiên đăng nhập | JWT (JSON Web Token) ngắn hạn, token làm mới xoay vòng | API phi trạng thái, dùng chung cho SignalR; token ở `localStorage` nên phải chặn chặt XSS (Cross-Site Scripting) |

### 3.1.2. Kiến trúc phân tầng và các thành phần còn lại

Máy chủ API theo kiến trúc phân tầng (Martin, 2018) ở Hình 3.2: tầng trình diễn (`Controllers/`, `Hubs/`, DTO) kiểm tra đầu vào và gọi dịch vụ qua giao diện; tầng nghiệp vụ (`Services/`) điều phối ca sử dụng; tầng miền (`Domain/`) gồm thực thể, đối tượng giá trị và lớp quy tắc tĩnh, thuần như `DemandScreening`, `DemandExpiry`, kiểm thử được độc lập (NFR-12); tầng truy cập dữ liệu gồm `ApplicationDbContext`, `EfRepository<T>`, `EfUnitOfWork`. Phụ thuộc được tiêm qua hàm khởi tạo, đăng ký tập trung ở `Extensions/ApplicationServiceExtensions.cs`.

![](hinh/so-do-3-2.png)

**Hình 3.2.** Kiến trúc phân tầng của máy chủ API

Mối quan tâm xuyên suốt nằm ở rìa: `DomainExceptionMiddleware` đổi ngoại lệ miền thành mã HTTP, `AuditableEntityInterceptor` tự ghi người và thời điểm sửa, `[SignalAdmins]` báo nhóm quản trị sau thao tác ghi.

Ứng dụng web dùng React 19, TypeScript, TanStack Router (30 tệp tuyến, sơ đồ trang ở mục B.4 Phụ lục B) và TanStack Query. <!-- nguon: WEB_ROUTES --> Ba không gian làm việc người tìm nhà, người đăng tin, quản trị (`src/lib/workspace.ts`) chỉ là cách trình bày; máy chủ chỉ có vai `Admin`, `User` và tự quyết định quyền. Bản đồ dùng Mapbox GL, lùi về Leaflet khi trình duyệt không hỗ trợ (`src/lib/mapEngine.ts`).

Dịch vụ học máy nạp mô hình LightGBM và chuỗi chỉ số giá một lần khi khởi động (`ml-service/app/main.py`), phục vụ định giá và chỉ số giá trong mạng nội bộ; nó ngừng thì các chức năng khác vẫn chạy.

## 3.2. THIẾT KẾ TƯƠNG TÁC

Bốn luồng dưới đây thể hiện rõ nhất các quyết định thiết kế; luồng KiGi, đăng nhập và làm mới phiên cùng sáu luồng khác ở mục B.1 Phụ lục B.

### 3.2.1. Trợ lý AI tìm nhà

Hình 3.3 mô tả ca UC02: `SearchAssistantService` gửi câu của người dùng tới Groq (Groq, n.d.) qua `GroqChatClient`, yêu cầu trả lời đúng một lược đồ JSON (JSON schema).

![](hinh/so-do-3-3.png)

**Hình 3.3.** Sơ đồ tuần tự trợ lý AI tìm nhà

Quyết định cốt lõi là mô hình ngôn ngữ chỉ dịch câu thành bộ lọc (NFR-10); máy khách gọi tiếp `GET /api/listings/search` với chính bộ lọc của trang Tìm nhà, nên tin hiển thị luôn có thật và người dùng sửa được từng điều kiện. `Validate()` kiểm lại từng trường vì đầu ra của mô hình không được tin tuyệt đối. Mỗi lần gọi chờ tối đa 20 giây; hết hạn mức hoặc quá thời gian thì chuyển sang mô hình dự phòng (NFR-09). <!-- nguon: TO_TRO_LY -->

### 3.2.2. Ghép đôi nhu cầu và tin đăng

Hình 3.4 mô tả ca UC17 và UC09: người đăng tin xem nhu cầu khớp, gửi lời mời, người tìm nhà nhận lời.

![](hinh/so-do-3-4.png)

**Hình 3.4.** Sơ đồ tuần tự ghép đôi nhu cầu và tin đăng

`MatchmakingService` lấy tối đa 300 nhu cầu đang mở và đánh giá bằng `SavedSearchService.BuildMatchQuery`, tức chính truy vấn của trang tìm kiếm, nên "khớp" có một định nghĩa duy nhất. <!-- nguon: BR_QUET_NHU_CAU --> Khi người đăng gửi lời mời, máy chủ kiểm tra lại độ khớp và ưu đãi (sai trả 400), lời mời trùng và hạn mức 30 lời mời mỗi ngày (vi phạm trả 409); lời mời hết hạn sau 14 ngày. <!-- nguon: BR_LOI_MOI_NGAY, BR_HAN_LOI_MOI --> Nhận lời tạo yêu cầu xem nhà qua đúng `CreateInquiryAsync` của luồng hỏi thuê thường, nên danh tính người tìm nhà chỉ mở sau khi họ đồng ý.

### 3.2.3. Kiểm duyệt tin

Hình 3.5 mô tả ca UC20 từ lúc gửi duyệt tới lúc quản trị viên yêu cầu chỉnh sửa.

![](hinh/so-do-3-5.png)

**Hình 3.5.** Sơ đồ tuần tự kiểm duyệt tin

Mỗi quyết định ghi một `ListingModerationEvent` có lý do cấu trúc; hàng đợi quản trị nhận sự kiện qua nhóm `admins` thay vì hỏi vòng (NFR-13). Duyệt, từ chối hay yêu cầu sửa đều kiểm tra tin còn Chờ duyệt, nên quản trị viên thao tác sau khi trạng thái đã đổi nhận 409; hai thao tác thật sự đồng thời chưa được chặn vì tin đăng chưa có mã tương tranh lạc quan (optimistic concurrency token), đây là một giới hạn của thiết kế. Duyệt xong, `DemandMatchNotifyJob` được xếp hàng để báo nhu cầu khớp, tách khỏi thời gian phản hồi.

### 3.2.4. Định giá tham khảo

Hình 3.6 mô tả ca UC03: máy chủ API chuyển yêu cầu sang dịch vụ học máy và trả giá ước tính, khoảng giá, độ tin cậy.

![](hinh/so-do-3-6.png)

**Hình 3.6.** Sơ đồ tuần tự định giá tham khảo

`ValuationService` bọc API của dịch vụ học máy sau giao diện `IValuationService`, chờ tối đa 5 giây. <!-- nguon: TO_DINH_GIA --> Gặp lỗi kết nối hoặc quá thời gian, nó ngắt mạch 30 giây: yêu cầu trong khoảng này nhận ngay "chưa có giá tham khảo" thay vì chờ, tránh dồn luồng xử lý (NFR-08). <!-- nguon: CB_DINH_GIA --> Giá trả về là giá rao bán tham khảo.

## 3.3. THIẾT KẾ LỚP

### 3.3.1. Lớp thiết kế nhóm tin đăng

Hình 3.7 là sơ đồ lớp thiết kế nhóm tin đăng, trong đó `ListingsController` chỉ phụ thuộc `IListingService`; các nhóm trợ lý AI, nhu cầu và ghép đôi, xác thực, tương tác, quản trị, toà nhà ở mục B.2 Phụ lục B.

![](hinh/so-do-3-7.png)

**Hình 3.7.** Sơ đồ lớp thiết kế nhóm tin đăng

### 3.3.2. Mẫu thiết kế và nguyên lý SOLID

Các mẫu sau đều có trong mã. Repository và Unit of Work (Fowler, 2003) ở `Repositories/Repositories.cs`. Bộ chuyển đổi (Adapter) (Gamma & nnk., 1995): `CloudinaryFileStorageService` hiện thực `IFileStorageService` trên SDK Cloudinary, `ValuationService` bọc API HTTP của dịch vụ học máy. Bộ trang trí (Decorator) (Gamma & nnk., 1995): `CompositeNotificationSender` hiện thực `INotificationSender`, bọc lớp cụ thể `EmailNotificationSender` và thêm ghi thông báo vào cơ sở dữ liệu, đẩy sự kiện SignalR trước khi gửi thư; tên có chữ Composite nhưng cấu trúc là Decorator vì chỉ bọc một đối tượng. Đối tượng giá trị nhúng (Embedded Value) (Fowler, 2003) là `Address`, `ListingTerms`, `StoredFile`, ánh xạ thành kiểu sở hữu của EF Core (Microsoft, n.d.-c). Đối tượng truy vấn (Query Object) (Fowler, 2003) là `PublicListingSearchQuery`; lớp tĩnh `ListingSearchFilter` dịch nó thành truy vấn LINQ (Language-Integrated Query), gần với mẫu đặc tả (Specification), và được dùng chung cho tìm kiếm trong `ListingService` và cho `SavedSearchService` khi báo tin mới, ghép đôi.

Về SOLID (Martin, 2018), bộ điều khiển chỉ chuyển tiếp còn quy tắc nằm ở `Domain/Rules/`, giao diện được tách theo nhóm chức năng như `IListingService`, `IListingRetrievalService`, `IListingViewTracker`. Dịch vụ phụ thuộc trừu tượng được tiêm từ một nơi, nên `SmtpEmailSender` và lớp giả `ThrowingEmailSender` trong kiểm thử thay nhau được qua `IEmailSender`.

## 3.4. THIẾT KẾ CƠ SỞ DỮ LIỆU

### 3.4.1. Mô hình quan hệ

Cơ sở dữ liệu quan hệ (Codd, 1970) gồm 23 bảng, sinh từ mô hình EF Core bằng migration. <!-- nguon: DB_TABLES --> Hình 3.8 là sơ đồ thực thể – liên kết ERD (Entity–Relationship Diagram) ký pháp chân chim với 17 bảng; 6 bảng phụ của ASP.NET Identity không vẽ. <!-- nguon: ERD_BANG, IDENTITY_PHU --> Mô hình khái niệm và lược đồ quan hệ ở mục B.3 Phụ lục B.

![](hinh/so-do-3-8.png)

**Hình 3.8.** Sơ đồ thực thể – liên kết của BigFortune

Lược đồ đạt dạng chuẩn ba (3NF) với vài phi chuẩn có chủ ý. Tài sản (`Assets`) tách khỏi lần rao (`Listings`) để BR-01 phát biểu trên cặp tài sản – căn. `ViewCount` lưu sẵn để không đếm `ListingViews` mỗi lần hiển thị; `SavedSearches.CriteriaJson` dùng `jsonb` vì tiêu chí luôn đọc cả khối; `DemandOpenings` không có khoá ngoại tới nhu cầu để nhật ký còn khi nhu cầu bị xoá (BR-17).

### 3.4.2. Thiết kế vật lý, chỉ mục và ràng buộc

Khoá chính bảng nghiệp vụ là `uuid`, thời điểm là `timestamptz` (UTC); giá tin là `decimal(18,2)`, giá đề xuất trong lời mời và yêu cầu xem nhà là `numeric`. Toạ độ là `geography(Point, 4326)` của PostGIS (PostGIS Project Steering Committee & OSGeo, n.d.), nên khoảng cách tính bằng mét mà không đổi hệ toạ độ; bán kính dùng `ST_DWithin`, vùng đi lại dùng `ST_Intersects` với đa giác từ Mapbox (Mapbox, n.d.-a), còn giải thuật ở Chương 4 và số đo hiệu năng ở Chương 5. Bảng 3.2 liệt kê chỉ mục và ràng buộc chính (PostgreSQL Global Development Group, n.d.), trong đó GiST (Generalized Search Tree) phục vụ dữ liệu không gian và GIN (Generalized Inverted Index) phục vụ mảng, văn bản.

**Bảng 3.2.** Chỉ mục và ràng buộc chính

| Bảng | Chỉ mục hoặc ràng buộc | Loại | Mục đích |
|---|---|---|---|
| `Assets` | `Location` | GiST | Lọc theo bán kính, vùng đi lại |
| `Listings` | `SearchVector`, cột sinh `to_tsvector('simple', f_unaccent(...))` | GIN | Xếp hạng theo từ khoá không dấu |
| `Listings` | `Amenities` (`text[]`) | GIN | Lọc tin đủ tiện ích yêu cầu |
| `Listings` | `UX_Listings_OneLivePerSlot` (`AssetId`, `AssetUnitId`) `NULLS NOT DISTINCT` khi `Status IN (1, 2)` | Duy nhất có điều kiện | BR-01 cho tin rao một căn và tin rao cả bất động sản, đúng cả khi hai yêu cầu đồng thời (NFR-11) |
| `Listings` | `CK_Listing_Price` (`Price >= 0`); `Slug`; (`Status`, `Type`) | Kiểm tra; duy nhất; B-tree | Giá hợp lệ, đường dẫn thân thiện, lọc tin đã duyệt |
| `ListingInquiries` | `UX_ListingInquiries_OpenPerUser` khi yêu cầu còn mở | Duy nhất có điều kiện | Một yêu cầu đang mở mỗi người, mỗi tin |
| `ListingReports` | `UX_ListingReports_OnePendingPerReporter` khi `Status = 1` | Duy nhất có điều kiện | Một báo cáo chờ mỗi người, mỗi tin |
| `ListingViews` | `UX_ListingViews_OnePerViewerPerDay` | Duy nhất | Một lượt xem mỗi người, mỗi tin, mỗi ngày |
| `SavedSearches` | `LastCheckedAt` khi `NotifyEnabled` | B-tree có điều kiện | Tác vụ báo tin mới chỉ quét bộ lọc bật thư |

BR-01 được đặt thành chỉ mục duy nhất có điều kiện vì chỉ ràng buộc cơ sở dữ liệu mới loại được hai yêu cầu cùng vượt bước kiểm tra ở tầng dịch vụ. Tin rao cả bất động sản có `AssetUnitId` rỗng, mà mặc định PostgreSQL coi các giá trị rỗng là khác nhau; vì vậy chỉ mục khai báo `NULLS NOT DISTINCT` (PostgreSQL 15 trở lên) để hai tin cùng tài sản không gắn căn cũng bị coi là trùng. Khi chỉ mục chặn, lỗi vi phạm (mã 23505) được đổi thành phản hồi 409 kèm thông báo tiếng Việt thay vì lỗi 500. Thiết kế này được bổ sung sau khi kiểm thử đồng thời ở mục 5.4 phát hiện chỉ mục ban đầu không phủ tin rao cả bất động sản. Xoá tin xoá dây chuyền ảnh, lượt xem, sự kiện kiểm duyệt; người báo vi phạm và người kiểm duyệt dùng `Restrict` để không mất dấu vết.

## 3.5. THIẾT KẾ GIAO DIỆN LẬP TRÌNH VÀ BẢO MẬT

### 3.5.1. Giao diện lập trình

API theo phong cách REST (Representational State Transfer) gồm 26 bộ điều khiển và 118 điểm cuối, nhóm theo phân hệ ở Bảng 3.3. <!-- nguon: API_CONTROLLERS, API_ENDPOINTS --> Dữ liệu vào ra là đối tượng truyền dữ liệu DTO (Data Transfer Object) tách khỏi thực thể; danh sách trả `PagedResult<T>` (trang, cỡ trang, tổng số); lỗi trả ProblemDetails với 400 dữ liệu sai, 401 chưa xác thực, 404 không tìm thấy hoặc không thuộc quyền, 409 xung đột trạng thái.

**Bảng 3.3.** Nhóm điểm cuối API theo phân hệ

| Phân hệ | Bộ điều khiển | Quyền truy cập |
|---|---|---|
| Tài khoản | `AccountController` | Phần lớn ẩn danh; hồ sơ, đổi mật khẩu, đăng xuất mọi thiết bị cần đăng nhập |
| Tìm kiếm, tin công khai | `ListingsController` (đọc), `OwnersController`, `AdminUnitsController` (đơn vị hành chính), `DemandPulseController`, `BuildingModelController` (đọc) | Ẩn danh |
| Đăng, quản lý tin | `ListingsController` (ghi), `AssetsController`, `OwnerBuildingsController`, `BuildingModelController` (ghi), `ListingAnalyticsController` | Chính sách `Owner` |
| Tương tác, nhu cầu | `SavedListingsController`, `InquiriesController`, `PropertyInquiryController`, `SavedSearchesController`, `MatchmakingController`, `NotificationsController` | Đăng nhập; xem nhu cầu, gửi lời mời cần `Owner` |
| AI, định giá | `AssistantController`, `VoiceController`, `ValuationController` | Ẩn danh có giới hạn tần suất; viết tin bằng AI cần đăng nhập |
| Quản trị | `AdminListingsController`, `AdminDemandsController`, `AdminListingReportsController`, `AdminBuildingsController`, `AdminManagementController` | Vai `Admin` |
| Phát triển | `DiagnosticsController`, `SeedCorpusController`, `SeedShowcaseController` | Chỉ môi trường phát triển |

Ngoài REST có kênh SignalR `/hubs/notifications` và kênh WebSocket giữa trình duyệt với Gemini (Google, n.d.), trong đó máy chủ chỉ cấp token tạm dùng một lần: phiên phải được mở trong vòng một phút và token hết hạn sau độ dài phiên tối đa 3 phút cộng thêm một phút (NFR-06). <!-- nguon: PHIEN_GIONG_NOI -->

### 3.5.2. Bảo mật

Xác thực dùng JWT hạn 60 phút và token làm mới hạn 7 ngày (NFR-04). <!-- nguon: TOKEN_TRUY_CAP, TOKEN_LAM_MOI --> Độ lệch đồng hồ cho phép bằng không; sự kiện `OnTokenValidated` tra trạng thái khoá nên tài khoản bị khoá mất quyền ngay. Mỗi lần làm mới, token cũ bị thu hồi; nếu token đã thu hồi bị dùng lại, `AuthService` thu hồi mọi token của người đó.

Phân quyền có ba lớp: 5 bộ điều khiển quản trị ràng buộc vai `Admin` (NFR-05); <!-- nguon: ADMIN_CONTROLLERS --> chính sách `Owner` yêu cầu đã đăng nhập và không phải quản trị viên (`Authorization/OwnerPolicy.cs`), để không ai vừa đăng vừa duyệt tin; dịch vụ luôn truy vấn kèm điều kiện tài sản thuộc người gọi, tin của người khác trả 404 như không tồn tại.

Giới hạn tần suất (NFR-03) dùng cửa sổ trượt 6 phân đoạn, phân vùng theo người dùng hoặc địa chỉ IP khi ẩn danh, vượt hạn mức trả 429 kèm `Retry-After`. <!-- nguon: RL_PHAN_DOAN --> Bộ giới hạn cửa sổ trượt của ASP.NET Core không cho biết khi nào có lại lượt, nên `Retry-After` được tính bằng độ dài một phân đoạn làm tròn lên: 100 giây cho các hạn mức 10 phút, <!-- nguon: RL_RETRY_AFTER_10P --> 50 giây cho xác thực. <!-- nguon: RL_RETRY_AFTER_XT --> Đây là mốc sớm để thử lại, không bảo đảm có lượt: nếu phân đoạn vừa trượt khỏi cửa sổ không chứa lượt nào, lần thử lại vẫn nhận 429. Hạn mức theo chi phí thao tác, ví dụ đăng tin 10 lần/10 phút, xác thực 10 lần/5 phút; điểm cuối chỉ đọc không bị giới hạn. <!-- nguon: RL_DANG_TIN, RL_XAC_THUC --> Bí mật đọc từ cấu hình môi trường, không nằm trong mã; lượt xem chỉ lưu giá trị băm thay cho địa chỉ IP (NFR-07).

## 3.6. KIẾN TRÚC TRIỂN KHAI

### 3.6.1. Triển khai bằng container

Hình 3.9 là sơ đồ triển khai UML theo `deploy/docker-compose.prod.yml` với ba container (Docker Inc., n.d.): `web` (Nginx phục vụ ứng dụng web), `api` và `ml`; `ml` chỉ mở cổng trong mạng nội bộ và được `api` gọi qua tên dịch vụ.

![](hinh/so-do-3-9.png)

**Hình 3.9.** Sơ đồ triển khai UML của BigFortune

Để nhiều bản sao `api` chạy song song, khoá Data Protection và hàng đợi Hangfire lưu trong PostgreSQL, còn cập nhật lược đồ khi khởi động được khoá tư vấn (advisory lock) bảo vệ để chỉ một bản sao thực hiện.

### 3.6.2. Thiết kế triển khai trên AWS

Hình 3.10 là thiết kế triển khai trên AWS (Amazon Web Services) vùng Singapore, mô tả bằng Terraform (HashiCorp, n.d.) trong `deploy/terraform/`. Bộ cân bằng tải ALB (Application Load Balancer) (Amazon Web Services, n.d.-c) được chọn vì kết thúc HTTPS bằng chứng chỉ của ACM (AWS Certificate Manager), định tuyến theo đường dẫn (`/api/*`, `/hubs/*`, `/health` tới `api`, còn lại tới `web`), hỗ trợ WebSocket cho SignalR và cung cấp kiểm tra sức khoẻ để ASG thay máy hỏng. Nhóm tự co giãn ASG (Auto Scaling Group) (Amazon Web Services, n.d.-a) có 2 đến 4 máy t3.small trên 2 vùng sẵn sàng; cơ sở dữ liệu là Amazon RDS (Amazon Web Services, n.d.-b) PostgreSQL 16 trong mạng con riêng. <!-- nguon: AWS_ASG, AWS_AZ, AWS_PG --> Ảnh container ở ECR (Elastic Container Registry), mô hình ở S3 (Simple Storage Service), bí mật ở Parameter Store; GitHub Actions (GitHub, n.d.) xác thực bằng OIDC (OpenID Connect) thay cho khoá dài hạn rồi làm mới lần lượt từng máy.

![](hinh/so-do-3-10.png)

**Hình 3.10.** Thiết kế triển khai BigFortune trên AWS

Thiết kế chịu được mất một máy hoặc một vùng sẵn sàng ở tầng ứng dụng; RDS mặc định một vùng, có tuỳ chọn Multi-AZ, không gồm khôi phục thảm hoạ giữa các vùng. Khi chạy nhiều máy, SignalR không có backplane nên máy khách bù bằng tải lại khi kết nối lại, và giới hạn tần suất đếm riêng từng máy.

## 3.7. TIỂU KẾT

Chương 3 đã thiết kế BigFortune thành một khối API phân tầng cùng ứng dụng web và dịch vụ học máy tách riêng, với bảy quyết định kiến trúc có đánh đổi. Các luồng chính thể hiện nguyên tắc AI chỉ dịch câu thành bộ lọc, một định nghĩa "khớp" dùng chung, kiểm duyệt có kiểm tra trạng thái và định giá có ngắt mạch; cơ sở dữ liệu dùng PostGIS và ràng buộc có điều kiện để giữ quy tắc nghiệp vụ; triển khai được thiết kế cho nhiều bản sao. Chương 4 trình bày hiện thực và thuật toán, Chương 5 trình bày kết quả đánh giá.
