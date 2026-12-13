using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Contracts.History;

/// <summary>One audit entry without its content, as the audit list shows it.</summary>
public sealed record ChangeSummary
{
    public required long Id { get; init; }
    public required ContentSection Section { get; init; }

    /// <summary>Display name of the mod at the time of the save.</summary>
    public required string ChangedByName { get; init; }

    public required DateTimeOffset ChangedAt { get; init; }

    /// <summary>The entry whose content a restore brought back, or <c>null</c> for an ordinary save.</summary>
    public long? RestoredFromId { get; init; }
}
