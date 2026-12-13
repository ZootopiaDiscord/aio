using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Features.EditContent.Sections.OtherRules;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveOtherRulesValidatorTests
{
    private readonly SaveOtherRulesValidator _validator = new();

    [Fact]
    public void Validate_AllowedTags_IsValid()
    {
        var result = _validator.Validate(Request("Read <channel>rules</>, use <command>/help</> and <u>always</u> be kind."));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_ScriptInText_IsInvalid()
    {
        var result = _validator.Validate(Request("<script>alert(1)</script>"));

        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("<script>"));
    }

    [Fact]
    public void Validate_EmptyText_IsInvalid()
    {
        var result = _validator.Validate(Request(string.Empty));

        Assert.False(result.IsValid);
    }

    private static SaveOtherRulesRequest Request(string item)
    {
        return new SaveOtherRulesRequest { Version = 0, Content = new OtherRulesContent { Items = [item] } };
    }
}
