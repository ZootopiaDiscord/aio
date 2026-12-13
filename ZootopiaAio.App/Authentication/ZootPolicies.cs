using Microsoft.AspNetCore.Authorization;

namespace ZootopiaAio.App.Authentication;

internal static class ZootPolicies
{
    public const string Mod = "Mod";

    extension(AuthorizationOptions options)
    {
        public void AddZootPolicies()
        {
            options.AddPolicy(Mod, policy => policy.RequireRole(ZootRoles.Mod));
        }
    }
}
