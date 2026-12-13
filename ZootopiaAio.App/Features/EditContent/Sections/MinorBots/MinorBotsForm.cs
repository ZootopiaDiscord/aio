using ZootopiaAio.Web.Contracts.EditContent;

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

    public MinorBotsContent ToContent()
    {
        return new MinorBotsContent { Items = [.. Items.Select(b => b.ToMinorBot())] };
    }
}

internal sealed class MinorBotForm
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Key of the uploaded image, set by the <see cref="Components.ImagePicker" />.</summary>
    public string? ImageKey { get; set; }

    public string Description { get; set; } = string.Empty;

    public static MinorBotForm From(MinorBot bot)
    {
        return new MinorBotForm
        {
            Name = bot.Name,
            ImageKey = bot.ImageKey,
            Description = bot.Description
        };
    }

    public MinorBot ToMinorBot()
    {
        return new MinorBot
        {
            Name = Name,
            ImageKey = ImageKey,
            Description = Description
        };
    }
}
