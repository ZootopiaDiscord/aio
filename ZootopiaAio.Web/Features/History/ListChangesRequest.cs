using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.History;

/// <summary>Query of the audit list.</summary>
public sealed record ListChangesRequest
{
    /// <summary>Only entries of this section, or of every section when <c>null</c>.</summary>
    public ContentSection? Section { get; init; }

    /// <summary>The page to read, counted from 1.</summary>
    public int Page { get; init; } = 1;
}
