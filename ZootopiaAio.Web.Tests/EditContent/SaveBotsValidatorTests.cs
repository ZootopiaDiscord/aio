using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.Sections.Bots;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveBotsValidatorTests
{
    private readonly SaveBotsValidator _validator = new();

    [Theory]
    [InlineData("bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    [InlineData("bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.jpg")]
    [InlineData("bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.webp")]
    public void Validate_ValidBot_IsValid(string imageKey)
    {
        var result = _validator.Validate(Request(Bot() with { ImageKey = imageKey }));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NoOriginalNameAndNoPurposes_IsValid()
    {
        var result = _validator.Validate(Request(Bot() with { OriginalName = string.Empty, Purposes = [] }));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("bot-avatars/judy-hopps.jpg")]
    [InlineData("mod-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    [InlineData("bot-avatars/3F2504E0-4F89-11D3-9A0C-0305E82C3301.png")]
    [InlineData("bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.gif")]
    [InlineData("bot-avatars/../3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    [InlineData("https://example.com/bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    public void Validate_InvalidImageKey_IsInvalid(string? imageKey)
    {
        var result = _validator.Validate(Request(Bot() with { ImageKey = imageKey }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyPurpose_IsInvalid()
    {
        var result = _validator.Validate(Request(Bot() with { Purposes = ["Verification", string.Empty] }));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("<u>Verification</u>")]
    [InlineData("<script>alert(1)</script>")]
    public void Validate_TagInPurpose_IsInvalid(string purpose)
    {
        var result = _validator.Validate(Request(Bot() with { Purposes = [purpose] }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_TagInDescription_IsInvalid()
    {
        var result = _validator.Validate(Request(Bot() with { Description = "<b>Verifies</b> members." }));

        Assert.False(result.IsValid);
    }

    private static Bot Bot()
    {
        return new Bot
        {
            Name = "Judy Hopps",
            OriginalName = "Carl-bot",
            ImageKey = "bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png",
            Purposes = ["Verification", "Moderation"],
            Description = "Verifies new members."
        };
    }

    private static SaveBotsRequest Request(params Bot[] bots)
    {
        return new SaveBotsRequest { Version = 0, Content = new BotsContent { Items = bots } };
    }
}
