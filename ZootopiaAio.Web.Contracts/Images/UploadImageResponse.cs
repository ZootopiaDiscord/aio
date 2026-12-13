namespace ZootopiaAio.Web.Contracts.Images;

public sealed record UploadImageResponse
{
    /// <summary>Key the image is stored under, for example <c>bot-avatars/(guid).png</c>.</summary>
    public required string Key { get; init; }

    /// <summary>Public URL of the image, for the editor's preview.</summary>
    public required string Url { get; init; }
}
