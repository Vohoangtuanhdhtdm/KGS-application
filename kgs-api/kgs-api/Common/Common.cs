using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace kgs_api.Common
{
    public class Common
    {
        // ============================================================
        // EXCEPTIONS — service ném exception ngữ nghĩa,
        // middleware phía dưới map sang HTTP status + ProblemDetails.
        // ============================================================
        public abstract class DomainException : Exception
        {
            protected DomainException(string message) : base(message) { }
        }

        /// <summary>404 — không tìm thấy, HOẶC bản ghi tồn tại nhưng không thuộc user hiện tại
        /// (trả 404 thay vì 403 để không lộ sự tồn tại của dữ liệu người khác).</summary>
        public sealed class NotFoundException : DomainException
        {
            public NotFoundException(string message = "Không tìm thấy dữ liệu.") : base(message) { }
        }

        /// <summary>409 — xung đột nghiệp vụ (trùng kỳ hạn hợp đồng, xoá contact còn ràng buộc...).</summary>
        public sealed class ConflictException : DomainException
        {
            public ConflictException(string message) : base(message) { }
        }

        /// <summary>400 — dữ liệu đầu vào sai nghiệp vụ.</summary>
        public sealed class ValidationFailedException : DomainException
        {
            public ValidationFailedException(string message) : base(message) { }
        }

        // ============================================================
        // CURRENT USER
        // ============================================================
        public interface ICurrentUserService
        {
            /// <summary>Id của user đang đăng nhập. Ném UnauthorizedAccessException nếu chưa đăng nhập.</summary>
            string UserId { get; }

            /// <summary>Id của user đang đăng nhập, hoặc null khi không có HttpContext.
            /// Dùng ở những nơi chạy NGOÀI request — job nền Hangfire, interceptor EF —
            /// nơi "chưa đăng nhập" là trạng thái bình thường chứ không phải lỗi.</summary>
            string? UserIdOrNull { get; }
        }

        public sealed class CurrentUserService : ICurrentUserService
        {
            private readonly IHttpContextAccessor _http;
            public CurrentUserService(IHttpContextAccessor http) => _http = http;

            public string UserId =>
                UserIdOrNull
                ?? throw new UnauthorizedAccessException("Người dùng chưa đăng nhập.");

            public string? UserIdOrNull =>
                _http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // ============================================================
        // PAGING
        // ============================================================
        /// <summary>Phân trang offset — dùng cho danh sách nhỏ/trung bình (assets, contracts...).</summary>
        public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
        {
            public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        }

        // ============================================================
        // MIDDLEWARE — DomainException → ProblemDetails
        // ============================================================
        public sealed class DomainExceptionMiddleware
        {
            private readonly RequestDelegate _next;
            public DomainExceptionMiddleware(RequestDelegate next) => _next = next;

            public async Task InvokeAsync(HttpContext context)
            {
                try
                {
                    await _next(context);
                }
                catch (Exception ex) when (ex is DomainException or UnauthorizedAccessException)
                {
                    var (status, title) = ex switch
                    {
                        NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
                        ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
                        ValidationFailedException => (StatusCodes.Status400BadRequest, "Bad Request"),
                        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
                        _ => (StatusCodes.Status400BadRequest, "Bad Request")
                    };

                    await WriteProblemAsync(context, status, title, ex.Message);
                }
                // PostgreSQL không lưu được ký tự NUL (0x00) trong chữ: lỗi của dữ liệu gửi lên,
                // không phải của máy chủ. Người dùng thường không gõ được, nhưng dán từ tệp thì có.
                catch (Exception ex) when ((ex as Npgsql.PostgresException ?? ex.InnerException as Npgsql.PostgresException)
                                           ?.SqlState == Npgsql.PostgresErrorCodes.CharacterNotInRepertoire)
                {
                    await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Bad Request",
                        "Nội dung có ký tự không hợp lệ. Hãy gõ lại thay vì dán từ tệp khác.");
                }
                // Hai yêu cầu đồng thời cùng qua bước kiểm tra của dịch vụ (BR-01, mời trùng, gửi
                // yêu cầu xem nhà trùng); chỉ mục duy nhất chặn yêu cầu ghi sau. Đó là xung đột
                // nghiệp vụ (409), không phải lỗi máy chủ (500). Chỉ bắt đúng các ràng buộc đã
                // khai — xem UniqueConflicts.
                catch (Exception ex) when (UniqueConflicts.TryGetMessage(ex, out var conflictMessage))
                {
                    await WriteProblemAsync(context, StatusCodes.Status409Conflict, "Conflict",
                        conflictMessage);
                }
            }

            private static Task WriteProblemAsync(HttpContext context, int status, string title, string detail)
            {
                context.Response.StatusCode = status;
                context.Response.ContentType = "application/problem+json";
                return context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = detail
                });
            }
        }
    }
}
