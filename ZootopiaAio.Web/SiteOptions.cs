namespace ZootopiaAio.Web;

/// <summary>
/// Values the site needs that are deployment specific rather than content.
/// </summary>
/// <param name="InviteUrl">Discord invite link the join button points to.</param>
/// <param name="ServerId">ID of the Discord server the channel links point to.</param>
public sealed record SiteOptions(string InviteUrl, string ServerId);