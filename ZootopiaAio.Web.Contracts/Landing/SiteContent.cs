using System.Text.Json.Serialization;

namespace ZootopiaAio.Web.Contracts.Landing;

public sealed record SiteContent
{
    public DateOnly? LastRevision { get; init; }
    public required IReadOnlyList<RuleItem> Rules { get; init; }
    public required IReadOnlyList<string> OtherRules { get; init; }
    public required IReadOnlyList<RuleItem> ZpdRules { get; init; }
    public required IReadOnlyList<ChannelCategory> ChannelCategories { get; init; }
    public required IReadOnlyList<Role> Roles { get; init; }
    public required IReadOnlyList<Bot> Bots { get; init; }
    public required IReadOnlyList<MinorBot> MinorBots { get; init; }
    public required IReadOnlyList<Moderator> Moderators { get; init; }
}

public sealed record RuleItem
{
    public required string Text { get; init; }
    public IReadOnlyList<string> SubItems { get; init; } = [];
}

[Flags]
[JsonConverter(typeof(JsonStringEnumConverter<ChannelAudience>))]
public enum ChannelAudience
{
    Everyone = 0,
    Verified = 1,
    Nsfw = 2
}

public sealed record ChannelCategory
{
    public required string Name { get; init; }
    public ChannelAudience Audience { get; init; } = ChannelAudience.Everyone;
    public required IReadOnlyList<Channel> Channels { get; init; }
}

public sealed record Channel
{
    public required string Name { get; init; }
    public required string Id { get; init; }
    public required string Description { get; init; }
    public ChannelAudience Audience { get; init; } = ChannelAudience.Everyone;
}

public sealed record Role
{
    public required string Name { get; init; }
    public required string Description { get; init; }

    [JsonIgnore] public string Slug => Name.Replace(" ", string.Empty).Replace("/", string.Empty).ToLowerInvariant();
}

public sealed record Bot
{
    public required string Name { get; init; }
    public string OriginalName { get; init; } = string.Empty;

    /// <summary>Key of the bot's image in the image store, or <c>null</c> when it has none.</summary>
    public string? ImageKey { get; init; }

    public required IReadOnlyList<string> Purposes { get; init; }
    public required string Description { get; init; }
}

public sealed record MinorBot
{
    public required string Name { get; init; }

    /// <summary>Key of the bot's image in the image store, or <c>null</c> when it has none.</summary>
    public string? ImageKey { get; init; }

    public required string Description { get; init; }
}

public sealed record Moderator
{
    public required string Name { get; init; }
    public required string DiscordId { get; init; }

    /// <summary>Key of the moderator's avatar in the image store, or <c>null</c> when it has none.</summary>
    public string? AvatarKey { get; init; }
}