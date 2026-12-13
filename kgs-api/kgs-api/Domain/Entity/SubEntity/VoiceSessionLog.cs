using System.ComponentModel.DataAnnotations;
using kgs_api.Services.Voice;

namespace kgs_api.Domain.Entity.SubEntity
{
    /// <summary>Một lần xin phiên giọng nói KiGi — kể cả lần bị Gemini từ chối hay bị bộ giới hạn
    /// tần suất chặn. Dùng để quản trị viên theo dõi hạn mức Gemini miễn phí của cả hệ thống.
    ///
    /// Không lưu nội dung lời nói, không lưu IP: chỉ cần đếm, không cần biết ai nói gì.
    /// Các trường tóm tắt (thời lượng, lượt nói, token) do trình duyệt gửi một lần khi phiên kết
    /// thúc; phiên đóng tab đột ngột thì để trống.</summary>
    public class VoiceSessionLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Thời điểm xin phiên, UTC.</summary>
        public DateTime CreatedAt { get; set; }

        public VoiceSessionOutcome Outcome { get; set; }

        /// <summary>Lúc nhận tóm tắt phiên; có giá trị thì không nhận thêm lần nữa.</summary>
        public DateTime? ReportedAt { get; set; }

        public int? DurationSeconds { get; set; }
        public int? Turns { get; set; }
        public int? ToolCalls { get; set; }
        public long? TotalTokens { get; set; }

        /// <summary>Mã lỗi phía trình duyệt, chỉ nhận vài giá trị đã biết (mic-denied, quota...).</summary>
        [MaxLength(20)] public string? ClientError { get; set; }
    }
}
