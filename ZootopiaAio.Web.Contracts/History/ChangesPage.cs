namespace ZootopiaAio.Web.Contracts.History;

/// <summary>One page of the audit list, newest first.</summary>
public sealed record ChangesPage
{
    /// <summary>At most <see cref="HistoryApi.PageSize" /> entries.</summary>
    public required IReadOnlyList<ChangeSummary> Items { get; init; }

    /// <summary>Number of entries on all pages together, for the same section filter.</summary>
    public required int TotalCount { get; init; }
}
