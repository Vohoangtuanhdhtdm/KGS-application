using kgs_api.Data;
using kgs_api.Domain.Entity;
using kgs_api.Dtos.Auth;
using kgs_api.Interfaces;
using kgs_api.Services;
using kgs_api.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace kgs_api.Tests;

/// <summary>Gửi thư xác nhận chỉ là bước phụ của đăng ký: SMTP lỗi không được làm hỏng đăng ký
/// (trước đây trả HTTP 500 dù tài khoản đã lưu).</summary>
public class RegisterEmailFailureTests
{
    private sealed class ThrowingEmailSender : IEmailSender
    {
        public int Calls;
        public Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmationLink, CancellationToken ct = default)
        { Calls++; throw new InvalidOperationException("SMTP không gửi được"); }
        public Task SendPasswordResetAsync(string toEmail, string userName, string resetLink, CancellationToken ct = default)
            => throw new InvalidOperationException("SMTP không gửi được");
        public Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default, string? textBody = null)
            => throw new InvalidOperationException("SMTP không gửi được");
    }

    private sealed class FakeTokens : ITokenService
    {
        public string CreateToken(ApplicationUser user, IList<string> roles) => "access";
        public string GenerateRefreshToken() => "refresh";
    }

    private sealed class ListLogger : ILogger<AuthService>
    {
        public readonly List<(LogLevel Level, Exception? Ex)> Entries = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Entries.Add((logLevel, exception));
    }

    /// <summary>Dựng mô hình thật (Npgsql) nhưng không bao giờ chạm cơ sở dữ liệu.</summary>
    private sealed class NoSaveDbContext : ApplicationDbContext
    {
        public NoSaveDbContext(DbContextOptions<ApplicationDbContext> o) : base(o) { }
        public override Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    /// <summary>UserManager giả: chỉ ghi nhớ người dùng đã tạo, không cần kho dữ liệu thật.</summary>
    private sealed class FakeUserManager : UserManager<ApplicationUser>
    {
        public readonly List<ApplicationUser> Created = new();
        public FakeUserManager(ApplicationDbContext db) : base(new Microsoft.AspNetCore.Identity.EntityFrameworkCore.UserStore<ApplicationUser>(db),
            null!, null!, null!, null!, null!, null!, null!, NullLogger<UserManager<ApplicationUser>>.Instance) { }
        public override Task<ApplicationUser?> FindByEmailAsync(string email)
            => Task.FromResult(Created.FirstOrDefault(u => u.Email == email));
        public override Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
        { Created.Add(user); return Task.FromResult(IdentityResult.Success); }
        public override Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role)
            => Task.FromResult(IdentityResult.Success);
        public override Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user)
            => Task.FromResult("token");
        public override Task<IList<string>> GetRolesAsync(ApplicationUser user)
            => Task.FromResult<IList<string>>(new List<string> { "User" });
    }

    [Fact]
    public async Task Register_GuiThuLoi_VanTaoTaiKhoanVaTraThanhCong()
    {
        var db = new NoSaveDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=khong-ket-noi;Database=x", o => o.UseNetTopologySuite()).Options);
        var users = new FakeUserManager(db);
        var mail = new ThrowingEmailSender();
        var log = new ListLogger();
        var svc = new AuthService(users, new FakeTokens(), mail, db,
            Options.Create(new AuthSettings()), log,
            Options.Create(new GoogleAuthSettings()), null!);

        var res = await svc.RegisterAsync(
            new RegisterRequest("a@b.vn", "Matkhau@123", "An", null), "127.0.0.1");

        Assert.Equal(1, mail.Calls);
        Assert.Single(users.Created);
        Assert.Equal("a@b.vn", res.Email);
        Assert.Equal("access", res.AccessToken);
        Assert.Contains(log.Entries, e => e.Level == LogLevel.Warning && e.Ex is InvalidOperationException);
    }
}
