using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.App.Features.EditContent.Sections.Channels;

/// <summary>Mutable copy of <see cref="ChannelsContent" /> for form binding.</summary>
internal sealed class ChannelsForm : ISectionForm<ChannelsForm, ChannelsContent>
{
    public List<ChannelCategoryForm> Categories { get; } = [];

    public static ChannelsForm From(ChannelsContent content)
    {
        var form = new ChannelsForm();
        form.Categories.AddRange(content.Categories.Select(ChannelCategoryForm.From));
        return form;
    }

    public ChannelsContent ToContent()
    {
        return new ChannelsContent { Categories = [.. Categories.Select(c => c.ToCategory())] };
    }
}

internal sealed class ChannelCategoryForm
{
    public string Name { get; set; } = string.Empty;

    public AudienceForm Audience { get; } = new();

    public List<ChannelForm> Channels { get; } = [];

    public static ChannelCategoryForm From(ChannelCategory category)
    {
        var form = new ChannelCategoryForm { Name = category.Name };
        form.Audience.Set(category.Audience);
        form.Channels.AddRange(category.Channels.Select(ChannelForm.From));
        return form;
    }

    public ChannelCategory ToCategory()
    {
        return new ChannelCategory
        {
            Name = Name,
            Audience = Audience.ToAudience(),
            Channels = [.. Channels.Select(c => c.ToChannel())]
        };
    }
}

internal sealed class ChannelForm
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Discord channel ID.</summary>
    public string Id { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public AudienceForm Audience { get; } = new();

    public static ChannelForm From(Channel channel)
    {
        var form = new ChannelForm { Name = channel.Name, Id = channel.Id, Description = channel.Description };
        form.Audience.Set(channel.Audience);
        return form;
    }

    public Channel ToChannel()
    {
        return new Channel
        {
            Name = Name,
            Id = Id,
            Description = Description,
            Audience = Audience.ToAudience()
        };
    }
}

/// <summary><see cref="ChannelAudience" /> flags as one bool per checkbox.</summary>
public sealed class AudienceForm
{
    public bool Verified { get; set; }

    public bool Nsfw { get; set; }

    public void Set(ChannelAudience audience)
    {
        Verified = audience.HasFlag(ChannelAudience.Verified);
        Nsfw = audience.HasFlag(ChannelAudience.Nsfw);
    }

    public ChannelAudience ToAudience()
    {
        return (Verified ? ChannelAudience.Verified : ChannelAudience.Everyone) |
               (Nsfw ? ChannelAudience.Nsfw : ChannelAudience.Everyone);
    }
}
