using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;
using Microsoft.Extensions.Caching.Memory;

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

        /// <summary>Giờ Việt Nam: UTC+7, không đổi giờ mùa hè.</summary>
        public static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

        /// <summary>Số ngày của biểu đồ trên trang quản trị.</summary>
        public const int ChartDays = 14;

        /// <summary>Ngày đầu tiên (giờ VN) của biểu đồ, đổi ra UTC — để truy vấn chỉ lấy đúng chừng ấy dòng.</summary>
        public static DateTime ChartStartUtc(DateTime nowUtc) =>
            DateTime.SpecifyKind((nowUtc + VietnamOffset).Date.AddDays(-(ChartDays - 1)) - VietnamOffset, DateTimeKind.Utc);

        public static VoiceUsageDto Summarize(
            IReadOnlyList<VoiceSessionLog> rows, DateTime nowUtc, int? sessionLimit, long? tokenLimit,
            DateTime? lastQuotaErrorAt, DateTime? trackingSince)
        {
            static DateTime VnDay(DateTime utc) => (utc + VietnamOffset).Date;
            var today = VnDay(nowUtc);

            VoiceUsagePeriod Period(DateTime fromDay)
            {
                var p = rows.Where(r => VnDay(r.CreatedAt) >= fromDay && VnDay(r.CreatedAt) <= today).ToList();
                var started = p.Where(r => r.Outcome == VoiceSessionOutcome.Started).ToList();
                return new VoiceUsagePeriod(
                    started.Count,
                    (int)Math.Round(started.Sum(r => r.DurationSeconds ?? 0) / 60.0, MidpointRounding.AwayFromZero),
                    started.Sum(r => r.TotalTokens ?? 0),
                    p.Count(r => r.Outcome == VoiceSessionOutcome.GeminiQuota),
                    p.Count(r => r.Outcome == VoiceSessionOutcome.GeminiError),
                    p.Count(r => r.Outcome == VoiceSessionOutcome.RateLimited));
            }

            var daily = Enumerable.Range(0, ChartDays)
                .Select(i => today.AddDays(i - (ChartDays - 1)))
                .Select(day =>
                {
                    var started = rows.Where(r => r.Outcome == VoiceSessionOutcome.Started && VnDay(r.CreatedAt) == day).ToList();
                    return new VoiceUsageDay(day.ToString("yyyy-MM-dd"), started.Count, started.Sum(r => r.TotalTokens ?? 0));
                })
                .ToList();

            return new VoiceUsageDto(
                Period(today), Period(today.AddDays(-6)), daily,
                sessionLimit, tokenLimit, lastQuotaErrorAt, trackingSince);
        }

        /// <summary>Mỗi người (theo khoá chia ngăn của bộ giới hạn) chỉ ghi lần bị chặn tối đa một lần
        /// mỗi khoảng này.</summary>
        public static readonly TimeSpan RateLimitedRecordInterval = TimeSpan.FromMinutes(1);

        /// <summary>Có ghi lần bị bộ giới hạn chặn này vào nhật ký không.
        ///
        /// Trả 429 phải rẻ: một script dội hàng nghìn yêu cầu mà mỗi lần đều INSERT thì chính bộ
        /// giới hạn thành chỗ đè CSDL. Ghi một lần mỗi phút cho mỗi người là đủ để quản trị viên
        /// thấy có ai đang bị chặn; số trên thẻ vì thế là số lần-theo-phút, không phải số yêu cầu.
        /// Khoá chỉ nằm trong bộ nhớ, không lưu xuống CSDL.</summary>
        public static bool ShouldRecordRateLimited(IMemoryCache cache, string partitionKey)
        {
            var key = $"voice-rate-limited:{partitionKey}";
            if (cache.TryGetValue(key, out _)) return false;
            cache.Set(key, true, RateLimitedRecordInterval);
            return true;
        }

        /// <summary>Đọc thân yêu cầu tối đa <paramref name="maxBytes"/> byte; dài hơn thì trả null.
        /// Đếm byte thật chứ không tin Content-Length — yêu cầu chunked không có trường đó.</summary>
        public static async Task<byte[]?> ReadLimitedAsync(Stream body, int maxBytes, CancellationToken ct)
        {
            var buffer = new byte[maxBytes + 1];
            var total = 0;
            int n;
            while (total < buffer.Length && (n = await body.ReadAsync(buffer.AsMemory(total), ct)) > 0)
                total += n;
            return total > maxBytes ? null : buffer[..total];
        }

        /// <summary>Chỉ giữ mã lỗi đã biết; chuỗi lạ bỏ đi chứ không làm hỏng cả báo cáo.</summary>
        public static string? CleanError(string? error) =>
            error is not null && KnownErrors.Contains(error) ? error : null;
    }
}
