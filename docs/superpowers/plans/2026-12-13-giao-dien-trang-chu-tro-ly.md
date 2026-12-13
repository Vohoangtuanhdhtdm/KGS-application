# Làm lại giao diện Trang chủ, trợ lý gõ chữ và KiGi — Kế hoạch thực hiện

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Trang chủ bớt mẫu "trang do AI dựng" và nói thẳng điểm riêng là tổng chi phí; trợ lý gõ chữ có lượt hội thoại; KiGi có khung riêng với lịch sử, nút micro lớn và đồng hồ phiên.

**Architecture:** Chỉ đổi giao diện React, không đổi API. Logic mới nằm trong hàm thuần có test (câu trả lời của trợ lý, đồng hồ phiên, chọn tin cho thẻ chi phí, gom lượt hội thoại). Khối "Mỗi tháng bạn trả" của trang chi tiết được tách thành thành phần dùng chung cho Trang chủ.

**Tech Stack:** React + TypeScript + TanStack Router/Query, shadcn/ui (`dialog`, `drawer` có sẵn), Vitest.

**Spec:** `docs/superpowers/specs/2026-12-13-giao-dien-trang-chu-tro-ly-design.md`

## Global Constraints

- Không đổi API, không đổi cấu hình AWS, không thêm thư viện.
- Không bịa số liệu: thẻ chi phí lấy từ một tin thật. Câu trả lời của trợ lý chỉ nêu số căn mà trang đếm được.
- Giữ chế độ giảm chuyển động của KiGi; khung KiGi dùng được bằng bàn phím (Esc đóng, tiêu điểm nằm trong khung).
- Giữ định danh kỹ thuật trong mã. Chú thích và tên test bằng tiếng Việt.
- Chạy `prettier --write` cho mọi tệp sửa; eslint sạch trên các tệp sửa; `npx tsc --noEmit` sạch.
- Mỗi Task một commit `feat(giao-dien): …` hoặc `refactor(giao-dien): …`, kết thúc bằng dòng `Co-Authored-By`.

## Review Focus

1. Trợ lý gõ chữ: câu trả lời của lượt mới nhất phải dùng số căn **sau khi** bộ lọc mới đã tải xong, không phải số của lượt trước.
2. Câu hỏi đi vào từ Trang chủ (`/tin-dang?q=…`) phải hiện thành lượt đầu tiên.
3. Đóng khung KiGi bằng mọi cách (X, Esc, bấm ra ngoài, chuyển trang) đều gọi `voice.stop()` đúng một lần.
4. Đồng hồ phiên không âm, không chạy khi chưa có `expiresAt`.
5. Trang chi tiết tin hiển thị khối chi phí y như trước khi tách thành phần.
6. Không trang nào tràn ngang ở 375 px.

---

### Task 1: Hàm thuần cho câu trả lời trợ lý, đồng hồ phiên và thẻ chi phí

**Files:**
- Create: `quanly-tai-san/src/lib/assistantReply.ts` + `assistantReply.test.ts`
- Create: `quanly-tai-san/src/lib/voice/countdown.ts` + `countdown.test.ts`
- Create: `quanly-tai-san/src/lib/costBreakdown.ts` + `costBreakdown.test.ts`

**Interfaces:**
- `assistantReply(count: number | null, unrecognized: string[]): string`
  - `count === null` → `"Đang tìm…"`.
  - `count > 0` → `"Có {count} căn khớp."`, có phần chưa hiểu thì nối thêm `" Mình chưa áp dụng được: a; b."`.
  - `count === 0` → `"Chưa có căn nào khớp. Thử bỏ bớt một điều kiện ở dưới."` (cũng nối phần chưa hiểu).
- `remaining(expiresAt: string | null, now: number): { text: string; warn: boolean } | null`
  - null khi không có `expiresAt`. Dạng `"m:ss"`, không âm (hết giờ là `"0:00"`). `warn` khi còn dưới 60 giây.
- `fixedFees(terms): [string, number][]` — chuyển nguyên logic `khoanCoDinh` từ `TermsCard` (phí dịch vụ, gửi xe, internet; bỏ khoản 0/null).
- `usageFees(terms): string[]` — chuyển nguyên logic `theoMucDung`.
- `pickShowcase<T extends { price: number; totalMonthlyCost: number; thumbnailUrl: string | null }>(items: T[]): T | null` — tin có `totalMonthlyCost - price` lớn nhất và có ảnh; hoà thì lấy tin đứng trước; không tin nào có phí thì null.

- [ ] **Step 1: Viết test**, mỗi hàm đủ các nhánh ở trên. Thêm ca biên: `remaining` lúc đúng 60 giây (`warn` false), 59 giây (`warn` true), đã quá hạn (`"0:00"`).
- [ ] **Step 2:** `npx vitest run src/lib/assistantReply.test.ts src/lib/voice/countdown.test.ts src/lib/costBreakdown.test.ts`. Expected: FAIL (chưa có mô-đun).
- [ ] **Step 3: Cài đặt** ba mô-đun.
- [ ] **Step 4:** chạy lại. Expected: PASS.
- [ ] **Step 5: Commit** `feat(giao-dien): hàm dựng câu trả lời trợ lý, đồng hồ phiên KiGi và chọn tin cho thẻ chi phí`.

### Task 2: Tách khối "Mỗi tháng bạn trả" thành thành phần dùng chung

**Files:**
- Create: `quanly-tai-san/src/components/listing-detail/CostBreakdown.tsx`
- Modify: `quanly-tai-san/src/routes/tin-dang.$slug.tsx` (`TermsCard`)

**Interfaces:**
- `CostBreakdown({ price, totalMonthlyCost, terms, compact? }: …)` vẽ đúng khối hiện có: giá thuê, `+ khoản cố định`, "Tổng cố định", dòng "Chưa gồm …" hoặc "Chủ tin chưa khai giá điện và nước". `compact` thu nhỏ cỡ chữ và lề cho Trang chủ.
- `TermsCard` dùng `fixedFees`/`usageFees` và `CostBreakdown`; phần điều kiện thuê bên dưới giữ nguyên.

- [ ] **Step 1:** tách thành phần, không đổi chữ hay kiểu.
- [ ] **Step 2:** `npx tsc --noEmit`, `npx vitest run`. Mở một tin có phí ở 1366 px và so ảnh trước/sau: khối phải giống hệt.
- [ ] **Step 3: Commit** `refactor(giao-dien): tách khối chi phí mỗi tháng thành thành phần dùng chung`.

### Task 3: Trang chủ bớt mẫu trang trí

**Files:**
- Modify: `quanly-tai-san/src/routes/index.tsx`

Theo bảng ở mục 1 của spec:
- **`Hero`:**
  - bỏ nhãn ✨ và hai lớp nền;
  - tiêu đề một màu: "Thuê nhà, biết trước mỗi tháng trả bao nhiêu.";
  - tab "Mô tả bằng lời" / "Theo khu vực", nút "Tìm", bỏ mọi icon `Sparkles`;
  - placeholder "Phòng trọ dưới 5 triệu ở Bình Thạnh, nuôi được mèo".
- **`LiveStats`** → một dòng chữ nhỏ: "{n} tin đang hiển thị ở {m} quận" (bỏ số tin 3D). Bỏ `Stat`.
- **`HeroShowcase`:**
  - giữ query cũ (`type: 2, pageSize: 12`) và chọn tin bằng `pickShowcase`;
  - gọi `listingsApi.detail(slug)` lấy `terms`;
  - vẽ thẻ gồm ảnh nhỏ, tiêu đề tin, `CostBreakdown compact`, bấm vào mở tin;
  - không có tin phù hợp thì không vẽ gì, cột trái chiếm hết chiều rộng.
- **`PropertyTypes`:** bỏ vòng tròn nền của icon.
- **`Showcase3D`:** bỏ nhãn "Mô hình 3D" và nền chuyển màu.
- **`HotAreas`:** đổi thẻ xếp hạng có thanh tiến độ thành danh sách liên kết hai cột "Tên quận · tỉnh … N tin".
- **Khối "Không muốn tự lục tìm?":** bỏ nhãn; 6 thẻ số thành danh sách dòng.
- **`WhyKgs`:** bỏ 3 thẻ đặc điểm; giữ hai `ToolLink` (Định giá, Chỉ số giá) thành một hàng, tiêu đề "Công cụ tra cứu".
- **`SiteFooter`:** "Tìm nhà theo tổng chi phí."
- **Lời văn:** rà toàn tệp, thay các dấu "—" trong chữ hiển thị bằng câu ngắn hoặc dấu phẩy.

- [ ] **Step 1:** sửa theo danh sách trên; xoá import không còn dùng.
- [ ] **Step 2:** `npx tsc --noEmit`, eslint tệp này. Xem trình duyệt ở 1366 px và 375 px: không tràn ngang, thẻ chi phí đúng số của tin đó (đối chiếu trang chi tiết).
- [ ] **Step 3: Commit** `feat(giao-dien): trang chủ bớt mẫu trang trí, thẻ tách chi phí của một tin thật`.

### Task 4: Trợ lý gõ chữ có lượt hội thoại

**Files:**
- Modify: `quanly-tai-san/src/components/public/AssistantBar.tsx`
- Modify: `quanly-tai-san/src/routes/tin-dang.index.tsx` (truyền thêm props)

**Interfaces:**
- Props mới của `AssistantBar`:
  - `count: number | null` — `null` khi danh sách đang tải;
  - `firstQuestion?: string` — câu `q` đi vào từ Trang chủ.
- State trong bar: `turns: { question: string; unrecognized: string[]; count: number | null }[]`.
  - Gửi thành công → thêm lượt với `count: null`.
  - Lượt cuối lấy `count` hiện tại từ props.
  - Khi thêm lượt mới, lượt cũ chốt số đang có.
- `onReset` xoá `turns`.

Giao diện:
- Lượt cuối luôn hiện: bong bóng phải "Bạn", dòng trả lời `assistantReply(...)`.
- Lượt cũ thu gọn sau nút "Xem N lượt trước".
- Bỏ khối chip "Trợ lý hiểu là". Chip neo vị trí và chip "ưu tiên" chuyển sang hàng chip bộ lọc của trang, có kiểu viền riêng; gỡ được như chip khác (gỡ neo = bỏ `anchor`, gỡ ưu tiên = bỏ mục đó khỏi `preferences`).
- Dòng giải thích 11 px chuyển thành `Tooltip` trên biểu tượng (i) cạnh hàng chip.
- Bỏ icon `Sparkles`. Placeholder "Ví dụ: rẻ hơn chút, đổi sang Quận 3".
- Khối "không có kết quả" không lặp chip nữa, chỉ ghi "Gỡ bớt điều kiện ở hàng chip phía trên".

- [ ] **Step 1:** cài đặt.
- [ ] **Step 2:** tsc, eslint. Trình duyệt:
  - vào `/tin-dang?q=…` từ Trang chủ, thấy lượt đầu;
  - hỏi tiếp một lượt, số căn đổi đúng sau khi tải;
  - "Xem 1 lượt trước" mở ra số cũ;
  - điều kiện chỉ hiện một lần;
  - "Làm lại" xoá lịch sử.
- [ ] **Step 3: Commit** `feat(giao-dien): trợ lý tìm nhà hiện lượt hỏi và câu trả lời, điều kiện chỉ hiện một lần`.

### Task 5: `useGeminiLive` gom lượt hội thoại và trả `expiresAt`

**Files:**
- Modify: `quanly-tai-san/src/lib/voice/useGeminiLive.ts`
- Test: `quanly-tai-san/src/lib/voice/useGeminiLive.test.ts`

**Interfaces:**
- Hook trả thêm:
  - `turns: { who: "kigi" | "ban"; text: string }[]` — chỉ trong bộ nhớ, `start()` xoá;
  - `expiresAt: string | null` — lấy từ `voiceApi.session()`, `stop()` đặt lại null.
- Chốt lượt:
  - lời người dùng: khi `endTurn` có `heardSpeech` và `userText` không rỗng, đẩy `{ who: "ban", text }` rồi xoá `userText`;
  - lời KiGi: khi `turnComplete` (hoặc bị ngắt `interrupted`) và `agentText` không rỗng, đẩy `{ who: "kigi", text }`.
- `userText`/`agentText` giữ vai trò câu đang nói dở.

- [ ] **Step 1: Viết test** theo mock sẵn có của tệp test:
  - `GomLuot_NguoiDungRoiKiGi`: nhận `inputTranscription` → kết thúc lượt → `outputTranscription` → `turnComplete` → `turns` có hai phần tử đúng thứ tự, `userText`/`agentText` rỗng.
  - `NgatLoi_VanChotCauKiGiDangNoi`.
  - `BatDauLai_XoaLichSu`.
  - `ExpiresAt_CoSauKhiNhanPhien_NullSauKhiDung`.
- [ ] **Step 2:** `npx vitest run src/lib/voice/useGeminiLive.test.ts`. Expected: FAIL.
- [ ] **Step 3:** cài đặt. Chú ý dùng ref để đọc `userText`/`agentText` hiện tại trong `endTurn`/`onMessage` (state trong closure có thể cũ).
- [ ] **Step 4:** chạy lại, cả bộ `npx vitest run` xanh.
- [ ] **Step 5: Commit** `feat(giong-noi): KiGi giữ lịch sử lượt nói và thời điểm hết phiên`.

### Task 6: Khung KiGi riêng

**Files:**
- Modify: `quanly-tai-san/src/components/voice/VoiceAssistant.tsx`
- Có thể tạo: `quanly-tai-san/src/components/voice/KiGiPanel.tsx` (phần thân khung)
- Modify (nhỏ): `quanly-tai-san/src/components/voice/KiGiMascot.tsx` nếu cần cỡ nhỏ

Giao diện:
- **Ở Trang chủ:** chỉ còn nút "Nói với KiGi" (giữ điều kiện ẩn khi trình duyệt không hỗ trợ hoặc API tắt).
- **Mở khung:**
  - bấm nút mở khung và gọi `begin()`;
  - `useViewportKind`/`use-mobile` chọn `Dialog` (máy tính, rộng 480 px) hay `Drawer` (điện thoại, cao 85vh).
- **Đóng khung:** `onOpenChange(false)` → `voice.stop()` một lần (đánh dấu bằng ref).
- **Đầu khung:** linh vật cỡ 28, "KiGi", đồng hồ `remaining(voice.expiresAt, now)` cập nhật mỗi giây (màu cảnh báo khi `warn`), nút đóng.
- **Thân khung:**
  - lịch sử `voice.turns` dạng bong bóng (KiGi trái, Bạn phải);
  - câu đang nói dở (`agentText`/`userText`) hiện mờ ở cuối;
  - tự cuộn xuống khi có lượt mới;
  - thẻ "KiGi đã hiểu" với chip `payload.dieu_kien_da_hieu`.
- **Điều khiển:**
  - nút micro tròn 64 px ở giữa, gọi `voice.talk`;
  - vòng viền theo trạng thái: đang nghe → độ dày/độ mờ theo `voice.level`; đang nghĩ → ba chấm; đang nói → sóng nhẹ; tắt hiệu ứng khi giảm chuyển động;
  - nhãn `TALK_LABEL` bên dưới.
- **Chân khung:**
  - "Xem N căn" (nút chính, chỉ khi `so_can > 0`);
  - "Đăng nhu cầu này" (nút phụ, khi có payload);
  - dòng "Giọng nói được xử lý bởi Google Gemini".
- **Khi lỗi:** câu `voiceErrorText` thành bong bóng KiGi, kèm nút "Gõ thay" (đóng khung + `focusTyping()`) và nút "Nói lại". `mic-denied` giữ cách cũ.

- [ ] **Step 1:** cài đặt.
- [ ] **Step 2:** tsc, eslint, `npx vitest run`. Trình duyệt ở 1366 px và 375 px:
  - mở/đóng bằng X, Esc, bấm ra ngoài; mỗi lần đóng chỉ một báo cáo phiên (xem `/api/admin/voice-usage` số phiên/báo cáo);
  - tiêu điểm nằm trong khung.
- [ ] **Step 3: Commit** `feat(giong-noi): KiGi mở trong khung riêng với lịch sử, nút micro lớn và đồng hồ phiên`.

## Kiểm tra cuối

- [ ] `npx vitest run`, `npx tsc --noEmit`, eslint các tệp đã sửa: sạch.
- [ ] Trình duyệt, 1366 px và 375 px:
  - Trang chủ, `/tin-dang` với trợ lý, một trang chi tiết tin;
  - đo `scrollWidth` bằng chiều rộng màn hình.
- [ ] Một phiên KiGi thật ở máy (tốn một lượt Gemini): lịch sử đúng thứ tự, đồng hồ chạy, "Xem N căn" mở đúng bộ lọc.
- [ ] Review độc lập toàn bộ thay đổi theo mục Review Focus. Sửa xong mới hỏi người dùng việc gộp sang `final_bctn_bigfortune` và đẩy lên.
