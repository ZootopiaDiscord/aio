using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.Sections.MinorBots;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveMinorBotsValidatorTests
{
    private readonly SaveMinorBotsValidator _validator = new();

    [Theory]
    [InlineData("bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.webp")]
    public void Validate_ValidBot_IsValid(string imageKey)
    {
        var result = _validator.Validate(Request(Bot() with { ImageKey = imageKey }));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("bot-avatars/disboard.jpg")]
    [InlineData("mod-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    public void Validate_InvalidImageKey_IsInvalid(string? imageKey)
    {
        var result = _validator.Validate(Request(Bot() with { ImageKey = imageKey }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_TagInName_IsInvalid()
    {
        var result = _validator.Validate(Request(Bot() with { Name = "<u>Disboard</u>" }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_ScriptInDescription_IsInvalid()
    {
        var result = _validator.Validate(Request(Bot() with { Description = "<script>alert(1)</script>" }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyDescription_IsInvalid()
    {
        var result = _validator.Validate(Request(Bot() with { Description = string.Empty }));

        Assert.False(result.IsValid);
    }

    private static MinorBot Bot()
    {
        return new MinorBot
        {
            Name = "Disboard",
            ImageKey = "bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png",
            Description = "Bumps the server."
        };
    }

    private static SaveMinorBotsRequest Request(params MinorBot[] bots)
    {
        return new SaveMinorBotsRequest { Version = 0, Content = new MinorBotsContent { Items = bots } };
    }
}
