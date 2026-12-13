using FastEndpoints;
using Microsoft.AspNetCore.Http;
using ZootopiaAio.Web.Contracts.Images;

namespace ZootopiaAio.Web.Features.Images;

/// <summary>
/// Multipart form of an image upload. Nullable, so a missing field gets a 400 instead of a default value.
/// </summary>
public sealed record UploadImageRequest
{
    [BindFrom(ImagesApi.KindField)]
    public ImageKind? Kind { get; init; }

    [BindFrom(ImagesApi.FileField)]
    public IFormFile? File { get; init; }
}
