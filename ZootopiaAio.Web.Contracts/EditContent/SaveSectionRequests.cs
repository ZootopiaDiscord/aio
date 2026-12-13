namespace ZootopiaAio.Web.Contracts.EditContent;

public sealed record SaveRulesRequest
{
    public required int Version { get; init; }
    public required RulesContent Content { get; init; }
}

public sealed record SaveOtherRulesRequest
{
    public required int Version { get; init; }
    public required OtherRulesContent Content { get; init; }
}

public sealed record SaveZpdRulesRequest
{
    public required int Version { get; init; }
    public required ZpdRulesContent Content { get; init; }
}

public sealed record SaveChannelsRequest
{
    public required int Version { get; init; }
    public required ChannelsContent Content { get; init; }
}

public sealed record SaveRolesRequest
{
    public required int Version { get; init; }
    public required RolesContent Content { get; init; }
}

public sealed record SaveBotsRequest
{
    public required int Version { get; init; }
    public required BotsContent Content { get; init; }
}

public sealed record SaveMinorBotsRequest
{
    public required int Version { get; init; }
    public required MinorBotsContent Content { get; init; }
}

public sealed record SaveModeratorsRequest
{
    public required int Version { get; init; }
    public required ModeratorsContent Content { get; init; }
}

/// <summary>
/// The answer to a successful save. The editor sends <see cref="Version" /> with its next save of the section.
/// </summary>
public sealed record SaveSectionResponse
{
    public required int Version { get; init; }

    /// <summary>The audit entry the save wrote, or <c>null</c> when the content was unchanged.</summary>
    public long? ChangeId { get; init; }
}
