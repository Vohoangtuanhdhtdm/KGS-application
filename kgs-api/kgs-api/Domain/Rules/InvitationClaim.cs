using System.Linq.Expressions;
using kgs_api.Domain.Entity.SubEntity;
using static kgs_api.Domain.Enums;

namespace kgs_api.Domain.Rules
{
    /// <summary>Điều kiện để một yêu cầu được "chiếm" lời mời khi trả lời.
    ///
    /// Trả lời lời mời là một câu UPDATE có điều kiện (Chờ → Nhận lời/Từ chối) chứ không phải đọc
    /// rồi ghi: hai yêu cầu đồng thời (Nhận lời ở điện thoại, Từ chối ở máy tính) thì chỉ một câu
    /// cập nhật được dòng, câu kia thấy 0 dòng và trả 409. Nhờ vậy không thể có chuyện yêu cầu xem
    /// nhà (kèm danh tính người tìm) đã gửi cho chủ tin mà lời mời lại kết thúc ở "Từ chối".</summary>
    public static class InvitationClaim
    {
        /// <summary>Lời mời chưa trả lời quá chừng này ngày thì coi như hết hạn.</summary>
        public static readonly TimeSpan Lifetime = TimeSpan.FromDays(14);

        /// <summary>Lời mời <paramref name="id"/> của <paramref name="seekerId"/>, còn chờ và chưa hết
        /// hạn tại <paramref name="now"/>. Mốc hết hạn giống hộp lời mời: CreatedAt &lt; now − 14 ngày.</summary>
        public static Expression<Func<ListingInvitation, bool>> Claimable(Guid id, string seekerId, DateTime now)
        {
            var cutoff = now - Lifetime;
            return i => i.Id == id && i.SeekerUserId == seekerId
                        && i.Status == InvitationStatus.Pending && i.CreatedAt >= cutoff;
        }
    }
}
