namespace kgs_api.Dtos
{
    /// <summary>Tóm tắt một phiên KiGi, trình duyệt gửi một lần khi phiên kết thúc.
    /// <paramref name="Error"/>: mã lỗi phía trình duyệt nếu phiên dừng vì lỗi.</summary>
    public sealed record VoiceSessionReport(int DurationSeconds, int Turns, int ToolCalls, long TotalTokens, string? Error);

    /// <summary>Số liệu một khoảng thời gian. <paramref name="Sessions"/> chỉ đếm phiên mở được;
    /// phút và token chỉ có ở phiên đã gửi tóm tắt.</summary>
    public sealed record VoiceUsagePeriod(int Sessions, int Minutes, long Tokens, int GeminiQuota, int GeminiErrors, int RateLimited);

    /// <summary>Một ngày theo giờ Việt Nam, <paramref name="Date"/> dạng yyyy-MM-dd.</summary>
    public sealed record VoiceUsageDay(string Date, int Sessions, long Tokens);

    /// <summary>Thẻ "Trợ lý giọng nói KiGi" trên trang Tổng quan quản trị. <paramref name="Daily"/>:
    /// đủ 14 ngày, cũ → mới. Giới hạn null khi chưa cấu hình.</summary>
    public sealed record VoiceUsageDto(
        VoiceUsagePeriod Today, VoiceUsagePeriod Last7Days, List<VoiceUsageDay> Daily,
        int? DailySessionLimit, long? DailyTokenLimit, DateTime? LastQuotaErrorAt, DateTime? TrackingSince);
}
