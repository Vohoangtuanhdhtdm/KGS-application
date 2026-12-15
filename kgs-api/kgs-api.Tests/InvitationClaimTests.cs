using kgs_api.Domain.Entity.SubEntity;
using kgs_api.Domain.Rules;
using static kgs_api.Domain.Enums;

namespace kgs_api.Tests;

/// <summary>Trả lời lời mời phải "chiếm" lời mời bằng một câu UPDATE có điều kiện: chỉ đúng một
/// yêu cầu đổi được Chờ → Nhận lời/Từ chối. Đây là điều kiện của câu UPDATE đó, chạy trên danh
/// sách trong bộ nhớ để kiểm từng nhánh.</summary>
public class InvitationClaimTests
{
    private static readonly DateTime Now = new(2026, 12, 15, 8, 0, 0, DateTimeKind.Utc);
    private const string Seeker = "nguoi-tim";

    private static ListingInvitation Inv(
        InvitationStatus status = InvitationStatus.Pending, string seeker = Seeker, DateTime? createdAt = null)
        => new() { SeekerUserId = seeker, Status = status, CreatedAt = createdAt ?? Now.AddDays(-1) };

    private static bool Claimable(ListingInvitation inv, string seeker = Seeker, Guid? id = null)
        => new[] { inv }.AsQueryable()
            .Any(InvitationClaim.Claimable(id ?? inv.Id, seeker, Now));

    [Fact]
    public void DangCho_CuaChinhMinh_ChiemDuoc() => Assert.True(Claimable(Inv()));

    [Theory]
    [InlineData(InvitationStatus.Accepted)]
    [InlineData(InvitationStatus.Declined)]
    public void DaTraLoi_KhongChiemLaiDuoc(InvitationStatus status)
        => Assert.False(Claimable(Inv(status)));

    [Fact]
    public void LoiMoiCuaNguoiKhac_KhongChiemDuoc()
        => Assert.False(Claimable(Inv(seeker: "nguoi-khac")));

    [Fact]
    public void SaiMaLoiMoi_KhongChiemDuoc()
        => Assert.False(Claimable(Inv(), id: Guid.NewGuid()));

    [Fact]
    public void QuaHan14Ngay_KhongChiemDuoc()
        => Assert.False(Claimable(Inv(createdAt: Now - InvitationClaim.Lifetime - TimeSpan.FromSeconds(1))));

    [Fact]
    public void DungMoc14Ngay_VanChiemDuoc_CungQuyTacHetHanVoiHopLoiMoi()
        // Hộp lời mời coi "hết hạn" khi CreatedAt < mốc cắt; đúng mốc thì chưa hết hạn.
        => Assert.True(Claimable(Inv(createdAt: Now - InvitationClaim.Lifetime)));
}
