using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>
/// Read and replace the content of one section, so <see cref="SaveSectionHandler{TContent}" /> can save every
/// section the same way.
/// </summary>
public interface ISectionStore<TContent>
{
    ContentSection Section { get; }

    /// <summary>The section's current schema version, written into every audit entry.</summary>
    int SchemaVersion { get; }

    /// <summary>
    /// Read the section's stored content.
    /// </summary>
    Task<TContent> ReadAsync(CancellationToken ct);

    /// <summary>
    /// Replace the section's stored content with <paramref name="content" />. New rows are only added to the
    /// context, so they are written by the caller's <c>SaveChangesAsync</c>.
    /// </summary>
    Task ReplaceAsync(TContent content, CancellationToken ct);
}
