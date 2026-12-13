using System.Net;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.Web.Tests.EditContent;

[Collection(WebHostCollection.Name)]
public sealed class SaveRulesTests(WebHostFixture host) : IClassFixture<WebHostFixture>
{
    private const string RulesPath = $"{EditContentApi.ContentPath}/{EditContentApi.RulesPath}";
    private const string RulesChangesPath = $"{EditContentApi.ContentPath}/{HistoryApi.ChangesPath}?section={nameof(ContentSection.Rules)}";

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
    public async Task SaveRules_ContentEqualsStored_KeepsVersionAndWritesNoEntry()
    {
        var ct = TestContext.Current.CancellationToken;
        var version = await ReadVersionAsync(await SaveAsync(await ReadRulesVersionAsync(ct), "Stored rule", ct), ct);
        var entries = await CountRulesChangesAsync(ct);

        var unchanged = await SaveAsync(version, "Stored rule", ct);
        unchanged.EnsureSuccessStatusCode();
        var response = await unchanged.Content.ReadFromJsonAsync(EditContentJsonContext.Default.SaveSectionResponse, ct);

        Assert.Equal(version, response!.Version);
        Assert.Null(response.ChangeId);
        Assert.Equal(version, await ReadRulesVersionAsync(ct));
        Assert.Equal(entries, await CountRulesChangesAsync(ct));

        // The kept version must still be accepted, or the editor would get a 409 on its next real change.
        Assert.Equal(version + 1, await ReadVersionAsync(await SaveAsync(version, "Changed rule", ct), ct));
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

    private static async Task<int> ReadVersionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        response.EnsureSuccessStatusCode();
        var saved = await response.Content.ReadFromJsonAsync(EditContentJsonContext.Default.SaveSectionResponse, ct);
        return saved!.Version;
    }

    private async Task<int> CountRulesChangesAsync(CancellationToken ct)
    {
        var page = await host.Client.GetFromJsonAsync(RulesChangesPath, HistoryJsonContext.Default.ChangesPage, ct);
        return page!.TotalCount;
    }

    private async Task<int> ReadRulesVersionAsync(CancellationToken ct)
    {
        var content = await host.Client.GetFromJsonAsync(
            EditContentApi.ContentPath, EditContentJsonContext.Default.EditableContent, ct);

        return content!.Rules.Version;
    }
}
