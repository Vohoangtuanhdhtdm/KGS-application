using kgs_api.Data;
using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Dtos;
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

        /// <summary>Nhận tóm tắt phiên một lần. False khi không có phiên, phiên không mở được, đã
        /// báo cáo, quá hạn hoặc số liệu vô lý — không phân biệt lý do.</summary>
        public async Task<bool> ReportAsync(Guid id, VoiceSessionReport r, CancellationToken ct)
        {
            var log = await _db.VoiceSessionLogs.FindAsync([id], ct);
            var now = _clock.GetUtcNow().UtcDateTime;
            if (log is null || !VoiceUsage.CanAccept(log, r, now, _settings.SessionMinutes)) return false;

            log.ReportedAt = now;
            log.DurationSeconds = r.DurationSeconds;
            log.Turns = r.Turns;
            log.ToolCalls = r.ToolCalls;
            log.TotalTokens = r.TotalTokens;
            log.ClientError = VoiceUsage.CleanError(r.Error);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
