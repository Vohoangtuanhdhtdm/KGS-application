using static kgs_api.Domain.Enums;

namespace kgs_api.Domain.Rules
{
    /// <summary>Nhãn tiếng Việt của trạng thái tin, dùng trong câu báo lỗi trả cho người dùng.
    /// Trước đây câu báo lỗi in thẳng tên enum ("đang ở trạng thái Approved"). Nhãn khớp với
    /// LISTING_STATUS ở giao diện.</summary>
    public static class ListingStatusText
    {
        public static string Label(ListingStatus status) => status switch
        {
            ListingStatus.Pending => "Chờ duyệt",
            ListingStatus.Approved => "Đang hiển thị",
            ListingStatus.Rejected => "Bị từ chối",
            ListingStatus.Closed => "Đã đóng",
            ListingStatus.Draft => "Bản nháp",
            ListingStatus.ChangesRequested => "Cần chỉnh sửa",
            _ => "Khác",
        };
    }
}
