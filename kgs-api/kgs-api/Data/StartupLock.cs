using Microsoft.EntityFrameworkCore;

namespace kgs_api.Data
{
    /// <summary>
    /// Bảo đảm việc khởi tạo cơ sở dữ liệu (migration, seed, backfill) chỉ một tiến trình làm
    /// tại một thời điểm.
    ///
    /// Trên AWS, Auto Scaling group dựng hai máy cùng lúc và cả hai cùng khởi động api. EF Core 8
    /// không tự khoá khi migrate, nên không có khoá này thì hai tiến trình cùng sửa schema và cùng
    /// seed vai trò/admin — kết quả là lỗi trùng khoá hoặc migration hỏng giữa chừng.
    ///
    /// Dùng advisory lock của PostgreSQL: khoá gắn với PHIÊN kết nối, nên kết nối phải được mở
    /// và giữ nguyên trong suốt thời gian làm việc. Tiến trình thứ hai chờ ở
    /// <c>pg_advisory_lock</c> cho tới khi tiến trình đầu xong, rồi chạy lại các bước — lúc đó
    /// migration không còn gì để áp, seed thấy dữ liệu đã có và bỏ qua.
    /// </summary>
    public static class StartupLock
    {
        /// <summary>Khoá cố định của ứng dụng (số tuỳ ý, chỉ cần không trùng khoá khác).</summary>
        public const long Key = 4_801_030_161;

        /// <summary>Thời gian tối đa chờ tiến trình kia khởi tạo xong.</summary>
        public static readonly TimeSpan LockWait = TimeSpan.FromMinutes(10);

        public static async Task RunExclusiveAsync(ApplicationDbContext db, ILogger logger, Func<Task> work)
        {
            await db.Database.OpenConnectionAsync();
            try
            {
                logger.LogInformation("Đang chờ khoá khởi tạo cơ sở dữ liệu…");

                // Mặc định EF ngắt lệnh sau 30 giây, mà máy kia có thể migrate + backfill lâu hơn
                // thế. Hết giờ thì api lỗi khi khởi động và container khởi động lại vô ích.
                var previousTimeout = db.Database.GetCommandTimeout();
                db.Database.SetCommandTimeout(LockWait);
                await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_lock({0})", Key);
                db.Database.SetCommandTimeout(previousTimeout);
                try
                {
                    await work();
                }
                finally
                {
                    await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_unlock({0})", Key);
                }
            }
            finally
            {
                await db.Database.CloseConnectionAsync();
            }
        }
    }
}
