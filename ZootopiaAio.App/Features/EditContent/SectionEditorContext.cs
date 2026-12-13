using Microsoft.AspNetCore.Components;

namespace ZootopiaAio.App.Features.EditContent;

/// <summary>What a section's fields need from <see cref="SectionEditor{TForm,TContent}" />.</summary>
/// <param name="Form">The form to bind.</param>
/// <param name="Errors">Server errors of the last save.</param>
/// <param name="OnChange">Called by list editors when entries move, so errors stuck to old indexes disappear.</param>
/// <param name="ImageUrls">Preview URL of every image key the section has loaded or uploaded.</param>
public sealed record SectionEditorContext<TForm>(
    TForm Form,
    FieldErrors Errors,
    EventCallback OnChange,
    Dictionary<string, string> ImageUrls);
