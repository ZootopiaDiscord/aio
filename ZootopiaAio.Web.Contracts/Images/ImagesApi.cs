using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Contracts.Images;

/// <summary>
/// Route and form fields of the image upload, shared by the server and the App.
/// </summary>
public static class ImagesApi
{
    /// <summary>Route of the image upload, relative to <see cref="EditContentApi.ContentPath" />.</summary>
    public const string ImagesPath = "images";

    public const string KindField = "kind";
    public const string FileField = "file";

    /// <summary>Largest accepted image, in bytes.</summary>
    public const long MaxImageBytes = 2 * 1024 * 1024;
}
