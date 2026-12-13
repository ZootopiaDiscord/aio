using System.Collections.ObjectModel;

namespace ZootopiaAio.Web.Contracts.EditContent;

/// <summary>
/// Everything the App's editors show: each section's content together with its current version, which the
/// editor sends back when it saves the section.
/// </summary>
public sealed record EditableContent
{
    public required VersionedContent<RulesContent> Rules { get; init; }
    public required VersionedContent<OtherRulesContent> OtherRules { get; init; }
    public required VersionedContent<ZpdRulesContent> ZpdRules { get; init; }
    public required VersionedContent<ChannelsContent> Channels { get; init; }
    public required VersionedContent<RolesContent> Roles { get; init; }
    public required VersionedContent<BotsContent> Bots { get; init; }
    public required VersionedContent<MinorBotsContent> MinorBots { get; init; }
    public required VersionedContent<ModeratorsContent> Moderators { get; init; }
}

/// <summary>A section's content, the version it was read at, and preview URLs for its images.</summary>
public sealed record VersionedContent<TContent>
{
    public required int Version { get; init; }
    public required TContent Content { get; init; }

    /// <summary>
    /// Public URL of every image key in <see cref="Content" />. Empty for sections without images. Kept out of the
    /// content itself, which is the audit snapshot and stores keys only.
    /// </summary>
    public IReadOnlyDictionary<string, string> ImageUrls { get; init; } = ReadOnlyDictionary<string, string>.Empty;
}
