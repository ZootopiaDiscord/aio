using Refit;

namespace ZootopiaAio.App.Authentication;

/// <summary>Refit interface for the BFF endpoints.</summary>
internal interface IBffApi
{
    /// <summary>Read the signed-in user's claims. The answer is 401 when nobody is signed in.</summary>
    [Get($"/{BffPaths.User}")]
    Task<IApiResponse<UserClaim[]>> GetUserAsync(CancellationToken ct = default);
}
