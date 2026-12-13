using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace kgs_api.Extensions
{
    /// <summary>Giới hạn tần suất cho các thao tác dễ bị lạm dụng (nhiệm vụ 1.10).
    ///
    /// Mỗi endpoint ở đây đều tạo ra thứ gì đó mà người khác phải đọc: tin đăng vào hàng
    /// đợi kiểm duyệt, yêu cầu xem nhà vào hộp thư chủ nhà, báo vi phạm vào hàng đợi quản
    /// trị. Không chặn thì một script chạy vài phút là đủ làm cả ba hàng đợi vô dụng — và
    /// người phải dọn là con người, không phải máy.
    ///
    /// Cố ý KHÔNG giới hạn các endpoint đọc: tìm kiếm và xem tin là thứ nền tảng muốn có
    /// càng nhiều càng tốt, và chặn nhầm ở đó thì hỏng đúng việc chính.</summary>
    public static class RateLimitingExtensions
    {
        /// <summary>Đăng tin và gửi tin đi duyệt.</summary>
        public const string CreateListing = "create-listing";

        /// <summary>Yêu cầu xem nhà và báo vi phạm — thứ rơi thẳng vào hộp thư người khác.</summary>
        public const string ContactOthers = "contact-others";

        /// <summary>Đăng nhập, quên mật khẩu — chặn dò mật khẩu.</summary>
        public const string Auth = "auth";

        /// <summary>Định giá — endpoint duy nhất mở cho khách mà mỗi lần gọi tốn CPU thật
        /// (một lượt dự đoán LightGBM). Đây là ngoại lệ có chủ đích của nguyên tắc "không giới
        /// hạn endpoint đọc": nó đọc, nhưng cái giá của mỗi lần đọc không bằng không.</summary>
        public const string Valuation = "valuation";
        public const string Assistant = "assistant";
        /// <summary>Tạo phiên giọng nói — mỗi phiên tiêu hạn mức Gemini miễn phí của cả hệ thống.</summary>
        public const string Voice = "voice";

        /// <summary>Số đoạn của mọi cửa sổ trượt ở đây. Cửa sổ trượt chia thành từng đoạn;
        /// mỗi khi trôi qua một đoạn, các lượt đã dùng trong đoạn cũ nhất được trả lại.</summary>
        private const int SegmentsPerWindow = 6;

        /// <summary>Retry-After (giây) cho một cửa sổ trượt: độ dài MỘT đoạn, làm tròn lên.
        ///
        /// SlidingWindowRateLimiter không gắn metadata RetryAfter vào lease bị từ chối, nên
        /// phải tự tính. Lượt chỉ được trả lại ở ranh giới đoạn, nên sớm nhất một lượt có thể
        /// rảnh là sau tối đa một đoạn (Window / SegmentsPerWindow) — quay lại sớm hơn chắc
        /// chắn vẫn bị chặn. Đây là cận dưới trung thực: nếu đoạn sắp trôi đi không chứa lượt
        /// nào (người dùng dồn hết lượt vào đoạn gần nhất), lần thử lại vẫn nhận 429 kèm một
        /// Retry-After mới. Không hứa cả cửa sổ (10 phút) vì phần lớn trường hợp người dùng
        /// được thử lại sớm hơn nhiều. Làm tròn LÊN để không bảo client quay lại trước ranh giới.</summary>
        public static int RetryAfterSeconds(TimeSpan window, int segmentsPerWindow) =>
            (int)Math.Ceiling(window.TotalSeconds / segmentsPerWindow);

        public static IServiceCollection AddKgsRateLimiting(
            this IServiceCollection services, IConfiguration? config = null)
        {
            // Retry-After của từng chính sách, điền khi đăng ký chính sách bên dưới.
            var retryAfterByPolicy = new Dictionary<string, int>();

            services.AddRateLimiter(options =>
            {
                // 429 kèm Retry-After, thay vì 503 mặc định. Client phải phân biệt được
                // "bạn gửi quá nhanh" với "máy chủ hỏng" — hai thứ đó cần hai cách xử lý
                // hoàn toàn khác nhau ở phía giao diện.
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (ctx, ct) =>
                {
                    var policy = ctx.HttpContext.GetEndpoint()?.Metadata
                        .GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;

                    // Lần xin phiên giọng nói bị chặn cũng đếm vào nhật ký hạn mức, để quản trị
                    // viên thấy có ai đang dội yêu cầu. Ghi lỗi không được làm hỏng phản hồi 429.
                    var services = ctx.HttpContext.RequestServices;
                    if (policy == Voice
                        && services?.GetService<Microsoft.Extensions.Caching.Memory.IMemoryCache>() is { } cache
                        && services.GetService<kgs_api.Services.Voice.VoiceUsageService>() is { } usage
                        && kgs_api.Services.Voice.VoiceUsage.ShouldRecordRateLimited(cache, PartitionKey(ctx.HttpContext)))
                    {
                        try
                        {
                            await usage.RecordAsync(kgs_api.Services.Voice.VoiceSessionOutcome.RateLimited, ct);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            services.GetService<ILoggerFactory>()
                                ?.CreateLogger(nameof(RateLimitingExtensions))
                                .LogWarning(ex, "Không ghi được lần xin phiên giọng nói bị chặn.");
                        }
                    }

                    // LUÔN gửi Retry-After. Ưu tiên metadata của lease nếu limiter có cung cấp
                    // (cửa sổ trượt thì không); nếu không, tính từ cấu hình của chính sách đã
                    // chặn yêu cầu; nếu không xác định được chính sách, lấy giá trị lớn nhất
                    // để client không bao giờ quay lại quá sớm.
                    int seconds;
                    if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        seconds = (int)Math.Ceiling(retryAfter.TotalSeconds);
                    else
                    {
                        seconds = policy is not null && retryAfterByPolicy.TryGetValue(policy, out var s)
                            ? s
                            : retryAfterByPolicy.Values.DefaultIfEmpty(60).Max();
                    }
                    ctx.HttpContext.Response.Headers.RetryAfter = seconds.ToString();

                    await ctx.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        message = "Bạn thao tác quá nhanh. Vui lòng thử lại sau ít phút."
                    }, ct);
                };

                // Cửa sổ TRƯỢT chứ không phải cố định. Với cửa sổ cố định, ai cũng dồn được
                // gấp đôi hạn mức quanh mốc chuyển cửa sổ — 10 lần cuối phút này cộng 10 lần
                // đầu phút sau là 20 lần trong vài giây.
                void Add(string policy, int limit, int minutes)
                {
                    options.AddPolicy(policy, PartitionByUserOrIp(limit, minutes));
                    retryAfterByPolicy[policy] =
                        RetryAfterSeconds(TimeSpan.FromMinutes(minutes), SegmentsPerWindow);
                }

                Add(CreateListing, limit: 10, minutes: 10);
                Add(ContactOthers, limit: 20, minutes: 10);
                Add(Auth, limit: 10, minutes: 5);
                // 15 lượt / 10 phút: đủ để một người thử vài biến thể cho cùng một căn (đổi
                // số phòng, số tầng để xem giá dịch chuyển), không đủ để một script cào mô hình.
                Add(Valuation, limit: 15, minutes: 10);
                // 20 câu / 10 phút: đủ cho một người hỏi rồi chỉnh vài lần, không đủ để một
                // script đốt sạch hạn mức Groq miễn phí (1000 lượt/ngày cho cả hệ thống).
                // Đặt lại được qua cấu hình "RateLimits:Assistant" — chỉ để chạy bộ đánh giá
                // (vài trăm câu liền) trên máy dev; mặc định giữ 20.
                // 5 phiên / 10 phút: một người tập nói vài lần là đủ, một script không đốt được
                // hạn mức Gemini miễn phí (mỗi phiên dài tối đa 3 phút).
                // Đặt lại được qua "RateLimits:Voice" — chỉ để tập demo trên máy dev; mặc định giữ 5.
                Add(Voice, limit: config?.GetValue<int?>("RateLimits:Voice") ?? 5, minutes: 10);
                Add(Assistant, limit: config?.GetValue<int?>("RateLimits:Assistant") ?? 20, minutes: 10);
            });

            return services;
        }

        /// <summary>Chia ngăn theo người dùng khi đã đăng nhập, theo IP khi chưa.
        ///
        /// Chỉ chia theo IP thì cả một văn phòng hay cả một nhà mạng dùng NAT sẽ dùng chung
        /// một hạn mức — người thứ hai trong công ty đăng tin sẽ bị chặn vì người thứ nhất.
        /// Chỉ chia theo người dùng thì endpoint đăng nhập không chia được, vì lúc đó chưa
        /// có ai cả.</summary>
        private static Func<HttpContext, RateLimitPartition<string>> PartitionByUserOrIp(
            int limit, int minutes)
        {
            return ctx =>
            {
                return RateLimitPartition.GetSlidingWindowLimiter(PartitionKey(ctx), _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = limit,
                    Window = TimeSpan.FromMinutes(minutes),
                    SegmentsPerWindow = SegmentsPerWindow,
                    QueueLimit = 0   // vượt hạn mức thì từ chối ngay, không bắt chờ
                });
            };
        }

        /// <summary>Khoá chia ngăn: "u:{id}" khi đã đăng nhập, "ip:{địa chỉ}" khi chưa.</summary>
        internal static string PartitionKey(HttpContext ctx)
        {
            var userId = ctx.User?.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            return !string.IsNullOrEmpty(userId)
                ? $"u:{userId}"
                : $"ip:{ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";
        }
    }
}
