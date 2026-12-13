using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using ZootopiaAio.Web.Features.EditContent;

namespace ZootopiaAio;

internal static class ZootPolicies
{
    private const string ModRole = "Mod";

    extension(AuthorizationOptions options)
    {
        /// <summary>
        /// Register the policies the server enforces. The App has its own copies, which only hide UI.
        /// </summary>
        public void AddZootPolicies()
        {
            // Naming the cookie scheme makes its events answer 401/403 under /bff instead of starting an OIDC login.
            options.AddPolicy(ModGroup.Policy, policy => policy
                .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
                .RequireRole(ModRole));
        }
    }
}
