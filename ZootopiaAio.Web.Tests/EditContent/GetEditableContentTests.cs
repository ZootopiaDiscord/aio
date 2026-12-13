using System.Net;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Tests.EditContent;

[Collection(WebHostCollection.Name)]
public sealed class GetEditableContentTests(WebHostFixture host) : IClassFixture<WebHostFixture>
{
    private const string BotsPath = $"{EditContentApi.ContentPath}/{EditContentApi.BotsPath}";

    [Fact]
    public async Task GetEditableContent_BotWithImage_ReturnsPreviewUrlForItsKey()
    {
        var ct = TestContext.Current.CancellationToken;
        const string key = "bot-avatars/0b6c1f9e-3a52-4d0e-9a51-6f1d2c7b8e40.png";

        var before = await ReadAsync(ct);
        var bot = new Bot { Name = "Gazelle", ImageKey = key, Purposes = [], Description = "Sings." };

        // Two bots with the same image, so the key appears twice in the content but once in the URLs.
        var save = await host.Client.PutAsJsonAsync(
            BotsPath,
            new SaveBotsRequest { Version = before.Bots.Version, Content = new BotsContent { Items = [bot, bot] } },
            EditContentJsonContext.Default.SaveBotsRequest,
            ct);
        Assert.Equal(HttpStatusCode.OK, save.StatusCode);

        var after = await ReadAsync(ct);

        Assert.Equal(new Dictionary<string, string> { [key] = $"https://images.invalid/{key}" }, after.Bots.ImageUrls);
        Assert.Empty(after.Rules.ImageUrls);
    }

    private async Task<EditableContent> ReadAsync(CancellationToken ct)
    {
        return (await host.Client.GetFromJsonAsync(
            EditContentApi.ContentPath, EditContentJsonContext.Default.EditableContent, ct))!;
    }
}
