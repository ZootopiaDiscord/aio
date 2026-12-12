namespace ZootopiaAio.App.Features.EditContent;

internal union SaveResult(SaveSucceeded, SaveConflict, SaveInvalid);

/// <summary>Saved or unchanged. Send <see cref="Version" /> with the next save.</summary>
internal sealed record SaveSucceeded(int Version);

/// <summary>Someone else saved first. Nothing was saved.</summary>
internal sealed record SaveConflict(string Message);

/// <summary>Validation failed. Nothing was saved.</summary>
internal sealed record SaveInvalid(FieldErrors Errors);
