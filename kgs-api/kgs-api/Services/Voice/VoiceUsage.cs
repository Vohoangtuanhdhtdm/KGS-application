using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;

namespace kgs_api.Services.Voice
{
    /// <summary>Hàm thuần cho nhật ký hạn mức giọng nói: kiểm tra tóm tắt phiên trình duyệt gửi lên.
    ///
    /// Endpoint nhận tóm tắt mở cho khách (KiGi không cần đăng nhập), nên ai cũng gửi được. Không
    /// chặn được người cố tình gửi số giả trong giới hạn hợp lý — nhưng chặn được số vô lý và gửi
    /// lặp, đủ để trang quản trị không bị một yêu cầu bậy làm hỏng biểu đồ.</summary>
    public static class VoiceUsage
    {
        /// <summary>Báo cáo phải tới trong khoảng này sau khi xin phiên (thời lượng phiên + dư).</summary>
        private const int ReportGraceMinutes = 10;
        private const int MaxTurns = 200;
        private const int MaxToolCalls = 200;
        private const long MaxTokens = 5_000_000;

        private static readonly HashSet<string> KnownErrors = ["mic-denied", "unavailable", "quota", "network"];

        public static bool CanAccept(VoiceSessionLog log, VoiceSessionReport r, DateTime nowUtc, int sessionMinutes)
        {
            if (log.Outcome != VoiceSessionOutcome.Started || log.ReportedAt is not null) return false;
            if (nowUtc - log.CreatedAt > TimeSpan.FromMinutes(sessionMinutes + ReportGraceMinutes)) return false;

            return r.DurationSeconds >= 0 && r.DurationSeconds <= sessionMinutes * 60 + 60
                && r.Turns >= 0 && r.Turns <= MaxTurns
                && r.ToolCalls >= 0 && r.ToolCalls <= MaxToolCalls
                && r.TotalTokens >= 0 && r.TotalTokens <= MaxTokens;
        }

        /// <summary>Chỉ giữ mã lỗi đã biết; chuỗi lạ bỏ đi chứ không làm hỏng cả báo cáo.</summary>
        public static string? CleanError(string? error) =>
            error is not null && KnownErrors.Contains(error) ? error : null;
    }
}
