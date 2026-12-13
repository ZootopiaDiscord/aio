using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.App.Features.EditContent.Sections.Moderators;

/// <summary>Mutable copy of <see cref="ModeratorsContent" /> for form binding.</summary>
internal sealed class ModeratorsForm : ISectionForm<ModeratorsForm, ModeratorsContent>
{
    public List<ModeratorForm> Items { get; } = [];

    public static ModeratorsForm From(ModeratorsContent content)
    {
        var form = new ModeratorsForm();
        form.Items.AddRange(content.Items.Select(ModeratorForm.From));
        return form;
    }

    public ModeratorsContent ToContent()
    {
        return new ModeratorsContent { Items = [.. Items.Select(m => m.ToModerator())] };
    }
}

internal sealed class ModeratorForm
{
    public string Name { get; set; } = string.Empty;

    public string DiscordId { get; set; } = string.Empty;

    /// <summary>Key of the uploaded avatar, set by the <see cref="Components.ImagePicker" />.</summary>
    public string? AvatarKey { get; set; }

    public static ModeratorForm From(Moderator moderator)
    {
        return new ModeratorForm
        {
            Name = moderator.Name,
            DiscordId = moderator.DiscordId,
            AvatarKey = moderator.AvatarKey
        };
    }

    public Moderator ToModerator()
    {
        return new Moderator
        {
            Name = Name,
            DiscordId = DiscordId,
            AvatarKey = AvatarKey
        };
    }
}
