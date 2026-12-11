using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Data.Entities;

public sealed class Channel
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public ChannelCategory Category { get; set; } = null!;
    public int Position { get; set; }
    public required string Name { get; set; }
    public required string DiscordId { get; set; }
    public required string Description { get; set; }
    public ChannelAudience Audience { get; set; }
}
