using Microsoft.AspNetCore.Http;

namespace ZootopiaAio.Web.Features.Images;

/// <summary>
/// An image format the upload accepts, recognised by the file's first bytes.
/// </summary>
internal sealed record ImageFormat(string Extension, string ContentType)
{
    private const int HeaderLength = 12;
    private static readonly ImageFormat Png = new("png", "image/png");
    private static readonly ImageFormat Jpeg = new("jpg", "image/jpeg");
    private static readonly ImageFormat WebP = new("webp", "image/webp");

    /// <summary>
    /// Return the format of <paramref name="file" />, or <c>null</c> when it is not a PNG, JPEG or WebP image.
    /// </summary>
    public static async Task<ImageFormat?> DetectAsync(IFormFile file, CancellationToken ct)
    {
        var header = new byte[HeaderLength];

        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAtLeastAsync(header, HeaderLength, false, ct);

        return Detect(header.AsSpan(0, read));
    }

    private static ImageFormat? Detect(ReadOnlySpan<byte> header)
    {
        return header switch
        {
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, ..] => Png,
            [0xFF, 0xD8, 0xFF, ..] => Jpeg,
            // "RIFF", then the file size, then "WEBP".
            [0x52, 0x49, 0x46, 0x46, _, _, _, _, 0x57, 0x45, 0x42, 0x50, ..] => WebP,
            _ => null
        };
    }
}
