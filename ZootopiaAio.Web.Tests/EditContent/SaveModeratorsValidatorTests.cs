using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.Sections.Moderators;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveModeratorsValidatorTests
{
    private readonly SaveModeratorsValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("mod-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    public void Validate_ValidModerator_IsValid(string? avatarKey)
    {
        var result = _validator.Validate(Request(Moderator() with { AvatarKey = avatarKey }));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("mod-avatars/129352231664222208.jpg")]
    [InlineData("bot-avatars/3f2504e0-4f89-11d3-9a0c-0305e82c3301.png")]
    public void Validate_InvalidAvatarKey_IsInvalid(string avatarKey)
    {
        var result = _validator.Validate(Request(Moderator() with { AvatarKey = avatarKey }));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234")]
    [InlineData("12935223166422220x")]
    [InlineData("123456789012345678901")]
    public void Validate_InvalidDiscordId_IsInvalid(string discordId)
    {
        var result = _validator.Validate(Request(Moderator() with { DiscordId = discordId }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_TagInName_IsInvalid()
    {
        var result = _validator.Validate(Request(Moderator() with { Name = "<script>alert(1)</script>" }));

        Assert.False(result.IsValid);
    }

    private static Moderator Moderator()
    {
        return new Moderator { Name = "Tawmy", DiscordId = "129352231664222208" };
    }

    private static SaveModeratorsRequest Request(params Moderator[] moderators)
    {
        return new SaveModeratorsRequest { Version = 0, Content = new ModeratorsContent { Items = moderators } };
    }
}
