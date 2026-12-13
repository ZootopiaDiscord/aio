using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Features.EditContent.Sections.Roles;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveRolesValidatorTests
{
    private readonly SaveRolesValidator _validator = new();

    [Fact]
    public void Validate_AllowedTagsInDescription_IsValid()
    {
        var result = _validator.Validate(Request(
            Role("Zootopian", "Ask in <channel>verification</> and use <command>/verify</>, <u>once</u>."),
            Role("Weeb", "Likes anime.")));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NamesWithTheSameSlug_IsInvalid()
    {
        var result = _validator.Validate(Request(Role("Night Howler", "One"), Role("nighthowler", "Two")));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "Each role needs a different name.");
    }

    [Fact]
    public void Validate_TagInName_IsInvalid()
    {
        var result = _validator.Validate(Request(Role("<u>Weeb</u>", "Likes anime.")));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_LineBreakInName_IsInvalid()
    {
        var result = _validator.Validate(Request(Role("Night\nhowler", "Likes the night.")));

        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("line breaks"));
    }

    [Fact]
    public void Validate_LineBreaksAndBulletsInDescription_IsValid()
    {
        var result = _validator.Validate(Request(
            Role("Event Groups", "Currently these are:\n- <command>movie-night</>\n- <command>party-games</>")));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_ScriptInDescription_IsInvalid()
    {
        var result = _validator.Validate(Request(Role("Weeb", "<script>alert(1)</script>")));

        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("<script>"));
    }

    [Fact]
    public void Validate_EmptyDescription_IsInvalid()
    {
        var result = _validator.Validate(Request(Role("Weeb", string.Empty)));

        Assert.False(result.IsValid);
    }

    private static Role Role(string name, string description)
    {
        return new Role { Name = name, Description = description };
    }

    private static SaveRolesRequest Request(params Role[] roles)
    {
        return new SaveRolesRequest { Version = 0, Content = new RolesContent { Items = roles } };
    }
}
