namespace ZootopiaAio.App.Features.EditContent;

/// <summary>Hints shown above a section's fields, saying which markup its texts allow.</summary>
public static class MarkupHints
{
    /// <summary>For sections whose texts allow the landing page's markup.</summary>
    public const string Allowed = "Allowed markup: <channel>name</>, <command>/name</> and <u>text</u>.";

    /// <summary>For sections whose texts the landing page shows as plain text.</summary>
    public const string PlainText = "Plain text only. Tags are not allowed.";
}
