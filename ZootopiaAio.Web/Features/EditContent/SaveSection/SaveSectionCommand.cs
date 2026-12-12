using FastEndpoints;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>
/// Replace one section's content, provided <paramref name="Version" /> is still the section's current version.
/// </summary>
/// <param name="Version">The version the mod's edit is based on.</param>
/// <param name="Content">The section's new content.</param>
/// <param name="ChangedBy">The mod who saves, recorded in the audit log.</param>
public sealed record SaveSectionCommand<TContent>(int Version, TContent Content, ChangedBy ChangedBy)
    : ICommand<SaveSectionResult>;
