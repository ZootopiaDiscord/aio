using Microsoft.AspNetCore.Authorization;
using ZootopiaAio.Web.Features.EditContent;

namespace ZootopiaAio;

internal static class ZootPolicies
{
    private const string ModRole = "Mod";

    /// <summary>Usernames that get moderator access without holding the role.</summary>
    private static readonly HashSet<string> ModUsernames = ["tawmy.dev"]; // TODO remove this before going live -> replace with different role?

    extension(AuthorizationOptions options)
    {
        /// <summary>
        /// Register the policies the server enforces. The App has its own copies, which only hide UI.
        /// </summary>
        public void AddZootPolicies()
        {
            options.AddPolicy(ModGroup.Policy, policy => policy.RequireAssertion(x =>
                x.User.IsInRole(ModRole) || (x.User.Identity?.Name is { } name && ModUsernames.Contains(name))));
        }
    }
}
