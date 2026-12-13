using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;
using kgs_api.Services.Voice;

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
}
