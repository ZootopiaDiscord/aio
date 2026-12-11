namespace ZootopiaAio.Web.Data.Entities;

public sealed class Bot
{
    public int Id { get; set; }
    public int Position { get; set; }
    public required string Name { get; set; }
    public required string OriginalName { get; set; }

    /// <summary>Key of the bot's image in the image store, or <c>null</c> when it has none.</summary>
    public string? ImageKey { get; set; }

    public List<string> Purposes { get; set; } = [];
    public required string Description { get; set; }
}
