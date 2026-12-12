namespace ZootopiaAio.App.Features.EditContent;

/// <summary>Mutable copy of a section's content for form binding, used by <see cref="SectionEditor{TForm,TContent}" />.</summary>
public interface ISectionForm<out TForm, TContent>
    where TForm : ISectionForm<TForm, TContent>
{
    /// <summary>Create a form holding a copy of <paramref name="content" />.</summary>
    static abstract TForm From(TContent content);

    /// <summary>Create the content to save from the form's current values.</summary>
    TContent ToContent();
}
