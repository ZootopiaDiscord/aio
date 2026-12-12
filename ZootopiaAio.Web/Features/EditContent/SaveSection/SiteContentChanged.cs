using FastEndpoints;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>Published after a save has committed new content for a section.</summary>
public sealed record SiteContentChanged : IEvent;
