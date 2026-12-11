using FastEndpoints;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Features.EditContent;

/// <summary>
/// Every endpoint mods use to edit the site content. Sets the route prefix and the <see cref="Policy" /> once,
/// so no endpoint in the group can leave out the check.
/// </summary>
public sealed class ModGroup : Group
{
    /// <summary>
    /// Name of the authorization policy that only mods pass. The host registers it.
    /// </summary>
    public const string Policy = "Mod";

    public ModGroup()
    {
        Configure(EditContentApi.ContentPath, ep => ep.Policies(Policy));
    }
}
