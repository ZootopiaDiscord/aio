using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Features.EditContent.Sections.Channels;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveChannelsValidatorTests
{
    private readonly SaveChannelsValidator _validator = new();

    [Fact]
    public void Validate_ValidCategories_IsValid()
    {
        var result = _validator.Validate(Request(
            Category("General", Channel()),
            Category("After dark", Channel() with { Audience = ChannelAudience.Verified | ChannelAudience.Nsfw })));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_DuplicateCategoryNames_IsInvalid()
    {
        var result = _validator.Validate(Request(Category("General", Channel()), Category("General", Channel())));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "Each category needs a different name.");
    }

    [Theory]
    [InlineData("<u>general</u>")]
    [InlineData("<script>alert(1)</script>")]
    public void Validate_TagInChannelDescription_IsInvalid(string description)
    {
        var result = _validator.Validate(Request(Category("General", Channel() with { Description = description })));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234")]
    [InlineData("164188105031680000x")]
    [InlineData("123456789012345678901")]
    public void Validate_InvalidDiscordId_IsInvalid(string id)
    {
        var result = _validator.Validate(Request(Category("General", Channel() with { Id = id })));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_UndefinedAudience_IsInvalid()
    {
        var result = _validator.Validate(Request(Category("General", Channel() with { Audience = (ChannelAudience)4 })));

        Assert.False(result.IsValid);
    }

    private static Channel Channel()
    {
        return new Channel { Name = "general", Id = "164188105031680000", Description = "Talk about anything." };
    }

    private static ChannelCategory Category(string name, params Channel[] channels)
    {
        return new ChannelCategory { Name = name, Channels = channels };
    }

    private static SaveChannelsRequest Request(params ChannelCategory[] categories)
    {
        return new SaveChannelsRequest { Version = 0, Content = new ChannelsContent { Categories = categories } };
    }
}
