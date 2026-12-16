using System.Net;
using Microsoft.AspNetCore.Components;
using ZootopiaAio.App.Authentication;

namespace ZootopiaAio.App.Tests.Authentication;

public sealed class RedirectToLoginHandlerTests
{
    private const string AppBaseUri = "https://app.test/";
    private readonly SessionExpiry _expiry = new();

    private readonly FakeNavigationManager _navigation = new($"{AppBaseUri}mod/landing-page/history?page=2");

    [Fact]
    public async Task SendAsync_Unauthorized_MarksExpiredAndRedirectsToLogin()
    {
        var response = await SendAsync("api/history", HttpStatusCode.Unauthorized);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.True(_expiry.IsExpired);
        Assert.Equal($"{AppBaseUri}login?returnUrl=%2Fmod%2Flanding-page%2Fhistory%3Fpage%3D2", _navigation.Uri);
        Assert.True(_navigation.ForceLoad);
    }

    [Fact]
    public async Task SendAsync_ExpiredSession_RaisesExpiredOnce()
    {
        var raised = 0;
        _expiry.Expired += () => raised++;

        await SendAsync("api/history", HttpStatusCode.Unauthorized);
        await SendAsync("api/history", HttpStatusCode.Unauthorized);

        Assert.Equal(1, raised);
    }

    [Fact]
    public async Task SendAsync_UnauthorizedFromUserEndpoint_DoesNothing()
    {
        await SendAsync(BffPaths.User, HttpStatusCode.Unauthorized);

        Assert.False(_expiry.IsExpired);
        Assert.Null(_navigation.ForceLoad);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task SendAsync_OtherStatus_DoesNothing(HttpStatusCode status)
    {
        await SendAsync("api/history", status);

        Assert.False(_expiry.IsExpired);
        Assert.Null(_navigation.ForceLoad);
    }

    private async Task<HttpResponseMessage> SendAsync(string path, HttpStatusCode status)
    {
        var handler = new RedirectToLoginHandler(_navigation, _expiry) { InnerHandler = new StatusHandler(status) };
        using var invoker = new HttpMessageInvoker(handler);

        return await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, $"{AppBaseUri}{path}"),
            TestContext.Current.CancellationToken);
    }

    /// <summary>Answer every request with one status code.</summary>
    private sealed class StatusHandler(HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(status));
        }
    }

    /// <summary>Record navigations instead of performing them.</summary>
    private sealed class FakeNavigationManager : NavigationManager
    {
        public FakeNavigationManager(string uri)
        {
            Initialize(AppBaseUri, uri);
        }

        /// <summary>The last navigation's force-load flag, or null before any navigation.</summary>
        public bool? ForceLoad { get; private set; }

        protected override void NavigateToCore(string uri, NavigationOptions options)
        {
            Uri = ToAbsoluteUri(uri).ToString();
            ForceLoad = options.ForceLoad;
        }
    }
}
