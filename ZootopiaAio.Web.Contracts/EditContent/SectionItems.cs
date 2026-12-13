namespace ZootopiaAio.Web.Contracts.EditContent;

// Entries of the sections that carry images. They hold image keys, so audit snapshots stay valid when the
// public image URL changes. The landing page has its own types of the same names, which carry full URLs.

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
