using FastEndpoints;
using ZootopiaAio.Web.Contracts.Images;
using ZootopiaAio.Web.Features.EditContent;

namespace ZootopiaAio.Web.Features.Images;

/// <summary>
/// Upload an image to the bucket and answer with its key and public URL.
/// </summary>
public sealed class UploadImageEndpoint(B2Storage storage, SiteOptions options) : Endpoint<UploadImageRequest, UploadImageResponse>
{
    public override void Configure()
    {
        Post(ImagesApi.ImagesPath);
        Group<ModGroup>();
        AllowFileUploads();
    }

    public override async Task HandleAsync(UploadImageRequest req, CancellationToken ct)
    {
        // The validator has checked kind, file and format.
        var file = req.File!;
        var format = await ImageFormat.DetectAsync(file, ct)
                     ?? throw new InvalidOperationException("The validator let through an unknown image format.");

        var key = $"{FolderOf(req.Kind!.Value)}/{Guid.NewGuid()}.{format.Extension}";

        await using var content = file.OpenReadStream();
        await storage.UploadAsync(key, content, format.ContentType, ct);

        await Send.OkAsync(new UploadImageResponse { Key = key, Url = options.ImageUrl(key) }, ct);
    }

    // The section validators only accept keys in these folders.
    private static string FolderOf(ImageKind kind)
    {
        return kind switch
        {
            ImageKind.BotAvatar => "bot-avatars",
            ImageKind.ModAvatar => "mod-avatars",
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }
}
