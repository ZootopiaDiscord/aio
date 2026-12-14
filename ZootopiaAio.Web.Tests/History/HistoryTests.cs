using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Tests.EditContent;
using ContentChange = ZootopiaAio.Web.Data.Entities.ContentChange;

namespace ZootopiaAio.Web.Tests.History;

[Collection(WebHostCollection.Name)]
public sealed class HistoryTests(WebHostFixture host) : IClassFixture<WebHostFixture>
{
    private const string ChangesPath = $"{EditContentApi.ContentPath}/{HistoryApi.ChangesPath}";
    private const string RolesPath = $"{EditContentApi.ContentPath}/{EditContentApi.RolesPath}";
    private const string OtherRulesPath = $"{EditContentApi.ContentPath}/{EditContentApi.OtherRulesPath}";
    private const string ZpdRulesPath = $"{EditContentApi.ContentPath}/{EditContentApi.ZpdRulesPath}";
    private const string RulesPath = $"{EditContentApi.ContentPath}/{EditContentApi.RulesPath}";

    [Fact]
    public async Task GetChange_FirstAndSecondEntry_ComparesWithEmptySectionAndThenWithFirstEntry()
    {
        var ct = TestContext.Current.CancellationToken;

        var version = await SaveRolesAsync(await ReadRolesVersionAsync(ct), "Citizen", ct);
        version = await SaveRolesAsync(version, "Officer", ct);

        var page = await ListAsync($"{ChangesPath}?section={ContentSection.Roles}", ct);
        Assert.Equal(2, page.TotalCount);
        var (second, first) = (page.Items[0], page.Items[1]);
        Assert.True(second.Id > first.Id);
        Assert.Equal("Test Mod", second.ChangedByName);

        var firstDetail = await GetAsync(first.Id, ct);
        Assert.Equal("""{"items":[]}""", firstDetail.PreviousContent.GetRawText());
        Assert.Equal("""{"items":[{"name":"Citizen","description":"Role."}]}""", firstDetail.Content.GetRawText());
        Assert.False(firstDetail.IsLatest);
        Assert.Equal(version, firstDetail.CurrentVersion);

        var secondDetail = await GetAsync(second.Id, ct);
        Assert.Equal(firstDetail.Content.GetRawText(), secondDetail.PreviousContent.GetRawText());
        Assert.Equal("""{"items":[{"name":"Officer","description":"Role."}]}""", secondDetail.Content.GetRawText());
        Assert.True(secondDetail.IsLatest);
        Assert.Equal(version, secondDetail.CurrentVersion);
    }

    [Fact]
    public async Task ListChanges_PageZero_ReturnsValidationProblem()
    {
        var response = await host.Client.GetAsync($"{ChangesPath}?page=0", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetChange_UnknownId_ReturnsNotFound()
    {
        var response = await host.Client.GetAsync($"{ChangesPath}/999999", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RestoreChange_OlderEntry_SavesItsContentAsNewEntry()
    {
        var ct = TestContext.Current.CancellationToken;

        var version = await SaveOtherRulesAsync((await ReadContentAsync(ct)).OtherRules.Version, "First", ct);
        version = await SaveOtherRulesAsync(version, "Second", ct);
        var first = (await ListAsync($"{ChangesPath}?section={ContentSection.OtherRules}", ct)).Items[1];

        var response = await RestoreAsync(first.Id, version, ct);
        response.EnsureSuccessStatusCode();
        var restored = await response.Content.ReadFromJsonAsync(EditContentJsonContext.Default.SaveSectionResponse, ct);
        Assert.Equal(version + 1, restored!.Version);

        var page = await ListAsync($"{ChangesPath}?section={ContentSection.OtherRules}", ct);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(first.Id, page.Items[0].RestoredFromId);
        Assert.Equal(page.Items[0].Id, restored.ChangeId);

        var newest = await GetAsync(page.Items[0].Id, ct);
        Assert.Equal((await GetAsync(first.Id, ct)).Content.GetRawText(), newest.Content.GetRawText());
        Assert.Equal(["First"], (await ReadContentAsync(ct)).OtherRules.Content.Items);
    }

    [Fact]
    public async Task RestoreChange_ContentEqualsCurrent_KeepsVersionAndWritesNoEntry()
    {
        var ct = TestContext.Current.CancellationToken;

        var version = await SaveRulesAsync((await ReadContentAsync(ct)).Rules.Version, "First", ct);
        version = await SaveRulesAsync(version, "Second", ct);
        version = await SaveRulesAsync(version, "First", ct);
        var first = (await ListAsync($"{ChangesPath}?section={ContentSection.Rules}", ct)).Items[2];

        var response = await RestoreAsync(first.Id, version, ct);
        response.EnsureSuccessStatusCode();
        var restored = await response.Content.ReadFromJsonAsync(EditContentJsonContext.Default.SaveSectionResponse, ct);

        Assert.Equal(version, restored!.Version);
        Assert.Null(restored.ChangeId);
        Assert.Equal(3, (await ListAsync($"{ChangesPath}?section={ContentSection.Rules}", ct)).TotalCount);
    }

    [Fact]
    public async Task RestoreChange_StaleVersion_ReturnsConflict()
    {
        var ct = TestContext.Current.CancellationToken;

        var staleVersion = (await ReadContentAsync(ct)).ZpdRules.Version;
        var version = await SaveZpdRulesAsync(staleVersion, "First", ct);
        await SaveZpdRulesAsync(version, "Second", ct);
        var first = (await ListAsync($"{ChangesPath}?section={ContentSection.ZpdRules}", ct)).Items[1];

        var response = await RestoreAsync(first.Id, staleVersion, ct);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(2, (await ListAsync($"{ChangesPath}?section={ContentSection.ZpdRules}", ct)).TotalCount);
    }

    [Fact]
    public async Task RestoreChange_EntryBreaksCurrentRules_ReturnsValidationProblem()
    {
        var ct = TestContext.Current.CancellationToken;

        // A bot without an image, as saved before images became required.
        var entryId = await AddBotsEntryAsync(
            new BotsContent { Items = [new Contracts.EditContent.Bot { Name = "Gazelle", Purposes = [], Description = "Sings." }] }, ct);
        var content = await ReadContentAsync(ct);
        var entries = (await ListAsync($"{ChangesPath}?section={ContentSection.Bots}", ct)).TotalCount;

        var response = await RestoreAsync(entryId, content.Bots.Version, ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Upload an image.", await response.Content.ReadAsStringAsync(ct));
        Assert.Equal(content.Bots.Version, (await ReadContentAsync(ct)).Bots.Version);
        Assert.Equal(entries, (await ListAsync($"{ChangesPath}?section={ContentSection.Bots}", ct)).TotalCount);
    }

    [Fact]
    public async Task RestoreChange_UnknownId_ReturnsNotFound()
    {
        var response = await RestoreAsync(999999, 0, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>Write a Bots audit entry directly, as an older build could have, without changing the section.</summary>
    private async Task<long> AddBotsEntryAsync(BotsContent content, CancellationToken ct)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SiteContentDbContext>();

        var entry = new ContentChange
        {
            Section = ContentSection.Bots,
            ChangedBySub = "older-build",
            ChangedByName = "Older Build",
            ChangedAt = DateTimeOffset.UtcNow,
            Content = JsonSerializer.Serialize(content, EditContentJsonContext.Default.BotsContent),
            SchemaVersion = BotsContent.SchemaVersion
        };
        db.ContentChanges.Add(entry);
        await db.SaveChangesAsync(ct);

        return entry.Id;
    }

    private Task<HttpResponseMessage> RestoreAsync(long id, int version, CancellationToken ct)
    {
        return host.Client.PostAsJsonAsync(
            $"{ChangesPath}/{id}/restore",
            new RestoreChangeRequest { Version = version },
            HistoryJsonContext.Default.RestoreChangeRequest,
            ct);
    }

    private async Task<int> SaveOtherRulesAsync(int version, string text, CancellationToken ct)
    {
        var response = await host.Client.PutAsJsonAsync(
            OtherRulesPath,
            new SaveOtherRulesRequest
            {
                Version = version,
                Content = new OtherRulesContent { Items = [text] }
            },
            EditContentJsonContext.Default.SaveOtherRulesRequest,
            ct);

        return await ReadVersionAsync(response, ct);
    }

    private async Task<int> SaveZpdRulesAsync(int version, string text, CancellationToken ct)
    {
        var response = await host.Client.PutAsJsonAsync(
            ZpdRulesPath,
            new SaveZpdRulesRequest
            {
                Version = version,
                Content = new ZpdRulesContent { Items = [new RuleItem { Text = text }] }
            },
            EditContentJsonContext.Default.SaveZpdRulesRequest,
            ct);

        return await ReadVersionAsync(response, ct);
    }

    private async Task<int> SaveRulesAsync(int version, string text, CancellationToken ct)
    {
        var response = await host.Client.PutAsJsonAsync(
            RulesPath,
            new SaveRulesRequest
            {
                Version = version,
                Content = new RulesContent { Items = [new RuleItem { Text = text }] }
            },
            EditContentJsonContext.Default.SaveRulesRequest,
            ct);

        return await ReadVersionAsync(response, ct);
    }

    private static async Task<int> ReadVersionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        response.EnsureSuccessStatusCode();
        var saved = await response.Content.ReadFromJsonAsync(EditContentJsonContext.Default.SaveSectionResponse, ct);
        return saved!.Version;
    }

    private async Task<EditableContent> ReadContentAsync(CancellationToken ct)
    {
        return (await host.Client.GetFromJsonAsync(
            EditContentApi.ContentPath, EditContentJsonContext.Default.EditableContent, ct))!;
    }

    private async Task<int> SaveRolesAsync(int version, string name, CancellationToken ct)
    {
        var response = await host.Client.PutAsJsonAsync(
            RolesPath,
            new SaveRolesRequest
            {
                Version = version,
                Content = new RolesContent { Items = [new Role { Name = name, Description = "Role." }] }
            },
            EditContentJsonContext.Default.SaveRolesRequest,
            ct);
        response.EnsureSuccessStatusCode();

        var saved = await response.Content.ReadFromJsonAsync(EditContentJsonContext.Default.SaveSectionResponse, ct);
        return saved!.Version;
    }

    private async Task<int> ReadRolesVersionAsync(CancellationToken ct)
    {
        var content = await host.Client.GetFromJsonAsync(
            EditContentApi.ContentPath, EditContentJsonContext.Default.EditableContent, ct);

        return content!.Roles.Version;
    }

    private async Task<ChangesPage> ListAsync(string uri, CancellationToken ct)
    {
        return (await host.Client.GetFromJsonAsync(uri, HistoryJsonContext.Default.ChangesPage, ct))!;
    }

    private async Task<ChangeDetail> GetAsync(long id, CancellationToken ct)
    {
        return (await host.Client.GetFromJsonAsync($"{ChangesPath}/{id}", HistoryJsonContext.Default.ChangeDetail, ct))!;
    }
}
