namespace ZootopiaAio.App.Features.EditContent;

/// <summary>The outcome of saving a section.</summary>
internal closed record class SaveResult;

/// <summary>Saved or unchanged. Send <see cref="Version" /> with the next save.</summary>
internal sealed record SaveSucceeded(int Version) : SaveResult;

/// <summary>Someone else saved first. Nothing was saved.</summary>
internal sealed record SaveConflict(string Message) : SaveResult;

/// <summary>Validation failed. Nothing was saved.</summary>
internal sealed record SaveInvalid(FieldErrors Errors) : SaveResult;
