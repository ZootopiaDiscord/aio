using Microsoft.AspNetCore.Components;

namespace ZootopiaAio.App.Features.EditContent;

/// <summary>
/// What a section's fields need from <see cref="SectionEditor{TForm,TContent}" />: the form to bind, the server
/// errors of the last save, and <see cref="OnChange" />, which list editors call when entries move, so errors
/// stuck to old indexes disappear.
/// </summary>
public sealed record SectionEditorContext<TForm>(TForm Form, FieldErrors Errors, EventCallback OnChange);
