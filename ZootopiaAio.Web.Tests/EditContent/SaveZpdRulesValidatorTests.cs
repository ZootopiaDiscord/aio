using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Features.EditContent.Sections.ZpdRules;

namespace ZootopiaAio.Web.Tests.EditContent;

public sealed class SaveZpdRulesValidatorTests
{
    private readonly SaveZpdRulesValidator _validator = new();

    [Fact]
    public void Validate_AllowedTags_IsValid()
    {
        var result = _validator.Validate(Request(new RuleItem
        {
            Text = "Read <channel>rules</> and use <command>/help</>.",
            SubItems = ["<u>Always</u> be kind"]
        }));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_ScriptInText_IsInvalid()
    {
        var result = _validator.Validate(Request(new RuleItem { Text = "<script>alert(1)</script>" }));

        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("<script>"));
    }

    [Fact]
    public void Validate_TagInSubItem_IsInvalid()
    {
        var result = _validator.Validate(Request(new RuleItem { Text = "Be kind", SubItems = ["<img src=x onerror=alert(1)>"] }));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyText_IsInvalid()
    {
        var result = _validator.Validate(Request(new RuleItem { Text = string.Empty }));

        Assert.False(result.IsValid);
    }

    private static SaveZpdRulesRequest Request(RuleItem item)
    {
        return new SaveZpdRulesRequest { Version = 0, Content = new ZpdRulesContent { Items = [item] } };
    }
}
