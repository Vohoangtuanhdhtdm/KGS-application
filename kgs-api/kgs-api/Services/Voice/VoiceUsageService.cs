using kgs_api.Data;
using kgs_api.Domain.Entity.SubEntity;

namespace kgs_api.Services.Voice
{
    /// <summary>Ghi và đọc nhật ký các lần xin phiên giọng nói KiGi.</summary>
    public sealed class VoiceUsageService
    {
        private readonly ApplicationDbContext _db;
        private readonly TimeProvider _clock;

        public VoiceUsageService(ApplicationDbContext db, TimeProvider clock)
        {
            _db = db;
            _clock = clock;
        }

        /// <summary>Ghi một lần xin phiên, trả mã để trình duyệt gửi tóm tắt sau.</summary>
        public async Task<Guid> RecordAsync(VoiceSessionOutcome outcome, CancellationToken ct)
        {
            var log = new VoiceSessionLog { CreatedAt = _clock.GetUtcNow().UtcDateTime, Outcome = outcome };
            _db.VoiceSessionLogs.Add(log);
            await _db.SaveChangesAsync(ct);
            return log.Id;
        }
    }
}
