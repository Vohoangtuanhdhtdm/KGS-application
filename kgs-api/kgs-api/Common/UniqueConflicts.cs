using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace kgs_api.Common
{
    /// <summary>Các chỉ mục duy nhất là chốt chặn thật của một quy tắc nghiệp vụ, kèm thông điệp cho
    /// người dùng khi bị vi phạm.
    ///
    /// Dịch vụ luôn kiểm trước để trả lỗi dễ hiểu trong trường hợp thường gặp. Khi hai yêu cầu chạy
    /// đồng thời (bấm đúp, hai tab), cả hai cùng qua bước kiểm tra và chỉ mục chặn lần ghi sau.
    /// Middleware dùng lớp này để trả 409 với ĐÚNG thông điệp của bước kiểm tra, thay vì 500.
    ///
    /// Nhận diện theo TÊN ràng buộc, không bắt mọi lỗi 23505: vi phạm duy nhất ngoài danh sách
    /// (ví dụ trùng slug) là lỗi lập trình cần lộ ra.</summary>
    public static class UniqueConflicts
    {
        /// <summary>Một tin chỉ mời một nhu cầu một lần. Tên do EF đặt khi tạo bảng — giữ nguyên để
        /// không cần migration.</summary>
        public const string InvitationOncePerDemand = "IX_ListingInvitations_ListingId_SavedSearchId";
        public const string InvitationOncePerDemandMessage = "Bạn đã mời nhu cầu này cho tin này rồi.";

        /// <summary>Mỗi người chỉ một yêu cầu xem nhà ĐANG MỞ trên một tin.</summary>
        public const string InquiryOpenPerUser = "UX_ListingInquiries_OpenPerUser";
        public const string InquiryOpenPerUserMessage =
            "Bạn đã gửi một yêu cầu cho tin đăng này và chủ nhà chưa xử lý xong.";

        private static readonly Dictionary<string, string> Messages = new()
        {
            [ListingSlotConflict.ConstraintName] = ListingSlotConflict.Message,
            [InvitationOncePerDemand] = InvitationOncePerDemandMessage,
            [InquiryOpenPerUser] = InquiryOpenPerUserMessage,
        };

        public static bool TryGetMessage(Exception ex, out string message)
        {
            message = string.Empty;
            if (ex is not DbUpdateException
                {
                    InnerException: PostgresException
                    {
                        SqlState: PostgresErrorCodes.UniqueViolation,
                        ConstraintName: { } name
                    }
                }
                || !Messages.TryGetValue(name, out var found))
                return false;
            message = found;
            return true;
        }
    }
}
