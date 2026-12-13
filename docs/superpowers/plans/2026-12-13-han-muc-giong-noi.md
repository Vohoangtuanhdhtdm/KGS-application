# Theo dõi hạn mức Gemini của KiGi — Kế hoạch thực hiện

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Thẻ "Trợ lý giọng nói KiGi" trên trang Tổng quan quản trị, hiện số phiên, phút nói, token Gemini, số lần bị từ chối/chặn theo ngày giờ Việt Nam, so với giới hạn cấu hình.

**Architecture:** Máy chủ ghi một dòng `VoiceSessionLog` mỗi lần xin phiên (kể cả khi Gemini từ chối hoặc bộ giới hạn chặn). Trình duyệt gửi tóm tắt phiên một lần khi phiên kết thúc. Một endpoint quản trị gom số liệu bằng hàm thuần `VoiceUsage.Summarize`; giao diện vẽ thẻ trên trang Tổng quan.

**Tech Stack:** .NET 8 + EF Core (PostgreSQL), xUnit; React + TanStack Query + recharts, Vitest.

**Spec:** `docs/superpowers/specs/2026-12-13-han-muc-giong-noi-design.md`

## Global Constraints

- Chỉ hiện số hệ thống tự đếm; không tự đặt con số giới hạn — `Gemini:DailySessionLimit`, `Gemini:DailyTokenLimit` mặc định null.
- Ngày tính theo giờ Việt Nam (UTC+7, không đổi giờ mùa hè).
- Từ 80% giới hạn đổi màu cảnh báo.
- Không lưu nội dung lời nói, không lưu IP.
- Không đổi cấu hình AWS; bảng mới qua migration EF (API tự `MigrateAsync` khi khởi động). Không thêm bảng vào script chép dữ liệu.
- Chỉ quản trị viên xem được (controller `[Authorize(Roles = "Admin")]` sẵn có).
- Chữ hiển thị tiếng Việt; định danh kỹ thuật tiếng Anh như mã hiện có.

## Review Focus

1. Báo cáo gửi hai lần cho cùng một phiên (StrictMode, stop() gọi lặp) → chỉ lần đầu được nhận.
2. Báo cáo cho mã phiên không tồn tại / phiên bị từ chối / quá hạn → bị bỏ, không ném lỗi 500.
3. Phiên lúc 23:30 giờ VN (16:30 UTC) phải tính vào đúng ngày VN đó, 00:30 VN vào ngày sau.
4. Phiên kết thúc vì lỗi trước khi kịp mở (mic-denied) → không có mã phiên → không gửi báo cáo.
5. Không cấu hình giới hạn → thẻ chỉ hiện số đếm, không chia cho null/0.

---

### Task 1: Ghi nhật ký mỗi lần xin phiên

**Files:**
- Create: `kgs-api/kgs-api/Domain/Entity/SubEntity/VoiceSessionLog.cs`
- Create: `kgs-api/kgs-api/Services/Voice/VoiceUsageService.cs`
- Modify: `kgs-api/kgs-api/Data/ApplicationDbContext.cs`, `Services/Voice/VoiceSessionService.cs`, `Services/Voice/GeminiSettings.cs`, `Controllers/VoiceController.cs`, `Extensions/RateLimitingExtensions.cs`, `Extensions/ApplicationServiceExtensions.cs`
- Create: migration `AddVoiceSessionLogs` (`dotnet ef migrations add AddVoiceSessionLogs` từ `kgs-api/kgs-api`)
- Test: `kgs-api/kgs-api.Tests/VoiceSessionTests.cs`

**Interfaces:**
- Produces: `enum VoiceSessionOutcome { Started = 1, GeminiQuota = 2, GeminiError = 3, RateLimited = 4 }`;
  `class VoiceSessionLog { Guid Id; DateTime CreatedAt /*UTC*/; VoiceSessionOutcome Outcome; DateTime? ReportedAt; int? DurationSeconds; int? Turns; int? ToolCalls; long? TotalTokens; string? ClientError /*max 20*/ }`, index trên `CreatedAt`;
  `record VoiceAttempt(VoiceSessionResult? Session, VoiceSessionOutcome? Outcome)` — `Outcome` null khi chưa cấu hình khoá (không gọi Google, không ghi);
  `VoiceSessionService.CreateAsync(ct) : Task<VoiceAttempt>`;
  `VoiceUsageService.RecordAsync(VoiceSessionOutcome, CancellationToken) : Task<Guid>`;
  `GeminiSettings.DailySessionLimit : int?`, `GeminiSettings.DailyTokenLimit : long?`;
  `POST /api/voice/session` trả `{ id, token, model, expiresAt }`.

- [ ] **Step 1: Sửa test hiện có sang `VoiceAttempt` và thêm test**
  - `GoogleTra429_HetHanMuc`: handler trả 429 → `Session == null`, `Outcome == GeminiQuota`.
  - `GoogleTra500_TraNull` → `Outcome == GeminiError`; `KhongKetNoiDuoc_TraNull` → `GeminiError`.
  - `ThieuKhoa_TraNull_KhongGoiGoogle` → `Outcome == null`.
  - `TraTokenTuTruongName` → `Outcome == Started`.
- [ ] **Step 2:** `dotnet test kgs-api.Tests --filter VoiceSessionTests` (từ `kgs-api/`) — Expected: FAIL (biên dịch: `VoiceAttempt` chưa có).
- [ ] **Step 3: Cài đặt.** Entity + DbSet `VoiceSessionLogs` + migration; `CreateAsync` trả `VoiceAttempt`; controller: `Outcome` null → 503 như cũ không ghi; khác null → `RecordAsync`, thành công trả kèm `id`. Trong `OnRejected`, khi policy là `Voice`, lấy `VoiceUsageService` từ `ctx.HttpContext.RequestServices` ghi `RateLimited` (bọc try/catch — ghi lỗi không được làm hỏng phản hồi 429). Đăng ký `VoiceUsageService` scoped.
- [ ] **Step 4:** chạy lại — Expected: PASS; cả bộ `dotnet test kgs-api.Tests` xanh.
- [ ] **Step 5: Commit** `feat(giong-noi): ghi nhật ký mỗi lần xin phiên Gemini`.

### Task 2: Nhận tóm tắt phiên từ trình duyệt

**Files:**
- Create: `kgs-api/kgs-api/Services/Voice/VoiceUsage.cs` (hàm thuần)
- Modify: `Services/Voice/VoiceUsageService.cs`, `Controllers/VoiceController.cs`, `Dtos/` (thêm `VoiceSessionReport`)
- Test: `kgs-api/kgs-api.Tests/VoiceUsageTests.cs`

**Interfaces:**
- Consumes: `VoiceSessionLog`, `GeminiSettings.SessionMinutes`.
- Produces: `record VoiceSessionReport(int DurationSeconds, int Turns, int ToolCalls, long TotalTokens, string? Error)`;
  `static bool VoiceUsage.CanAccept(VoiceSessionLog log, VoiceSessionReport r, DateTime nowUtc, int sessionMinutes)`;
  `VoiceUsageService.ReportAsync(Guid id, VoiceSessionReport r, CancellationToken) : Task<bool>`;
  `POST /api/voice/session/{id:guid}/report` → 204 khi nhận, 404 khi không nhận (không phân biệt lý do).

- [ ] **Step 1: Test** (`VoiceUsageTests`), log mẫu `Outcome = Started`, `CreatedAt = now − 2 phút`, `sessionMinutes = 3`:
  - `HopLe_DuocNhan` → true với (120 s, 4 lượt, 3 công cụ, 50 000 token, null).
  - `DaBaoCao_BiBo` (`ReportedAt` có giá trị) → false.
  - `PhienKhongMoDuoc_BiBo` (`Outcome = GeminiQuota`) → false.
  - `QuaHan_BiBo` (`now − CreatedAt` > `sessionMinutes + 10` phút) → false.
  - `ThoiLuongQuaPhien_BiBo` (DurationSeconds > `sessionMinutes*60 + 60`) → false; số âm bất kỳ → false; `TotalTokens > 5_000_000` → false; `Turns > 200` → false.
  - `LoiLa_DuocBoQua`: `Error = "abc"` → vẫn true; `VoiceUsage.CleanError("abc") == null`, `CleanError("quota") == "quota"` (chỉ nhận `mic-denied|unavailable|quota|network`).
- [ ] **Step 2:** `dotnet test kgs-api.Tests --filter VoiceUsageTests` — Expected: FAIL (chưa có `VoiceUsage`).
- [ ] **Step 3: Cài đặt** `CanAccept`, `CleanError`; `ReportAsync` đọc log, `CanAccept` → ghi các trường + `ReportedAt = now`; endpoint ẩn danh, không rate limit riêng.
- [ ] **Step 4:** chạy lại — Expected: PASS; cả bộ xanh.
- [ ] **Step 5: Commit** `feat(giong-noi): nhận tóm tắt phiên KiGi từ trình duyệt`.

### Task 3: Số liệu cho quản trị

**Files:**
- Modify: `Services/Voice/VoiceUsage.cs`, `Services/Voice/VoiceUsageService.cs`, `Controllers/AdminManagementController.cs`, `Dtos/` (DTO dưới đây)
- Test: `kgs-api/kgs-api.Tests/VoiceUsageTests.cs`

**Interfaces:**
- Produces:
  `record VoiceUsagePeriod(int Sessions, int Minutes, long Tokens, int GeminiQuota, int GeminiErrors, int RateLimited)`;
  `record VoiceUsageDay(string Date /*yyyy-MM-dd giờ VN*/, int Sessions, long Tokens)`;
  `record VoiceUsageDto(VoiceUsagePeriod Today, VoiceUsagePeriod Last7Days, List<VoiceUsageDay> Daily /*14 ngày, cũ → mới, đủ cả ngày 0*/, int? DailySessionLimit, long? DailyTokenLimit, DateTime? LastQuotaErrorAt, DateTime? TrackingSince)`;
  `static VoiceUsageDto VoiceUsage.Summarize(IReadOnlyList<VoiceSessionLog> rows, DateTime nowUtc, int? sessionLimit, long? tokenLimit, DateTime? lastQuotaErrorAt, DateTime? trackingSince)`;
  `GET /api/admin/voice-usage` → `VoiceUsageDto`.

- [ ] **Step 1: Test**, `now = 2026-12-13 10:00 UTC` (17:00 VN):
  - `NgayTheoGioVietNam`: log `2026-12-12 17:30 UTC` (00:30 VN 13/12) tính vào Today; log `2026-12-12 16:30 UTC` (23:30 VN 12/12) không vào Today, vào `Daily` ngày `2026-12-12`.
  - `Daily_Du14Ngay`: không có log → `Daily.Count == 14`, ngày cuối `"2026-12-13"`, mọi Sessions = 0.
  - `DemTheoKetQua`: 3 Started (90 s, 30 s, chưa báo cáo) + 1 GeminiQuota + 2 RateLimited hôm nay → Today = (3, 2 phút, tổng token, 1, 0, 2); Minutes = làm tròn(tổng giây/60).
  - `Last7Days` gồm hôm nay và 6 ngày trước, không gồm ngày thứ 8.
- [ ] **Step 2:** `dotnet test kgs-api.Tests --filter VoiceUsageTests` — Expected: FAIL.
- [ ] **Step 3: Cài đặt** `Summarize` (VN = `nowUtc + 7h`, lấy `.Date`); `VoiceUsageService.SummaryAsync(ct)` truy vấn log 14 ngày, `LastQuotaErrorAt` = max CreatedAt có Outcome GeminiQuota (mọi thời gian), `TrackingSince` = min CreatedAt; endpoint trong `AdminManagementController`.
- [ ] **Step 4:** chạy lại — Expected: PASS; cả bộ xanh.
- [ ] **Step 5: Commit** `feat(quan-tri): số liệu sử dụng Gemini của KiGi`.

### Task 4: Trình duyệt gửi tóm tắt phiên

**Files:**
- Create: `quanly-tai-san/src/lib/voice/usage.ts`, `quanly-tai-san/src/lib/voice/usage.test.ts`
- Modify: `quanly-tai-san/src/lib/voice/useGeminiLive.ts`, `quanly-tai-san/src/lib/api/voice.ts`

**Interfaces:**
- Consumes: `POST /api/voice/session` trả `id`; `POST /api/voice/session/{id}/report`.
- Produces: `interface SessionStats { startedAt: number; turns: number; toolCalls: number; tokens: number }`;
  `function addUsage(stats: SessionStats, totalTokenCount: number | undefined): SessionStats`;
  `function sessionReport(stats: SessionStats, nowMs: number, error: VoiceError | null): { durationSeconds: number; turns: number; toolCalls: number; totalTokens: number; error: string | null }`;
  `voiceApi.report(id: string, body): void` (sendBeacon Blob JSON, không có thì `fetch` với `keepalive: true`; mọi lỗi nuốt im).

- [ ] **Step 0: Kiểm chứng token.** Thêm tạm `console.log(m.usageMetadata)` vào `onMessage` của `eval/kigi/kigi.eval.ts`, chạy `KIGI_ONLY=s01-tro-govap` (API `kgs-api-eval` đang chạy). Ghi vào ledger: `totalTokenCount` luỹ kế cả phiên hay theo lượt. Bỏ dòng log.
- [ ] **Step 1: Test** `usage.test.ts`: `sessionReport` làm tròn giây (`startedAt=0, now=61_400` → 61); cộng token theo kết quả Step 0 (luỹ kế → lấy max: `addUsage` 100 rồi 250 → 250; theo lượt → cộng: 350) — viết đúng một trong hai, ghi Ruling; `undefined` không đổi số; `error` giữ nguyên chuỗi VoiceError.
- [ ] **Step 2:** `npx vitest run src/lib/voice/usage.test.ts` (từ `quanly-tai-san/`) — Expected: FAIL.
- [ ] **Step 3: Cài đặt.** `usage.ts`; `VoiceSession.id`; trong hook: nhận `id` khi xin phiên, đặt `stats.startedAt` khi phiên mở, `turns++` ở `endTurn` khi `heardSpeech`, `toolCalls += số functionCalls`, `addUsage` mỗi tin có `usageMetadata`; trong `stop()`: có `id` và chưa gửi thì gửi `sessionReport` một lần rồi xoá `id` (mọi đường dừng — Kết thúc, hết giờ, im lặng, lỗi, rời trang — đều qua `stop()`).
- [ ] **Step 4:** `npx vitest run` — Expected: PASS; `npx tsc --noEmit -p .` và `npx eslint src/lib/voice` sạch.
- [ ] **Step 5: Commit** `feat(giong-noi): trình duyệt báo tóm tắt phiên KiGi`.

### Task 5: Thẻ trên trang Tổng quan

**Files:**
- Create: `quanly-tai-san/src/components/admin/VoiceUsageCard.tsx`, `quanly-tai-san/src/lib/voiceUsageLevel.ts`, `quanly-tai-san/src/lib/voiceUsageLevel.test.ts`
- Modify: `quanly-tai-san/src/lib/api/admin.ts` (kiểu `VoiceUsage` + `adminVoiceUsageApi.get()`), `quanly-tai-san/src/routes/admin.overview.tsx`

**Interfaces:**
- Consumes: `GET /api/admin/voice-usage`.
- Produces: `function usageLevel(used: number, limit: number | null | undefined): "ok" | "warn" | "over" | null` — null khi không có giới hạn hoặc giới hạn ≤ 0; `warn` từ 0,8; `over` từ 1.

- [ ] **Step 1: Test** `usageLevel(79, 100) == "ok"`, `(80, 100) == "warn"`, `(100, 100) == "over"`, `(5, null) == null`, `(5, 0) == null`.
- [ ] **Step 2:** `npx vitest run src/lib/voiceUsageLevel.test.ts` — Expected: FAIL.
- [ ] **Step 3: Cài đặt** hàm và thẻ theo bản phác trong spec: hai cột Hôm nay / 7 ngày cho 5 dòng (phiên, phút, token định dạng "210 nghìn", Gemini từ chối, bị chặn); "x / giới hạn" khi có giới hạn, màu cảnh báo theo `usageLevel`; dòng "Lần cuối Gemini báo hết hạn mức: dd/MM HH:mm" (giờ VN) khi có; biểu đồ cột 14 ngày bằng recharts như `DailyChart` của trang; `TrackingSince` null → "Chưa có phiên nào kể từ khi bắt đầu theo dõi"; ghi chú nhỏ "Số do BigFortune tự đếm; hạn mức thật xem trên Google AI Studio". Truy vấn riêng (`useQuery(["admin-voice-usage"])`), lỗi thì thẻ báo lỗi, không làm hỏng cả trang.
- [ ] **Step 4:** `npx vitest run`, `npx tsc --noEmit -p .`, `npx eslint src` — Expected: sạch.
- [ ] **Step 5: Commit** `feat(quan-tri): thẻ hạn mức Gemini của KiGi trên trang Tổng quan`.

## Kiểm tra cuối

- `dotnet test kgs-api.Tests` (từ `kgs-api/`) — Expected: tất cả PASS.
- Chạy API (`kgs-api-eval`) và web (`kgs-web`); chạy `KIGI_ONLY=s01-tro-govap` của bộ đánh giá (bộ đánh giá không gửi báo cáo — Expected: 1 phiên, 0 phút); gọi 6 lần `POST /api/voice/session` liền với API cấu hình `kgs-api` thường (giới hạn Voice 50 ở máy dev — dùng `--RateLimits:Voice=2` khi chạy tay) để thấy dòng "Bị chặn".
- Mở `/admin/overview` bằng tài khoản quản trị ở máy, chụp thẻ. Expected: số khớp với những gì vừa chạy.
