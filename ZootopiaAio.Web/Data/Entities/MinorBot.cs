namespace ZootopiaAio.Web.Data.Entities;

public sealed class MinorBot
{
    public int Id { get; set; }
    public int Position { get; set; }
    public required string Name { get; set; }

    /// <summary>Key of the bot's image in the image store, or <c>null</c> when it has none.</summary>
    public string? ImageKey { get; set; }

    public required string Description { get; set; }
}
