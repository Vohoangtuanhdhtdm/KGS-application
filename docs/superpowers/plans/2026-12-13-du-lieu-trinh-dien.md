# Làm lại bộ dữ liệu trình diễn — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Bộ dữ liệu trình diễn (`ShowcaseSeeder`) cho ra ~150 tin phân bổ đều, không tin công khai/nhu cầu nào hết hạn trước buổi bảo vệ 30/12.

**Architecture:** Đưa các quyết định "tin thứ idx nằm ở đâu, trạng thái gì, đăng bao lâu trước" thành hàm thuần trong `ShowcaseCatalog`, để test kiểm phân bổ mà không cần cơ sở dữ liệu; `ShowcaseSeeder` gọi lại đúng các hàm đó. Sau đó chỉnh `Specs` cho đạt phân bổ.

**Tech Stack:** .NET 8, xUnit (`kgs-api/kgs-api.Tests`), PostgreSQL 18 (máy dev).

**Spec:** `docs/superpowers/specs/2026-12-13-du-lieu-trinh-dien-design.md`

## Global Constraints

- Không đổi giá/công thức giá (`Price`, `UnitPrice`), địa điểm (`Places`), tài khoản (`People`), toà nhà (`Buildings`), mẫu tiêu đề/mô tả, các kịch bản nhu cầu/lời mời/báo vi phạm.
- Không đổi `ListingExpiryJob` (60 ngày) hay `DemandExpiry` (30 ngày).
- Không đụng `SeedCorpusController`.
- Ngày đăng tin nguyên căn: 1–35 ngày trước lúc tạo. Căn toà nhà giữ 1–25.
- Hạn nhu cầu mở cho chủ nhà: 4–30 ngày kể từ lúc tạo.
- Trạng thái tin nguyên căn, mỗi 40 tin: 2 chờ duyệt, 1 nháp, 1 cần sửa, 1 bị từ chối, 2 đã đóng, còn lại đã duyệt.
- Mục tiêu tổng (gồm cả căn toà nhà): ~150 tin, ~120 công khai, bán/thuê công khai ≈ 45/55, TP.HCM ~55%, Hà Nội ~20%, Bình Dương ~13%, Đà Nẵng ~12%, mỗi quận trong `Places` ≥ 2 tin công khai.
- Chuỗi hiển thị tiếng Việt; tên test theo kiểu sẵn có (`TenTiengViet_KhongDau`).

## Review Focus

1. Thứ tự lấy số ngẫu nhiên trong `BuildListing`: dời `PublishedAt` sang hàm thuần không được làm lệch số lần gọi `rnd` theo kiểu làm hỏng nội dung (lệch là chấp nhận được, miễn dữ liệu vẫn hợp lệ) — test hiện có phải vẫn xanh.
2. Tin `Closed` vẫn đủ các lý do đóng (TakenViaKgs, TakenElsewhere, Withdrawn, Expired) dù chu kỳ đổi từ 20 sang 40 → test ở Task 1.
3. `NearPriceDemands` và `khoaPicks/maiPicks/huyPicks` chọn tin theo điều kiện động (giá ≤ 3 triệu, quận…) — sau khi đổi `Specs` vẫn phải tìm thấy tin → kiểm ở Task 3 bằng SQL.
4. Tin bị đẩy (`BumpedAt`) và tin đã đóng không được rơi ra ngoài khoảng ngày hợp lệ (ClosedAt sau PublishedAt) → kiểm ở Task 3.
5. Nhu cầu mở phải có khu vực (`DemandExpiry`: không có khu vực thì không mở) — không đổi, chỉ kiểm lại số nhu cầu mở ở Task 3.

---

### Task 1: Hàm thuần cho trạng thái, ngày đăng, hạn nhu cầu

**Files:**
- Modify: `kgs-api/kgs-api/Services/Seeding/ShowcaseCatalog.cs`
- Modify: `kgs-api/kgs-api/Services/Seeding/ShowcaseSeeder.cs` (xoá `StatusFor` riêng; dòng `PublishedAt` của tin nguyên căn; dòng `DiscoverableUntil`)
- Test: `kgs-api/kgs-api.Tests/ShowcaseCatalogTests.cs`

**Interfaces:**
- Produces (trong `ShowcaseCatalog`):
  - `public static ListingStatus StatusFor(int idx)` — chu kỳ 40: `3, 23` → Pending; `11` → Draft; `13` → ChangesRequested; `35` → Rejected; `19, 39` → Closed; còn lại Approved.
  - `public static ListingCloseReason CloseReasonFor(int idx)` — chỉ gọi khi Closed; xoay vòng theo số thứ tự tin đóng `(idx / 20)` qua TakenViaKgs, TakenViaKgs, TakenElsewhere, Withdrawn, Expired.
  - `public static int PublishedDaysAgo(int idx)` — trả 1..35, tất định (gợi ý `1 + idx * 13 % 35`).
  - `public static int DemandOpenDays(int index)` — trả 4..30, tất định (gợi ý `4 + index * 7 % 27`).

- [ ] **Step 1: Viết test hỏng**

```csharp
[Fact]
public void TrangThai_MoiBonMuoiTin()
{
    var s = Enumerable.Range(0, 40).Select(ShowcaseCatalog.StatusFor).ToList();
    Assert.Equal(2, s.Count(x => x == ListingStatus.Pending));
    Assert.Equal(1, s.Count(x => x == ListingStatus.Draft));
    Assert.Equal(1, s.Count(x => x == ListingStatus.ChangesRequested));
    Assert.Equal(1, s.Count(x => x == ListingStatus.Rejected));
    Assert.Equal(2, s.Count(x => x == ListingStatus.Closed));
    Assert.Equal(33, s.Count(x => x == ListingStatus.Approved));
}

[Fact]
public void TinDong_DuCacLyDo()
{
    var reasons = Enumerable.Range(0, 200).Where(i => ShowcaseCatalog.StatusFor(i) == ListingStatus.Closed)
        .Select(ShowcaseCatalog.CloseReasonFor).ToHashSet();
    Assert.Superset(new HashSet<ListingCloseReason> { ListingCloseReason.TakenViaKgs, ListingCloseReason.TakenElsewhere,
        ListingCloseReason.Withdrawn, ListingCloseReason.Expired }, reasons);
}

[Fact]
public void NgayDang_KhongHetHanTruocBuoiBaoVe()
    => Assert.All(Enumerable.Range(0, 300), i => Assert.InRange(ShowcaseCatalog.PublishedDaysAgo(i), 1, 35));

[Fact]
public void HanNhuCau_TrongMotThang()
{
    var d = Enumerable.Range(0, 60).Select(ShowcaseCatalog.DemandOpenDays).ToList();
    Assert.All(d, x => Assert.InRange(x, 4, 30));
    Assert.Contains(d, x => x <= 7);   // còn ca "sắp hết hạn" để trình diễn Gia hạn
}
```

- [ ] **Step 2: Chạy, thấy hỏng**

Run: `dotnet test kgs-api/kgs-api.Tests --filter "FullyQualifiedName~ShowcaseCatalogTests"`
Expected: FAIL biên dịch — `StatusFor`, `CloseReasonFor`, `PublishedDaysAgo`, `DemandOpenDays` chưa có trên `ShowcaseCatalog`.

- [ ] **Step 3: Cài đặt bốn hàm trong `ShowcaseCatalog`, cho `ShowcaseSeeder` dùng chúng**

Seeder: `Status = StatusFor(idx)`; `CloseReason = status == Closed ? CloseReasonFor(idx) : null`; `PublishedAt = … now.AddDays(-PublishedDaysAgo(idx)).AddHours(-rnd.Next(0, 20))`; `DiscoverableUntil = d.Discoverable ? now.AddDays(DemandOpenDays(index)) : null`. Giữ nguyên lời chú thích giải thích, sửa số ngày trong chú thích cho khớp.

- [ ] **Step 4: Chạy toàn bộ test, thấy xanh**

Run: `dotnet test kgs-api/kgs-api.Tests`
Expected: PASS toàn bộ.

- [ ] **Step 5: Commit**

```bash
git add kgs-api/kgs-api/Services/Seeding kgs-api/kgs-api.Tests/ShowcaseCatalogTests.cs
git commit -m "fix(seed): tin và nhu cầu trình diễn không hết hạn trước buổi bảo vệ"
```

### Task 2: Bố trí tin theo địa điểm và cân lại `Specs`

**Files:**
- Modify: `kgs-api/kgs-api/Services/Seeding/ShowcaseCatalog.cs`
- Modify: `kgs-api/kgs-api/Services/Seeding/ShowcaseSeeder.cs` (vòng `foreach (var spec in Specs)` dùng `Layout()`)
- Test: `kgs-api/kgs-api.Tests/ShowcaseCatalogTests.cs`

**Interfaces:**
- Consumes: `StatusFor(int)` từ Task 1.
- Produces: `public static IEnumerable<(Spec Spec, Place Place, int I, int Idx)> Layout()` — đúng thứ tự seeder đang duyệt: theo `Specs`, `i` từ 0 tới `Count-1`, `Place = Places[spec.Places[i % spec.Places.Length]]`, `Idx` tăng liên tục.

Căn toà nhà (~45 tin, ~30 công khai, gần như toàn tin thuê; công khai theo tỉnh xấp xỉ HCM 9, HN 6, BD 3, ĐN 10) không nằm trong `Layout()`; ngưỡng test dưới đây đã trừ phần đó để tổng đạt mục tiêu của spec.

- [ ] **Step 1: Viết test hỏng**

```csharp
private static List<(ShowcaseCatalog.Spec Spec, ShowcaseCatalog.Place Place, int I, int Idx)> Public()
    => ShowcaseCatalog.Layout().Where(x => ShowcaseCatalog.StatusFor(x.Idx) == ListingStatus.Approved).ToList();

[Fact]
public void PhanBo_SoLuongVaBanThue()
{
    Assert.InRange(ShowcaseCatalog.Layout().Count(), 100, 115);
    var pub = Public();
    var sale = pub.Count(x => x.Spec.Mode == ListingType.Sale) / (double)pub.Count;
    Assert.InRange(sale, 0.52, 0.65);   // cộng ~30 căn thuê của toà nhà → ~45% toàn trang
}

[Fact]
public void PhanBo_TheoTinhThanh()
{
    var pub = Public();
    double Share(string city) => pub.Count(x => x.Place.City == city) / (double)pub.Count;
    Assert.InRange(Share("Thành phố Hồ Chí Minh"), 0.58, 0.70);
    Assert.InRange(Share("Thành phố Hà Nội"), 0.16, 0.24);
    Assert.InRange(Share("Tỉnh Bình Dương"), 0.10, 0.17);
    Assert.InRange(Share("Thành phố Đà Nẵng"), 0.04, 0.10);
}

[Fact]
public void PhanBo_MoiQuanItNhatHaiTinCongKhai()
{
    var pub = Public();
    foreach (var district in ShowcaseCatalog.Places.Select(p => (p.City, p.District)).Distinct())
        Assert.True(pub.Count(x => x.Place.City == district.City && x.Place.District == district.District) >= 2,
            $"{district.District} ({district.City}) thiếu tin công khai");
}
```

- [ ] **Step 2: Chạy, thấy hỏng**

Run: `dotnet test kgs-api/kgs-api.Tests --filter "FullyQualifiedName~ShowcaseCatalogTests"`
Expected: FAIL biên dịch (`Layout` chưa có).

- [ ] **Step 3: Cài `Layout()`, cho seeder duyệt qua nó, rồi chạy lại test**

Expected: biên dịch được, các test `PhanBo_*` FAIL vì phân bổ hiện tại (121 tin, nghiêng thuê và TP.HCM).

- [ ] **Step 4: Chỉnh `Count` và mảng `Places` của từng `Spec` tới khi ba test `PhanBo_*` xanh**

Điểm xuất phát gợi ý (người làm tự cân): bán — căn hộ 16, nhà riêng 20, đất 14, biệt thự 5, shophouse 5, kho xưởng 3; thuê — phòng 16, căn hộ 8, nhà nguyên căn 5, biệt thự 2, shophouse 2, văn phòng 4, mặt bằng 5, kho 2. Hợp lẽ thường: kho xưởng ở Bình Chánh/Dĩ An/Thuận An/Bình Tân; biệt thự ở Thảo Điền/Phú Mỹ Hưng/An Phú/Mỹ An; phòng trọ gần trường, KCN. Không thêm/bớt địa điểm.

- [ ] **Step 5: Chạy toàn bộ test**

Run: `dotnet test kgs-api/kgs-api.Tests`
Expected: PASS toàn bộ (kể cả `MoiLoaiHinh_DeuCoTin`, `ThamChieu_DeuTonTai`).

- [ ] **Step 6: Commit**

```bash
git add kgs-api/kgs-api/Services/Seeding kgs-api/kgs-api.Tests/ShowcaseCatalogTests.cs
git commit -m "feat(seed): cân lại phân bổ tin trình diễn theo khu vực và bán/thuê"
```

### Task 3: Tạo lại ở máy dev và đo

**Files:** không sửa mã (nếu đo ra lệch → quay lại Task 2).

- [ ] **Step 1:** Chạy API dev (cấu hình `kgs-api` trong `.claude/launch.json`), đăng nhập tài khoản quản trị dev, gọi `POST https://localhost:<cổng>/api/dev/showcase`. Expected: 200, `Listings` ~150.
- [ ] **Step 2:** Đo bằng `psql` trên `kgs_db`:
  - tin công khai (Status=2) 110–130; tỉ lệ bán trong số đó 40–50%;
  - theo tỉnh trong tin công khai: HCM 50–60%, HN 16–24%, BD 10–16%, ĐN 9–15%;
  - mọi quận có trong `Places` ≥ 2 tin công khai;
  - `min(coalesce(BumpedAt, PublishedAt)) + 60 ngày` > 31/12/2026 (nếu tạo ngày X: ≥ X + 25 ngày);
  - không tin đóng nào có `ClosedAt < PublishedAt`;
  - số nhu cầu đang mở (`DiscoverableByOwners` và `DiscoverableUntil > now()`) ≥ 10;
  - lời hỏi thuê của khoa/mai/huy và hai nhu cầu "gần khớp theo giá" đều được tạo (đếm `ListingInquiries` ≥ 5, `SavedSearches` có tên trong `NearPriceDemands`).
- [ ] **Step 3:** Mở `/tin-dang` trên dev server, lọc thử vài quận (Quận 4, Sơn Trà, Thuận An) — có kết quả.
- [ ] **Step 4:** Đẩy hai commit lên `final_bctn_bigfortune` (chỉ khi người dùng đồng ý).

### Task 4 (vận hành, 26–27/12, cần người dùng đồng ý lúc làm): Đưa lên trang thật

Tạo lại ở máy dev (Task 3 Step 1) đúng ngày làm, rồi chạy script chép dữ liệu lên RDS (`chep-du-lieu.ps1`, đường hầm SSH như ngày 12/12). Kiểm tra `GET /api/listings/search?type=1|2` trên trang thật trả về số tin công khai khớp máy dev. Nhắc người dùng làm lại các thay đổi đã làm trên trang thật sau 12/12 (khoá admin@kgs.local).
