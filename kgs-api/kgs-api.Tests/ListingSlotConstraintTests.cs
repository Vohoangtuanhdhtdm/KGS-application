using System.Text.Json;
using kgs_api.Common;
using kgs_api.Data;
using kgs_api.Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql;
using static kgs_api.Common.Common;

namespace kgs_api.Tests;

/// <summary>NFR-11 / BR-01: mỗi chỗ (cả bất động sản, hoặc một căn) chỉ có MỘT tin sống
/// (Chờ duyệt hoặc Đã duyệt), và yêu cầu thua cuộc đua phải nhận 409 chứ không phải 500.</summary>
public class ListingSlotConstraintTests
{
    private static ApplicationDbContext NewContext() => new(
        new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=khong-ket-noi;Database=x", o => o.UseNetTopologySuite()).Options);

    [Fact]
    public void ChiMucMotTinSong_CoiAssetUnitIdRongLaTrung()
    {
        using var db = NewContext();
        // Model thiết kế (giống model mà migration dùng): model chạy đã lược các chú thích
        // chỉ dùng cho DDL như NULLS NOT DISTINCT.
        var model = db.GetService<IDesignTimeModel>().Model;
        var index = model.FindEntityType(typeof(Listing))!.GetIndexes()
            .Single(i => i.GetDatabaseName() == ListingSlotConflict.ConstraintName);

        Assert.True(index.IsUnique);
        Assert.Equal(new[] { nameof(Listing.AssetId), nameof(Listing.AssetUnitId) },
            index.Properties.Select(p => p.Name));
        Assert.Equal("\"Status\" IN (1, 2)", index.GetFilter());
        // Mặc định PostgreSQL coi hai NULL là khác nhau → hai tin sống cho cùng một bất động
        // sản (AssetUnitId rỗng) lọt qua chỉ mục. NULLS NOT DISTINCT bịt đúng lỗ đó.
        Assert.False(index.GetAreNullsDistinct() ?? true);
    }

    private static DbUpdateException UniqueViolation(string constraint) =>
        new("save failed", new PostgresException(
            "duplicate key value violates unique constraint", "ERROR", "ERROR",
            PostgresErrorCodes.UniqueViolation, constraintName: constraint));

    [Fact]
    public void NhanDien_ViPhamChiMucMotTinSong()
    {
        Assert.True(ListingSlotConflict.IsViolation(UniqueViolation(ListingSlotConflict.ConstraintName)));
        Assert.False(ListingSlotConflict.IsViolation(UniqueViolation("IX_Listings_Slug")));
        Assert.False(ListingSlotConflict.IsViolation(new DbUpdateException("x", new Exception())));
        Assert.False(ListingSlotConflict.IsViolation(new InvalidOperationException()));
    }

    [Fact]
    public async Task Middleware_ViPhamChiMucMotTinSong_Tra409CungThongDiepVoiKiemTraDichVu()
    {
        var ctx = new DefaultHttpContext();
        ctx.Response.Body = new MemoryStream();
        var mw = new DomainExceptionMiddleware(
            _ => throw UniqueViolation(ListingSlotConflict.ConstraintName));

        await mw.InvokeAsync(ctx);

        Assert.Equal(StatusCodes.Status409Conflict, ctx.Response.StatusCode);
        ctx.Response.Body.Position = 0;
        using var doc = await JsonDocument.ParseAsync(ctx.Response.Body);
        Assert.Equal(ListingSlotConflict.Message, doc.RootElement.GetProperty("detail").GetString());
        Assert.StartsWith("Địa chỉ này đã có một tin", ListingSlotConflict.Message);
    }

    [Fact]
    public async Task Middleware_ViPhamRangBuocKhac_KhongNuotLoi()
    {
        var ctx = new DefaultHttpContext();
        var mw = new DomainExceptionMiddleware(_ => throw UniqueViolation("IX_Listings_Slug"));

        await Assert.ThrowsAsync<DbUpdateException>(() => mw.InvokeAsync(ctx));
    }
}
