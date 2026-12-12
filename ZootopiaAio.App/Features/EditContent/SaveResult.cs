namespace ZootopiaAio.App.Features.EditContent;

/// <summary>The outcome of saving a section.</summary>
public closed record class SaveResult;

/// <summary>Saved or unchanged. Send <see cref="Version" /> with the next save.</summary>
public sealed record SaveSucceeded(int Version) : SaveResult;

/// <summary>Someone else saved first. Nothing was saved.</summary>
public sealed record SaveConflict(string Message) : SaveResult;

/// <summary>Validation failed. Nothing was saved.</summary>
public sealed record SaveInvalid(FieldErrors Errors) : SaveResult;
