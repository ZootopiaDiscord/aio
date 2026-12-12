namespace ZootopiaAio.App.Components;

/// <summary>An entry of a <see cref="ListEditor{TItem}" /> with its index.</summary>
public sealed record ListEditorItem<TItem>(TItem Item, int Index);
