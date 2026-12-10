using System.Threading.RateLimiting;
using kgs_api.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace kgs_api.Tests;

/// <summary>NFR-03: phản hồi 429 phải luôn kèm Retry-After.
///
/// SlidingWindowRateLimiter không gắn metadata RetryAfter vào lease bị từ chối, nên trước
/// đây header này không bao giờ được gửi. Retry-After giờ được tính từ cấu hình cửa sổ của
/// chính chính sách đã chặn yêu cầu.</summary>
public class RateLimitRetryAfterTests
{
    [Theory]
    [InlineData(10, 6, 100)]  // 600 s / 6 đoạn
    [InlineData(5, 6, 50)]    // 300 s / 6 đoạn
    [InlineData(1, 7, 9)]     // 60 / 7 = 8.57 → làm tròn LÊN, không bảo client quay lại quá sớm
    public void RetryAfter_BangMotDoanCuaSo_LamTronLen(int minutes, int segments, int expected)
    {
        Assert.Equal(expected,
            RateLimitingExtensions.RetryAfterSeconds(TimeSpan.FromMinutes(minutes), segments));
    }

    [Theory]
    [InlineData(RateLimitingExtensions.CreateListing, "100")]
    [InlineData(RateLimitingExtensions.ContactOthers, "100")]
    [InlineData(RateLimitingExtensions.Auth, "50")]
    [InlineData(RateLimitingExtensions.Valuation, "100")]
    [InlineData(RateLimitingExtensions.Assistant, "100")]
    [InlineData(RateLimitingExtensions.Voice, "100")]
    public async Task TuChoi_LeaseCuaSlidingWindow_VanGuiRetryAfterTheoChinhSach(string policy, string expected)
    {
        var ctx = NewContext(policy);
        await InvokeOnRejected(ctx);

        Assert.Equal(expected, ctx.Response.Headers.RetryAfter.ToString());
    }

    [Fact]
    public async Task TuChoi_KhongXacDinhDuocChinhSach_VanGuiRetryAfterThanTrong()
    {
        var ctx = NewContext(policy: null);
        await InvokeOnRejected(ctx);

        // Không biết chính sách nào chặn thì trả giá trị lớn nhất trong các chính sách,
        // để client không quay lại trước khi bất kỳ đoạn nào kịp giải phóng.
        Assert.Equal("100", ctx.Response.Headers.RetryAfter.ToString());
    }

    private static DefaultHttpContext NewContext(string? policy)
    {
        var ctx = new DefaultHttpContext();
        ctx.Response.Body = new MemoryStream();
        if (policy is not null)
            ctx.SetEndpoint(new Endpoint(_ => Task.CompletedTask,
                new EndpointMetadataCollection(new EnableRateLimitingAttribute(policy)), "test"));
        return ctx;
    }

    private static async Task InvokeOnRejected(HttpContext ctx)
    {
        var services = new ServiceCollection();
        services.AddKgsRateLimiting();
        var options = services.BuildServiceProvider()
            .GetRequiredService<IOptions<RateLimiterOptions>>().Value;

        // Lease bị từ chối thật của SlidingWindowRateLimiter — đúng loại lease ở môi trường chạy.
        using var limiter = new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
        {
            PermitLimit = 1,
            Window = TimeSpan.FromMinutes(10),
            SegmentsPerWindow = 6,
            QueueLimit = 0,
        });
        using var granted = limiter.AttemptAcquire();
        using var rejected = limiter.AttemptAcquire();
        Assert.False(rejected.IsAcquired);
        Assert.False(rejected.TryGetMetadata(MetadataName.RetryAfter, out _));

        Assert.NotNull(options.OnRejected);
        await options.OnRejected!(
            new OnRejectedContext { HttpContext = ctx, Lease = rejected }, CancellationToken.None);
    }
}
