namespace ZootopiaAio.Web.Contracts.EditContent;

/// <summary>
/// The contract between the server's editing endpoints and the App. Shared so the routes cannot drift
/// between the two.
/// </summary>
public static class EditContentApi
{
    /// <summary>Route prefix of every editing endpoint, and the route the editable content is read from.</summary>
    public const string ContentPath = "/bff/content";

    /// <summary>Route of the Rules section, relative to <see cref="ContentPath" />.</summary>
    public const string RulesPath = "rules";

    /// <summary>Route of the Other rules section, relative to <see cref="ContentPath" />.</summary>
    public const string OtherRulesPath = "other-rules";

    /// <summary>Route of the ZPD rules section, relative to <see cref="ContentPath" />.</summary>
    public const string ZpdRulesPath = "zpd-rules";

    /// <summary>Route of the Channels section, relative to <see cref="ContentPath" />.</summary>
    public const string ChannelsPath = "channels";

    /// <summary>Route of the Roles section, relative to <see cref="ContentPath" />.</summary>
    public const string RolesPath = "roles";

    /// <summary>Route of the Bots section, relative to <see cref="ContentPath" />.</summary>
    public const string BotsPath = "bots";

    /// <summary>Route of the Minor bots section, relative to <see cref="ContentPath" />.</summary>
    public const string MinorBotsPath = "minor-bots";

    /// <summary>Route of the Moderators section, relative to <see cref="ContentPath" />.</summary>
    public const string ModeratorsPath = "moderators";
}
