using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.App.Features.EditContent.Sections.MinorBots;

/// <summary>Mutable copy of <see cref="MinorBotsContent" /> for form binding.</summary>
internal sealed class MinorBotsForm : ISectionForm<MinorBotsForm, MinorBotsContent>
{
    public List<MinorBotForm> Items { get; } = [];

    public static MinorBotsForm From(MinorBotsContent content)
    {
        var form = new MinorBotsForm();
        form.Items.AddRange(content.Items.Select(MinorBotForm.From));
        return form;
    }

    public MinorBotsContent ToContent() => new() { Items = [.. Items.Select(b => b.ToMinorBot())] };
}

internal sealed class MinorBotForm
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Carried over unchanged until the editor can upload images.</summary>
    public string? ImageKey { get; set; }

    public string Description { get; set; } = string.Empty;

    public static MinorBotForm From(MinorBot bot) => new()
    {
        Name = bot.Name,
        ImageKey = bot.ImageKey,
        Description = bot.Description
    };

    public MinorBot ToMinorBot() => new()
    {
        Name = Name,
        ImageKey = ImageKey,
        Description = Description
    };
}
