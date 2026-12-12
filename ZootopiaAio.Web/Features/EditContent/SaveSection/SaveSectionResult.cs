namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>The outcome of a <see cref="SaveSectionCommand{TContent}" />.</summary>
public closed record class SaveSectionResult;

/// <summary>The content was replaced and the section is now at <paramref name="Version" />.</summary>
public sealed record Saved(int Version) : SaveSectionResult;

/// <summary>The content equals the stored content, so nothing changed and the section stays at <paramref name="Version" />.</summary>
public sealed record Unchanged(int Version) : SaveSectionResult;

/// <summary>Someone else saved the section since the mod read it, so nothing was saved.</summary>
public sealed record Conflict : SaveSectionResult;
