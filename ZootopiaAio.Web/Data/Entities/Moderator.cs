namespace ZootopiaAio.Web.Data.Entities;

public sealed class Moderator
{
    public int Id { get; set; }
    public int Position { get; set; }
    public required string Name { get; set; }
    public required string DiscordId { get; set; }

    /// <summary>Key of the moderator's avatar in the image store, or <c>null</c> when it has none.</summary>
    public string? AvatarKey { get; set; }
}
