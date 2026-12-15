using System.Text.Json;
using kgs_api.Common;
using kgs_api.Data;
using kgs_api.Domain.Entity.SubEntity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql;
using static kgs_api.Common.Common;

namespace kgs_api.Tests;

/// <summary>Ghép đôi hai chiều: hai lần bấm cùng lúc (mời trùng, gửi yêu cầu xem nhà trùng) bị chỉ mục
/// duy nhất chặn ở lần ghi sau. Yêu cầu thua cuộc đua phải nhận 409 với đúng thông điệp của bước
/// kiểm tra trong dịch vụ, không phải 500.</summary>
public class UniqueConflictTests
{
    private static ApplicationDbContext NewContext() => new(
        new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=khong-ket-noi;Database=x", o => o.UseNetTopologySuite()).Options);

    private static IIndex IndexOf<T>(string name)
    {
        using var db = NewContext();
        return db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(T))!.GetIndexes()
            .Single(i => i.GetDatabaseName() == name);
    }

    private static DbUpdateException UniqueViolation(string constraint) =>
        new("save failed", new PostgresException(
            "duplicate key value violates unique constraint", "ERROR", "ERROR",
            PostgresErrorCodes.UniqueViolation, constraintName: constraint));

    [Fact]
    public void ChiMucMoiMotLan_TenTrongModelKhopHangSo()
    {
        // Tên này phải trùng với chỉ mục đã có trong CSDL (migration AddMatchmakingInvitations) —
        // đổi tên ở đây mà không có migration thì middleware không còn nhận ra vi phạm.
        Assert.Equal("IX_ListingInvitations_ListingId_SavedSearchId", UniqueConflicts.InvitationOncePerDemand);
        var index = IndexOf<ListingInvitation>(UniqueConflicts.InvitationOncePerDemand);
        Assert.True(index.IsUnique);
        Assert.Equal(new[] { nameof(ListingInvitation.ListingId), nameof(ListingInvitation.SavedSearchId) },
            index.Properties.Select(p => p.Name));
    }

    [Fact]
    public void ChiMucYeuCauDangMo_TenTrongModelKhopHangSo()
    {
        Assert.Equal("UX_ListingInquiries_OpenPerUser", UniqueConflicts.InquiryOpenPerUser);
        var index = IndexOf<ListingInquiry>(UniqueConflicts.InquiryOpenPerUser);
        Assert.True(index.IsUnique);
    }

    [Fact]
    public void NhanDien_ViPhamMoiTrung_TraThongDiepMoiTrung()
    {
        Assert.True(UniqueConflicts.TryGetMessage(
            UniqueViolation(UniqueConflicts.InvitationOncePerDemand), out var message));
        Assert.Equal(UniqueConflicts.InvitationOncePerDemandMessage, message);
    }

    [Fact]
    public void NhanDien_ViPhamYeuCauDangMo_TraThongDiepYeuCauTrung()
    {
        Assert.True(UniqueConflicts.TryGetMessage(
            UniqueViolation(UniqueConflicts.InquiryOpenPerUser), out var message));
        Assert.Equal(UniqueConflicts.InquiryOpenPerUserMessage, message);
    }

    [Fact]
    public void NhanDien_VanGiuViPhamMotTinSong()
    {
        Assert.True(UniqueConflicts.TryGetMessage(
            UniqueViolation(ListingSlotConflict.ConstraintName), out var message));
        Assert.Equal(ListingSlotConflict.Message, message);
    }

    [Fact]
    public void KhongNhanDien_RangBuocKhacHoacLoiKhac()
    {
        Assert.False(UniqueConflicts.TryGetMessage(UniqueViolation("IX_Listings_Slug"), out _));
        Assert.False(UniqueConflicts.TryGetMessage(new DbUpdateException("x", new Exception()), out _));
        Assert.False(UniqueConflicts.TryGetMessage(new InvalidOperationException(), out _));
    }

    [Theory]
    [InlineData("IX_ListingInvitations_ListingId_SavedSearchId")]
    [InlineData("UX_ListingInquiries_OpenPerUser")]
    public async Task Middleware_ViPhamDuyNhatCuaGhepDoi_Tra409(string constraint)
    {
        var ctx = new DefaultHttpContext();
        ctx.Response.Body = new MemoryStream();
        var mw = new DomainExceptionMiddleware(_ => throw UniqueViolation(constraint));

        await mw.InvokeAsync(ctx);

        Assert.Equal(StatusCodes.Status409Conflict, ctx.Response.StatusCode);
        ctx.Response.Body.Position = 0;
        using var doc = await JsonDocument.ParseAsync(ctx.Response.Body);
        UniqueConflicts.TryGetMessage(UniqueViolation(constraint), out var expected);
        Assert.Equal(expected, doc.RootElement.GetProperty("detail").GetString());
    }
}
