using System.Net;
using System.Net.Http.Json;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.History;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Tests.EditContent;

namespace ZootopiaAio.Web.Tests.History;

public sealed class HistoryTests(WebHostFixture host) : IClassFixture<WebHostFixture>
{
    private const string ChangesPath = $"{EditContentApi.ContentPath}/{HistoryApi.ChangesPath}";
    private const string RolesPath = $"{EditContentApi.ContentPath}/{EditContentApi.RolesPath}";

    [Fact]
    public async Task GetChange_FirstAndSecondEntry_ComparesWithEmptySectionAndThenWithFirstEntry()
    {
        var ct = TestContext.Current.CancellationToken;

        var version = await SaveRolesAsync(await ReadRolesVersionAsync(ct), "Citizen", ct);
        await SaveRolesAsync(version, "Officer", ct);

        var page = await ListAsync($"{ChangesPath}?section={ContentSection.Roles}", ct);
        Assert.Equal(2, page.TotalCount);
        var (second, first) = (page.Items[0], page.Items[1]);
        Assert.True(second.Id > first.Id);
        Assert.Equal("Test Mod", second.ChangedByName);

        var firstDetail = await GetAsync(first.Id, ct);
        Assert.Equal("""{"items":[]}""", firstDetail.PreviousContent.GetRawText());
        Assert.Equal("""{"items":[{"name":"Citizen","description":"Role."}]}""", firstDetail.Content.GetRawText());

        var secondDetail = await GetAsync(second.Id, ct);
        Assert.Equal(firstDetail.Content.GetRawText(), secondDetail.PreviousContent.GetRawText());
        Assert.Equal("""{"items":[{"name":"Officer","description":"Role."}]}""", secondDetail.Content.GetRawText());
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
