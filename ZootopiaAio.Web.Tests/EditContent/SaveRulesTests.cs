using System.Net;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Tests.EditContent;

[Collection(WebHostCollection.Name)]
public sealed class SaveRulesTests(WebHostFixture host) : IClassFixture<WebHostFixture>
{
    private const string RulesPath = $"{EditContentApi.ContentPath}/{EditContentApi.RulesPath}";

    [Fact]
    public async Task SaveRules_TwoSavesOfTheSameVersionAtOnce_OneSucceedsAndOneConflicts()
    {
        var ct = TestContext.Current.CancellationToken;
        var version = await ReadRulesVersionAsync(ct);

        // Both requests are sent before either is awaited. Whichever order the server runs them in, the second must
        // find the version already moved on.
        var responses = await Task.WhenAll(
            SaveAsync(version, "First mod's rule", ct),
            SaveAsync(version, "Second mod's rule", ct));

        Assert.Equal(
            [HttpStatusCode.OK, HttpStatusCode.Conflict],
            responses.Select(r => r.StatusCode).Order());

        var conflict = responses.Single(r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal("application/problem+json", conflict.Content.Headers.ContentType?.MediaType);

        Assert.Equal(version + 1, await ReadRulesVersionAsync(ct));
    }

    [Fact]
    public async Task SaveRules_ScriptInText_ReturnsValidationProblem()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await SaveAsync(await ReadRulesVersionAsync(ct), "<script>alert(1)</script>", ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private Task<HttpResponseMessage> SaveAsync(int version, string text, CancellationToken ct)
    {
        return host.Client.PutAsJsonAsync(
            RulesPath,
            new SaveRulesRequest { Version = version, Content = new RulesContent { Items = [new RuleItem { Text = text }] } },
            EditContentJsonContext.Default.SaveRulesRequest,
            ct);
    }

    private async Task<int> ReadRulesVersionAsync(CancellationToken ct)
    {
        var content = await host.Client.GetFromJsonAsync(
            EditContentApi.ContentPath, EditContentJsonContext.Default.EditableContent, ct);

        return content!.Rules.Version;
    }
}
