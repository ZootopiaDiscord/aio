using Microsoft.AspNetCore.Authorization;

namespace ZootopiaAio.App.Authentication;

internal static class ZootPolicies
{
    public const string Mod = "Mod";

    /// <summary>Usernames that get moderator access without holding the role.</summary>
    private static readonly HashSet<string> ModUsernames = ["tawmy.dev"]; // TODO remove this before going live -> replace with different role?

    extension(AuthorizationOptions options)
    {
        public void AddZootPolicies()
        {
            options.AddPolicy(Mod, policy => policy.RequireAssertion(x =>
                x.User.IsInRole(ZootRoles.Mod) || (x.User.Username is { } name && ModUsernames.Contains(name))));
        }
    }
}