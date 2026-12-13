using Microsoft.AspNetCore.Http;
using ZootopiaAio.Web.Contracts.Images;
using ZootopiaAio.Web.Features.Images;

namespace ZootopiaAio.Web.Tests.Images;

public sealed class UploadImageValidatorTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0x01];
    private static readonly byte[] WebP = [0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50];

    private readonly UploadImageValidator _validator = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static TheoryData<byte[]> AcceptedFormats => [Png, Jpeg, WebP];

    [Theory]
    [MemberData(nameof(AcceptedFormats))]
    public async Task Validate_AcceptedFormat_IsValid(byte[] header)
    {
        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, File(header)), Ct);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_Gif_IsInvalid()
    {
        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, File("GIF89a"u8.ToArray())), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_HtmlNamedPng_IsInvalid()
    {
        var file = File("<script>alert(1)</script>"u8.ToArray(), "image.png");

        var result = await _validator.ValidateAsync(Request(ImageKind.ModAvatar, file), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_RiffWithoutWebP_IsInvalid()
    {
        byte[] wave = [0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x41, 0x56, 0x45];

        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, File(wave)), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_EmptyFile_IsInvalid()
    {
        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, File([])), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_ExactlyMaxSize_IsValid()
    {
        var file = File(Padded(Png, ImagesApi.MaxImageBytes));

        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, file), Ct);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_OverMaxSize_IsInvalid()
    {
        var file = File(Padded(Png, ImagesApi.MaxImageBytes + 1));

        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, file), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_MissingFile_IsInvalid()
    {
        var result = await _validator.ValidateAsync(Request(ImageKind.BotAvatar, null), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_MissingKind_IsInvalid()
    {
        var result = await _validator.ValidateAsync(Request(null, File(Png)), Ct);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_UnknownKind_IsInvalid()
    {
        var result = await _validator.ValidateAsync(Request((ImageKind)42, File(Png)), Ct);

        Assert.False(result.IsValid);
    }

    private static byte[] Padded(byte[] header, long length)
    {
        var bytes = new byte[length];
        header.CopyTo(bytes, 0);
        return bytes;
    }

    private static FormFile File(byte[] bytes, string fileName = "image")
    {
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, ImagesApi.FileField, fileName);
    }

    private static UploadImageRequest Request(ImageKind? kind, IFormFile? file)
    {
        return new UploadImageRequest { Kind = kind, File = file };
    }
}
