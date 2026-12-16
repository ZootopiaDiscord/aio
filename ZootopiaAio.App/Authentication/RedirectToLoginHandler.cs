using System.Net;
using Microsoft.AspNetCore.Components;

namespace ZootopiaAio.App.Authentication;

/// <summary>
/// Turn a 401 from the BFF into a sign-in.
/// </summary>
internal sealed class RedirectToLoginHandler(NavigationManager navigation, SessionExpiry expiry) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode is not HttpStatusCode.Unauthorized || IsUserEndpoint(request))
        {
            return response;
        }

        // Before the caller sees the 401, so the layout shows the notice instead of the page's error
        expiry.MarkExpired();
        navigation.NavigateTo($"{BffPaths.Login}?returnUrl={Uri.EscapeDataString(CurrentPath())}", true);

        return response;
    }

    private static bool IsUserEndpoint(HttpRequestMessage request)
    {
        return request.RequestUri?.AbsolutePath.EndsWith($"/{BffPaths.User}", StringComparison.Ordinal) is true;
    }

    private string CurrentPath()
    {
        return $"/{navigation.ToBaseRelativePath(navigation.Uri)}";
    }
}
