using System.Text.Json;

namespace ZootopiaAio.Web.Contracts.History;

/// <summary>
/// One audit entry with the state its save produced and the state before it, for the App's diff. Both are the
/// section's content in its current shape.
/// </summary>
public sealed record ChangeDetail
{
    public required ChangeSummary Change { get; init; }

    /// <summary>The section's content after this entry's save.</summary>
    public required JsonElement Content { get; init; }

    /// <summary>
    /// The section's content before this entry's save: the previous entry's content, or an empty section for a
    /// section's first entry.
    /// </summary>
    public required JsonElement PreviousContent { get; init; }

    /// <summary>The section's version now, sent with a restore.</summary>
    public required int CurrentVersion { get; init; }

    /// <summary>Whether this is the section's newest entry, whose content is already live.</summary>
    public required bool IsLatest { get; init; }
}
