namespace kgs_api.Dtos
{
    /// <summary>Tóm tắt một phiên KiGi, trình duyệt gửi một lần khi phiên kết thúc.
    /// <paramref name="Error"/>: mã lỗi phía trình duyệt nếu phiên dừng vì lỗi.</summary>
    public sealed record VoiceSessionReport(int DurationSeconds, int Turns, int ToolCalls, long TotalTokens, string? Error);
}
