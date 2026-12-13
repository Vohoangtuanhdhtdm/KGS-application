using System.Text.Json;
using kgs_api.Dtos;
using kgs_api.Extensions;
using kgs_api.Services.Voice;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace kgs_api.Controllers
{
    /// <summary>Trợ lý giọng nói KiGi trên Trang chủ. Máy chủ chỉ cấp token tạm; âm thanh đi thẳng từ
    /// trình duyệt tới Gemini, KGS không nhận và không lưu.</summary>
    [ApiController]
    [AllowAnonymous]
    [Route("api/voice")]
    public sealed class VoiceController : ControllerBase
    {
        private readonly VoiceSessionService _voice;
        private readonly VoiceUsageService _usage;
        private readonly ILogger<VoiceController> _logger;
        private static readonly JsonSerializerOptions ReportJson = new(JsonSerializerDefaults.Web);
        private const int MaxReportBytes = 1024;

        public VoiceController(VoiceSessionService voice, VoiceUsageService usage, ILogger<VoiceController> logger)
        {
            _voice = voice;
            _usage = usage;
            _logger = logger;
        }

        /// <summary>Có hiện nút micro hay không — không gọi Google, không tốn hạn mức.</summary>
        [HttpGet("status")]
        public ActionResult<object> Status() => Ok(new { enabled = _voice.Enabled });

        /// <summary>Token tạm cho một phiên, kèm <c>id</c> để trình duyệt gửi tóm tắt khi phiên kết
        /// thúc. 503 khi chưa cấu hình khoá hoặc Gemini lỗi: giao diện ẩn micro chứ không hiện màn
        /// hình lỗi. Mỗi lần xin (trừ khi chưa có khoá) đều ghi vào nhật ký hạn mức.</summary>
        [HttpPost("session")]
        [EnableRateLimiting(RateLimitingExtensions.Voice)]
        public async Task<ActionResult<object>> Session(CancellationToken ct)
        {
            var attempt = await _voice.CreateAsync(ct);
            Guid? id = null;
            if (attempt.Outcome is { } outcome)
            {
                // Nhật ký chỉ để theo dõi: ghi lỗi thì phiên vẫn chạy, chỉ mất một dòng đếm.
                try { id = await _usage.RecordAsync(outcome, ct); }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogWarning(ex, "Không ghi được nhật ký phiên giọng nói.");
                }
            }

            if (attempt.Session is not { } s)
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    new { message = "Trợ lý giọng nói hiện chưa sẵn sàng." });
            return Ok(new { id, token = s.Token, model = s.Model, expiresAt = s.ExpiresAt });
        }

        /// <summary>Tóm tắt phiên khi kết thúc: 204 khi nhận, 404 khi không (không nói lý do).
        ///
        /// Trình duyệt gửi bằng sendBeacon kiểu text/plain — kiểu application/json bị trình duyệt
        /// chặn khi web và API khác nguồn (máy dev) — nên tự đọc JSON trong thân, bỏ qua
        /// Content-Type.</summary>
        [HttpPost("session/{id:guid}/report")]
        public async Task<IActionResult> Report(Guid id, CancellationToken ct)
        {
            VoiceSessionReport? report;
            try
            {
                if (Request.ContentLength is > MaxReportBytes) return NotFound();
                var body = await VoiceUsage.ReadLimitedAsync(Request.Body, MaxReportBytes, ct);
                if (body is null) return NotFound();
                report = JsonSerializer.Deserialize<VoiceSessionReport>(body, ReportJson);
            }
            catch (JsonException)
            {
                return NotFound();
            }

            return report is not null && await _usage.ReportAsync(id, report, ct) ? NoContent() : NotFound();
        }
    }
}
