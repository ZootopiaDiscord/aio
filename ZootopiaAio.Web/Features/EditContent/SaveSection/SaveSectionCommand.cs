using FastEndpoints;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>
/// Replace one section's content, provided <paramref name="Version" /> is still the section's current version.
/// </summary>
/// <param name="Version">The version the mod's edit is based on.</param>
/// <param name="Content">The section's new content.</param>
/// <param name="ChangedBy">The mod who saves, recorded in the audit log.</param>
/// <param name="RestoredFromId">The audit entry whose content is restored, or <c>null</c> for an ordinary save.</param>
public sealed record SaveSectionCommand<TContent>(int Version, TContent Content, ChangedBy ChangedBy, long? RestoredFromId)
    : ICommand<SaveSectionResult>;
