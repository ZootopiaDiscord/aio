using System.Security.Claims;

namespace ZootopiaAio.Web.Features.EditContent.SaveSection;

/// <summary>The mod who saves a section, as recorded in the audit log.</summary>
/// <param name="Sub">Subject of the mod, as issued by Keycloak.</param>
/// <param name="Name">Display name of the mod at the time of the save.</param>
public sealed record ChangedBy(string Sub, string Name)
{
    private const string SubClaimType = "sub";

    /// <summary>
    /// Read the mod from the signed-in user. <see cref="ModGroup" /> only lets signed-in mods through, so both
    /// values are always present.
    /// </summary>
    /// <exception cref="InvalidOperationException">The user has no subject or no name.</exception>
    public static ChangedBy FromUser(ClaimsPrincipal user)
    {
        return new ChangedBy(
            user.FindFirstValue(SubClaimType) ?? throw new InvalidOperationException("The user has no subject claim."),
            user.Identity?.Name ?? throw new InvalidOperationException("The user has no name."));
    }
}
