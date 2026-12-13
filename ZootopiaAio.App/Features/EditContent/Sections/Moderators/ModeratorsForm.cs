using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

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

    public ModeratorsContent ToContent() => new() { Items = [.. Items.Select(m => m.ToModerator())] };
}

internal sealed class ModeratorForm
{
    public string Name { get; set; } = string.Empty;

    public string DiscordId { get; set; } = string.Empty;

    /// <summary>Carried over unchanged until the editor can upload images.</summary>
    public string? AvatarKey { get; set; }

    public static ModeratorForm From(Moderator moderator) => new()
    {
        Name = moderator.Name,
        DiscordId = moderator.DiscordId,
        AvatarKey = moderator.AvatarKey
    };

    public Moderator ToModerator() => new()
    {
        Name = Name,
        DiscordId = DiscordId,
        AvatarKey = AvatarKey
    };
}
