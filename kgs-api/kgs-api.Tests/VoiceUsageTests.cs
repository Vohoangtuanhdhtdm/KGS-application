using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;
using kgs_api.Services.Voice;
using Microsoft.Extensions.Caching.Memory;

namespace kgs_api.Tests;

/// <summary>Theo dõi hạn mức Gemini của KiGi: nhận tóm tắt phiên từ trình duyệt và gom số liệu
/// cho trang quản trị.</summary>
public class VoiceUsageTests
{
    private static readonly DateTime Now = new(2026, 12, 13, 10, 0, 0, DateTimeKind.Utc);
    private const int SessionMinutes = 3;

    private static VoiceSessionLog Log(VoiceSessionOutcome outcome = VoiceSessionOutcome.Started) =>
        new() { CreatedAt = Now.AddMinutes(-2), Outcome = outcome };

    private static VoiceSessionReport Report(
        int duration = 120, int turns = 4, int tools = 3, long tokens = 50_000, string? error = null) =>
        new(duration, turns, tools, tokens, error);

    // -------------------- Nhận tóm tắt phiên --------------------

    [Fact]
    public void HopLe_DuocNhan() =>
        Assert.True(VoiceUsage.CanAccept(Log(), Report(), Now, SessionMinutes));

    [Fact]
    public void DaBaoCao_BiBo()
    {
        var log = Log();
        log.ReportedAt = Now.AddMinutes(-1);
        Assert.False(VoiceUsage.CanAccept(log, Report(), Now, SessionMinutes));
    }

    [Fact]
    public void PhienKhongMoDuoc_BiBo() =>
        Assert.False(VoiceUsage.CanAccept(Log(VoiceSessionOutcome.GeminiQuota), Report(), Now, SessionMinutes));

    [Fact]
    public void QuaHan_BiBo()
    {
        var log = Log();
        log.CreatedAt = Now.AddMinutes(-(SessionMinutes + 10) - 1);
        Assert.False(VoiceUsage.CanAccept(log, Report(), Now, SessionMinutes));
    }

    [Theory]
    [InlineData(SessionMinutes * 60 + 61, 4, 3, 50_000L)]   // thời lượng quá một phiên
    [InlineData(-1, 4, 3, 50_000L)]
    [InlineData(120, -1, 3, 50_000L)]
    [InlineData(120, 4, -1, 50_000L)]
    [InlineData(120, 4, 3, -1L)]
    [InlineData(120, 4, 3, 5_000_001L)]                     // token vô lý
    [InlineData(120, 201, 3, 50_000L)]                      // lượt nói vô lý
    public void ThoiLuongQuaPhien_BiBo(int duration, int turns, int tools, long tokens) =>
        Assert.False(VoiceUsage.CanAccept(Log(), Report(duration, turns, tools, tokens), Now, SessionMinutes));

    [Fact]
    public void LoiLa_DuocBoQua()
    {
        Assert.True(VoiceUsage.CanAccept(Log(), Report(error: "abc"), Now, SessionMinutes));
        Assert.Null(VoiceUsage.CleanError("abc"));
        Assert.Null(VoiceUsage.CleanError(null));
        Assert.Equal("quota", VoiceUsage.CleanError("quota"));
        Assert.Equal("mic-denied", VoiceUsage.CleanError("mic-denied"));
        Assert.Equal("unavailable", VoiceUsage.CleanError("unavailable"));
        Assert.Equal("network", VoiceUsage.CleanError("network"));
    }

    // -------------------- Đọc thân báo cáo --------------------

    [Fact]
    public async Task ThanBaoCao_VuaDuGioiHan_DocDuoc()
    {
        var body = new MemoryStream(new byte[1024]);
        var read = await VoiceUsage.ReadLimitedAsync(body, 1024, CancellationToken.None);
        Assert.NotNull(read);
        Assert.Equal(1024, read!.Length);
    }

    [Fact]
    public async Task ThanBaoCao_QuaGioiHan_BiBo_KeCaKhiKhongCoContentLength()
    {
        // Yêu cầu chunked không có Content-Length: chỉ đếm byte thật mới chặn được.
        var body = new MemoryStream(new byte[1025]);
        Assert.Null(await VoiceUsage.ReadLimitedAsync(body, 1024, CancellationToken.None));
    }

    // -------------------- Lần bị bộ giới hạn chặn --------------------

    [Fact]
    public void BiChan_MoiNguoiChiGhiMotLanTrongMotPhut()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());

        // Một script dội yêu cầu không được biến mỗi lần bị 429 thành một lệnh INSERT.
        Assert.True(VoiceUsage.ShouldRecordRateLimited(cache, "ip:1.2.3.4"));
        Assert.False(VoiceUsage.ShouldRecordRateLimited(cache, "ip:1.2.3.4"));
        Assert.False(VoiceUsage.ShouldRecordRateLimited(cache, "ip:1.2.3.4"));
        // Người khác vẫn được ghi.
        Assert.True(VoiceUsage.ShouldRecordRateLimited(cache, "u:abc"));
    }

    // -------------------- Số liệu cho quản trị --------------------
    // Now = 13/12/2026 10:00 UTC = 17:00 giờ Việt Nam.

    private static VoiceSessionLog At(DateTime utc, VoiceSessionOutcome outcome = VoiceSessionOutcome.Started,
        int? seconds = null, long? tokens = null) =>
        new() { CreatedAt = utc, Outcome = outcome, DurationSeconds = seconds, TotalTokens = tokens };

    private static VoiceUsageDto Summarize(params VoiceSessionLog[] rows) =>
        VoiceUsage.Summarize(rows, Now, null, null, null, null);

    [Fact]
    public void NgayTheoGioVietNam()
    {
        var r = Summarize(
            At(new DateTime(2026, 12, 12, 17, 30, 0, DateTimeKind.Utc)),   // 00:30 VN 13/12
            At(new DateTime(2026, 12, 12, 16, 30, 0, DateTimeKind.Utc)));  // 23:30 VN 12/12

        Assert.Equal(1, r.Today.Sessions);
        Assert.Equal(1, r.Daily.Single(d => d.Date == "2026-12-12").Sessions);
        Assert.Equal(1, r.Daily.Single(d => d.Date == "2026-12-13").Sessions);
    }

    [Fact]
    public void Daily_Du14Ngay()
    {
        var r = Summarize();

        Assert.Equal(14, r.Daily.Count);
        Assert.Equal("2026-11-30", r.Daily[0].Date);
        Assert.Equal("2026-12-13", r.Daily[^1].Date);
        Assert.All(r.Daily, d => Assert.Equal(0, d.Sessions));
        Assert.Equal(new VoiceUsagePeriod(0, 0, 0, 0, 0, 0), r.Today);
    }

    [Fact]
    public void DemTheoKetQua()
    {
        var r = Summarize(
            At(Now.AddHours(-1), seconds: 90, tokens: 40_000),
            At(Now.AddHours(-2), seconds: 30, tokens: 10_000),
            At(Now.AddHours(-3)),                                          // chưa báo cáo
            At(Now.AddHours(-4), VoiceSessionOutcome.GeminiQuota),
            At(Now.AddHours(-5), VoiceSessionOutcome.RateLimited),
            At(Now.AddHours(-6), VoiceSessionOutcome.RateLimited));

        Assert.Equal(new VoiceUsagePeriod(3, 2, 50_000, 1, 0, 2), r.Today);
        Assert.Equal(3, r.Daily[^1].Sessions);
        Assert.Equal(50_000, r.Daily[^1].Tokens);
    }

    [Fact]
    public void Last7Days_GomHomNayVa6NgayTruoc()
    {
        var r = Summarize(
            At(Now),
            At(Now.AddDays(-6), VoiceSessionOutcome.GeminiError),
            At(Now.AddDays(-7)));                                          // ngày thứ 8: không tính

        Assert.Equal(1, r.Last7Days.Sessions);
        Assert.Equal(1, r.Last7Days.GeminiErrors);
        Assert.Equal(2, r.Daily.Sum(d => d.Sessions));
    }

    [Fact]
    public void ChuyenTiepGioiHanVaMocThoiGian()
    {
        var quota = new DateTime(2026, 12, 1, 3, 0, 0, DateTimeKind.Utc);
        var since = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        var r = VoiceUsage.Summarize([], Now, 40, 1_000_000, quota, since);

        Assert.Equal(40, r.DailySessionLimit);
        Assert.Equal(1_000_000, r.DailyTokenLimit);
        Assert.Equal(quota, r.LastQuotaErrorAt);
        Assert.Equal(since, r.TrackingSince);
    }
}
