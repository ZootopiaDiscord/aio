using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Data.Entities;

public sealed class ChannelCategory
{
    public int Id { get; set; }
    public int Position { get; set; }
    public required string Name { get; set; }
    public ChannelAudience Audience { get; set; }
    public List<Channel> Channels { get; set; } = [];
}
