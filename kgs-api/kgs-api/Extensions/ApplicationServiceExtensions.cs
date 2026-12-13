using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.DataProtection;
using kgs_api.Data;
using kgs_api.Domain.Entity;
using kgs_api.Infrastructure.Persistence.Interceptors;
using kgs_api.Interfaces;
using kgs_api.Repositories;
using kgs_api.Services;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection.Extensions;
using kgs_api.Storage;
using kgs_api.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NetTopologySuite;
using System.Text;
using static kgs_api.Common.Common;

namespace kgs_api.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config, IWebHostEnvironment env)
        {
            var connectionString = config.GetConnectionString("PostgresDb") ?? throw new InvalidOperationException("Connection string 'PostgresDb' not found.");

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Database — interceptor tự điền CreatedAt/UpdatedAt/CreatedBy/UpdatedBy.
            // Trước đây interceptor được viết nhưng KHÔNG đăng ký, nên toàn bộ cột audit
            // giữ nguyên default(DateTime) và AssetService.SearchAsync sắp xếp theo
            // CreatedAt trả về thứ tự vô nghĩa.
            services.AddScoped<AuditableEntityInterceptor>();
            services.AddDbContext<ApplicationDbContext>((sp, options) =>
                options.UseNpgsql(connectionString, o => o.UseNetTopologySuite())
                       .AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>()));

            services.AddSingleton(NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326));

            // Khoá Data Protection ký token xác nhận email / đặt lại mật khẩu của Identity.
            //
            // Mặc định khoá nằm trong hệ thống tệp của container: mất mỗi lần container được tạo
            // lại, và mỗi máy sau load balancer có một bộ khoá riêng — link tạo ở máy này bấm vào
            // ở máy kia báo "token không hợp lệ". Lưu vào cơ sở dữ liệu thì mọi máy dùng chung.
            // SetApplicationName để các máy (và các lần deploy) nhận nhau là cùng một ứng dụng.
            services.AddDataProtection()
                .PersistKeysToDbContext<ApplicationDbContext>()
                .SetApplicationName("kgs");
            services.AddScoped<RefreshTokenCleanupJob>();

            // Identity
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                // Mật khẩu
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;      // nới lỏng cho dễ dùng ở VN
                options.Password.RequireNonAlphanumeric = false;

                // Khoá tài khoản khi sai mật khẩu nhiều lần — chống brute force
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;

                // Email là duy nhất
                options.User.RequireUniqueEmail = true;

                // Bắt buộc xác thực email mới đăng nhập được (điều khiển qua AuthSettings ở tầng service)
                options.SignIn.RequireConfirmedEmail = false;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            services.Configure<AuthSettings>(config.GetSection("AuthSettings"));
            services.AddScoped<IAuthService, AuthService>();

            //Đăng ký DI
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddScoped<IUnitOfWork, EfUnitOfWork>();

            services.AddScoped<IListingService, ListingService>();
            services.AddScoped<IListingRetrievalService, ListingRetrievalService>();
            services.AddScoped<ISavedSearchService, SavedSearchService>();
            services.AddScoped<IMatchmakingService, MatchmakingService>();
            services.AddScoped<IDemandPulseService, DemandPulseService>();
            services.AddScoped<BuildingModelService>();
            services.AddMemoryCache();
            services.AddSingleton<kgs_api.Services.Admin.UserAccessGuard>();
            services.AddScoped<kgs_api.Services.Admin.AdminManagementService>();
            services.AddScoped<kgs_api.Services.Admin.AdminOverviewService>();
            services.AddScoped<kgs_api.Services.Admin.AdminDemandService>();
            services.AddScoped<kgs_api.Services.Seeding.ShowcaseSeeder>();

            // Trợ lý tìm nhà (Groq). Thiếu khoá thì endpoint trả 503, phần còn lại chạy bình thường.
            services.Configure<kgs_api.Services.Assistant.GroqSettings>(config.GetSection("Groq"));
            services.AddHttpClient<kgs_api.Services.Assistant.GroqChatClient>();
            services.AddScoped<kgs_api.Services.Assistant.SearchAssistantService>();
            services.AddScoped<kgs_api.Services.Assistant.ListingWriterService>();
            services.AddScoped<kgs_api.Services.OwnerBuildings.OwnerBuildingService>();

            // Trợ lý giọng nói KiGi (Gemini Live). Thiếu khoá thì /api/voice/status báo tắt và
            // Trang chủ không hiện micro.
            services.Configure<kgs_api.Services.Voice.GeminiSettings>(config.GetSection("Gemini"));
            services.TryAddSingleton(TimeProvider.System);
            services.AddHttpClient<kgs_api.Services.Voice.VoiceSessionService>(http =>
            {
                http.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
                http.Timeout = TimeSpan.FromSeconds(10);
            });
            services.AddScoped<kgs_api.Services.Voice.VoiceUsageService>();
            services.AddScoped<IListingReportService, ListingReportService>();
            services.AddScoped<IListingViewTracker, ListingViewTracker>();
            services.AddScoped<IListingAnalyticsService, ListingAnalyticsService>();

            // Dịch vụ định giá chạy ngoài tiến trình này. Dùng HttpClient có tên để thời
            // gian chờ được đặt ở MỘT chỗ — quên đặt thì mặc định là 100 giây, và một ô gợi
            // ý giá treo 100 giây sẽ giữ luôn cả biểu mẫu đăng tin.
            services.Configure<ValuationSettings>(config.GetSection("Valuation"));
            services.AddHttpClient<IValuationService, ValuationService>((sp, http) =>
            {
                var cfg = sp.GetRequiredService<IOptions<ValuationSettings>>().Value;
                http.BaseAddress = new Uri(cfg.BaseUrl.TrimEnd('/'));
                http.Timeout = TimeSpan.FromSeconds(Math.Clamp(cfg.TimeoutSeconds, 1, 60));
            });
          


            services.Configure<CloudinarySettings>(config.GetSection("CloudinarySettings"));
            services.AddScoped<IFileStorageService, CloudinaryFileStorageService>();

            // mail-server
            services.Configure<SmtpSettings>(config.GetSection("SmtpSettings"));
            //if (env.IsDevelopment())
            //    services.AddScoped<IEmailSender, ConsoleEmailSender>();
            //else
            services.AddScoped<IEmailSender, SmtpEmailSender>();

            services.AddScoped<IAssetUnitService, AssetUnitService>();
            services.AddScoped<IMarketplaceEngagementService, MarketplaceEngagementService>();
            // Mỗi thông báo: một bản trong ứng dụng (chuông) + một email — xem CompositeNotificationSender.
            services.AddScoped<EmailNotificationSender>();
            services.AddScoped<INotificationSender, kgs_api.Services.Notifications.CompositeNotificationSender>();
            services.Configure<GoogleAuthSettings>(config.GetSection("GoogleAuth"));


            //___
            services.AddControllers();
            services.AddHttpClient();
            services.AddCors();

            // Services
            services.AddScoped<ITokenService, TokenService>();

            // Đăng ký PhotoService
            services.AddScoped<IPhotoService, PhotoService>();

            // Ensure the JWT token is valid
            var secretKey = config["AppSettings:TokenKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("TokenKey is not configured.");
            }

            // Configure JWT authentication
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero        // mặc định là 5 phút — token sẽ sống lâu hơn expires 5'
                    };
                    // Khoá tài khoản / thu quyền Admin có hiệu lực ngay, không đợi token hết hạn
                    // (xem UserAccessGuard). Token mang quyền Admin mà người đó không còn là
                    // Admin thì bị từ chối — client tự refresh và nhận token mới đúng quyền.
                    options.Events = new JwtBearerEvents
                    {
                        // WebSocket không gửi được header Authorization: SignalR đưa token qua
                        // query ?access_token=. Chỉ nhận cách này cho đường dẫn hub — ở API thường,
                        // token trên URL dễ lọt vào log và lịch sử trình duyệt.
                        OnMessageReceived = ctx =>
                        {
                            var token = ctx.Request.Query["access_token"];
                            if (!string.IsNullOrEmpty(token)
                                && ctx.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                                ctx.Token = token;
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = async ctx =>
                        {
                            var userId = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                            if (userId is null) return;
                            var guard = ctx.HttpContext.RequestServices.GetRequiredService<kgs_api.Services.Admin.UserAccessGuard>();
                            var access = await guard.GetAsync(userId, ctx.HttpContext.RequestAborted);
                            if (!access.Exists || access.LockedByAdmin)
                                ctx.Fail("Tài khoản đã bị khoá.");
                            else if (ctx.Principal!.IsInRole("Admin") && !access.IsAdmin)
                                ctx.Fail("Quyền quản trị đã bị thu hồi.");
                        },
                    };
                });

            services.AddSignalR();

            // Admin KHÔNG đồng thời là Chủ nhà — xem Authorization/OwnerPolicy.cs.
            services.AddHttpContextAccessor();
            services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, kgs_api.Authorization.NotAdminHandler>();
            services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationMiddlewareResultHandler, kgs_api.Authorization.OwnerForbiddenResultHandler>();
            services.AddAuthorization(o => o.AddPolicy(kgs_api.Authorization.AppPolicies.Owner, p => p
                .RequireAuthenticatedUser()
                .AddRequirements(new kgs_api.Authorization.NotAdminRequirement())));

            services.AddHangfire(configuration =>
                configuration
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(c => c.UseNpgsqlConnection(connectionString)));

            // Thêm Hangfire Server
            services.AddHangfireServer();

            // Đăng ký các background job
            services.AddScoped<FileCleanupJob>();
            services.AddScoped<ListingExpiryJob>();
            services.AddScoped<SavedSearchAlertJob>();
            services.AddScoped<DemandMatchNotifyJob>();

           

            return services;
        }
    }
}
