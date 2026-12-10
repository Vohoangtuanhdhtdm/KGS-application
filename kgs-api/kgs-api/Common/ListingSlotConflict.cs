using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace kgs_api.Common
{
    /// <summary>BR-01 — mỗi chỗ (cả bất động sản, hoặc một căn) chỉ có MỘT tin sống.
    ///
    /// Quy tắc được giữ ở hai tầng: tầng dịch vụ kiểm trước để trả lỗi dễ hiểu trong trường
    /// hợp thường gặp, còn chỉ mục duy nhất <see cref="ConstraintName"/> là chốt chặn thật khi
    /// hai yêu cầu chạy đồng thời (cả hai cùng qua bước kiểm tra rồi cùng ghi). Yêu cầu thua
    /// cuộc đua khi đó nhận lỗi vi phạm duy nhất từ PostgreSQL; middleware dùng lớp này để
    /// trả 409 với ĐÚNG thông điệp của bước kiểm tra, thay vì để rơi thành 500.
    ///
    /// Cố ý nhận diện theo TÊN ràng buộc, không bắt mọi lỗi 23505: một vi phạm duy nhất khác
    /// (ví dụ trùng slug) là lỗi lập trình cần lộ ra, và gán cho nó thông điệp "địa chỉ đã có
    /// tin" sẽ nói sai với người dùng.</summary>
    public static class ListingSlotConflict
    {
        public const string ConstraintName = "UX_Listings_OneLivePerSlot";

        public const string Message =
            "Địa chỉ này đã có một tin đang hiển thị hoặc chờ duyệt — hãy sửa tin đó thay vì đăng thêm.";

        public static bool IsViolation(Exception ex) =>
            ex is DbUpdateException
            {
                InnerException: PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation,
                    ConstraintName: ConstraintName
                }
            };
    }
}
