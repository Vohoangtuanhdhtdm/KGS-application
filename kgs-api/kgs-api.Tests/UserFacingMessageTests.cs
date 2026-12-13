using System.Text.Json.Nodes;
using kgs_api.Domain.Rules;
using kgs_api.Services;
using kgs_api.Services.Assistant;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using static kgs_api.Common.Common;
using static kgs_api.Domain.Enums;

namespace kgs_api.Tests;

/// <summary>Thông báo trả về cho người dùng phải là tiếng Việt dễ hiểu: không lộ tên enum,
/// tên dịch vụ bên thứ ba (Groq, Cloudinary) hay chi tiết kỹ thuật như MIME type.</summary>
public class UserFacingMessageTests
{
    [Theory]
    [InlineData(ListingStatus.Pending, "Chờ duyệt")]
    [InlineData(ListingStatus.Approved, "Đang hiển thị")]
    [InlineData(ListingStatus.Rejected, "Bị từ chối")]
    [InlineData(ListingStatus.Closed, "Đã đóng")]
    [InlineData(ListingStatus.Draft, "Bản nháp")]
    [InlineData(ListingStatus.ChangesRequested, "Cần chỉnh sửa")]
    public void TrangThaiTin_CoNhanTiengViet(ListingStatus status, string expected)
    {
        Assert.Equal(expected, ListingStatusText.Label(status));
    }

    [Fact]
    public void MoiTrangThaiTin_DeuCoNhan_KhongTraVeTenEnum()
    {
        foreach (var status in Enum.GetValues<ListingStatus>())
            Assert.NotEqual(status.ToString(), ListingStatusText.Label(status));
    }

    [Fact]
    public void AnhSaiDinhDang_BaoLoiDeHieu_KhongLoMimeType()
    {
        var ex = Assert.Throws<ValidationFailedException>(
            () => CloudinaryFileStorageService.ValidateImage(1000, "image/gif"));
        Assert.Equal("Chỉ nhận ảnh JPG, PNG, WebP hoặc HEIC.", ex.Message);
    }

    [Fact]
    public void AnhHopLe_KhongBaoLoi()
    {
        CloudinaryFileStorageService.ValidateImage(1000, "image/jpeg");
    }

    [Fact]
    public void AnhQuaLon_BaoGioiHan()
    {
        var ex = Assert.Throws<ValidationFailedException>(
            () => CloudinaryFileStorageService.ValidateImage(11L * 1024 * 1024, "image/png"));
        Assert.Equal("Ảnh vượt quá 10 MB. Vui lòng chọn ảnh nhỏ hơn.", ex.Message);
    }

    [Fact]
    public async Task TroLyChuaCauHinh_KhongLoTenDichVu()
    {
        var client = new GroqChatClient(new HttpClient(), Options.Create(new GroqSettings()),
            NullLogger<GroqChatClient>.Instance);
        var ex = await Assert.ThrowsAsync<GroqUnavailableException>(
            () => client.CompleteJsonAsync("s", "u", "x", new JsonObject(), CancellationToken.None));
        Assert.DoesNotContain("Groq", ex.Message);
        Assert.DoesNotContain("khoá", ex.Message);
    }
}
