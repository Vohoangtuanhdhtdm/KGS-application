using kgs_api.Data;
using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace kgs_api.Services.Voice
{
    /// <summary>Ghi và đọc nhật ký các lần xin phiên giọng nói KiGi.</summary>
    public sealed class VoiceUsageService
    {
        private readonly ApplicationDbContext _db;
        private readonly TimeProvider _clock;
        private readonly GeminiSettings _settings;

        public VoiceUsageService(ApplicationDbContext db, TimeProvider clock, IOptions<GeminiSettings> settings)
        {
            _db = db;
            _clock = clock;
            _settings = settings.Value;
        }

        /// <summary>Ghi một lần xin phiên, trả mã để trình duyệt gửi tóm tắt sau.</summary>
        public async Task<Guid> RecordAsync(VoiceSessionOutcome outcome, CancellationToken ct)
        {
            var log = new VoiceSessionLog { CreatedAt = _clock.GetUtcNow().UtcDateTime, Outcome = outcome };
            _db.VoiceSessionLogs.Add(log);
            await _db.SaveChangesAsync(ct);
            return log.Id;
        }

        /// <summary>Số liệu cho thẻ KiGi trên trang Tổng quan quản trị.</summary>
        public async Task<VoiceUsageDto> SummaryAsync(CancellationToken ct)
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var from = VoiceUsage.ChartStartUtc(now);
            var rows = await _db.VoiceSessionLogs.AsNoTracking()
                .Where(l => l.CreatedAt >= from)
                .ToListAsync(ct);

            var lastQuota = await _db.VoiceSessionLogs
                .Where(l => l.Outcome == VoiceSessionOutcome.GeminiQuota)
                .MaxAsync(l => (DateTime?)l.CreatedAt, ct);
            var since = await _db.VoiceSessionLogs.MinAsync(l => (DateTime?)l.CreatedAt, ct);

            return VoiceUsage.Summarize(rows, now, _settings.DailySessionLimit, _settings.DailyTokenLimit, lastQuota, since);
        }

        /// <summary>Nhận tóm tắt phiên một lần. False khi không có phiên, phiên không mở được, đã
        /// báo cáo, quá hạn hoặc số liệu vô lý — không phân biệt lý do.</summary>
        public async Task<bool> ReportAsync(Guid id, VoiceSessionReport r, CancellationToken ct)
        {
            var log = await _db.VoiceSessionLogs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id, ct);
            var now = _clock.GetUtcNow().UtcDateTime;
            if (log is null || !VoiceUsage.CanAccept(log, r, now, _settings.SessionMinutes)) return false;

            // Ghi có điều kiện "chưa báo cáo" ngay trong câu UPDATE: hai báo cáo tới cùng lúc thì
            // chỉ một câu cập nhật được dòng, câu kia thấy 0 dòng và bị từ chối.
            var error = VoiceUsage.CleanError(r.Error);
            var updated = await _db.VoiceSessionLogs
                .Where(l => l.Id == id && l.ReportedAt == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(l => l.ReportedAt, now)
                    .SetProperty(l => l.DurationSeconds, r.DurationSeconds)
                    .SetProperty(l => l.Turns, r.Turns)
                    .SetProperty(l => l.ToolCalls, r.ToolCalls)
                    .SetProperty(l => l.TotalTokens, r.TotalTokens)
                    .SetProperty(l => l.ClientError, error), ct);
            return updated == 1;
        }
    }
}
