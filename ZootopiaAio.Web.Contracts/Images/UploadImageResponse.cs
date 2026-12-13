namespace ZootopiaAio.Web.Contracts.Images;

public sealed record UploadImageResponse
{
    /// <summary>Key the image is stored under, for example <c>bot-avatars/(guid).png</c>.</summary>
    public required string Key { get; init; }
}
