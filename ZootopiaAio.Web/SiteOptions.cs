namespace ZootopiaAio.Web;

/// <summary>
/// Values the site needs that are deployment specific rather than content.
/// </summary>
/// <param name="InviteUrl">Discord invite link the join button points to.</param>
/// <param name="ServerId">ID of the Discord server the channel links point to.</param>
/// <param name="ImagesBaseUrl">Public URL of the image bucket, without a trailing slash.</param>
public sealed record SiteOptions(string InviteUrl, string ServerId, string ImagesBaseUrl)
{
    /// <summary>Build the public URL of an image from its key. Clients never build image URLs themselves.</summary>
    public string ImageUrl(string key)
    {
        return $"{ImagesBaseUrl}/{key}";
    }
}
