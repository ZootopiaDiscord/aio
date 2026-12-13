using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.App.Features.EditContent.Sections.Bots;

/// <summary>Mutable copy of <see cref="BotsContent" /> for form binding.</summary>
internal sealed class BotsForm : ISectionForm<BotsForm, BotsContent>
{
    public List<BotForm> Items { get; } = [];

    public static BotsForm From(BotsContent content)
    {
        var form = new BotsForm();
        form.Items.AddRange(content.Items.Select(BotForm.From));
        return form;
    }

    public BotsContent ToContent()
    {
        return new BotsContent { Items = [.. Items.Select(b => b.ToBot())] };
    }
}

internal sealed class BotForm
{
    public string Name { get; set; } = string.Empty;

    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Key of the uploaded image, set by the <see cref="Components.ImagePicker" />.</summary>
    public string? ImageKey { get; set; }

    public List<string> Purposes { get; } = [];

    public string Description { get; set; } = string.Empty;

    public static BotForm From(Bot bot)
    {
        var form = new BotForm
        {
            Name = bot.Name,
            OriginalName = bot.OriginalName,
            ImageKey = bot.ImageKey,
            Description = bot.Description
        };
        form.Purposes.AddRange(bot.Purposes);
        return form;
    }

    public Bot ToBot()
    {
        return new Bot
        {
            Name = Name,
            OriginalName = OriginalName,
            ImageKey = ImageKey,
            Purposes = [.. Purposes],
            Description = Description
        };
    }
}
