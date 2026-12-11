using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Contracts.EditContent;

// The state of one section. Audit entries store it as JSON, and SchemaVersion records the shape of that JSON.
// Raise a section's SchemaVersion only when old JSON no longer fits, and add an upgrader from the previous version.

public sealed record RulesContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<RuleItem> Items { get; init; }
}

public sealed record OtherRulesContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<string> Items { get; init; }
}

public sealed record ZpdRulesContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<RuleItem> Items { get; init; }
}

public sealed record ChannelsContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<ChannelCategory> Categories { get; init; }
}

public sealed record RolesContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<Role> Items { get; init; }
}

public sealed record BotsContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<Bot> Items { get; init; }
}

public sealed record MinorBotsContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<MinorBot> Items { get; init; }
}

public sealed record ModeratorsContent
{
    public const int SchemaVersion = 1;

    public required IReadOnlyList<Moderator> Items { get; init; }
}
