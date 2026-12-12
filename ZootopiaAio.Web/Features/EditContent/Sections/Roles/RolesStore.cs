using Microsoft.EntityFrameworkCore;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;
using ZootopiaAio.Web.Data;
using ZootopiaAio.Web.Features.EditContent.SaveSection;
using RoleEntity = ZootopiaAio.Web.Data.Entities.Role;

namespace ZootopiaAio.Web.Features.EditContent.Sections.Roles;

/// <summary>
/// Store the Roles section in <c>roles</c>.
/// </summary>
public sealed class RolesStore(SiteContentDbContext db) : ISectionStore<RolesContent>
{
    public ContentSection Section => ContentSection.Roles;

    public int SchemaVersion => RolesContent.SchemaVersion;

    public async Task<RolesContent> ReadAsync(CancellationToken ct)
    {
        var items = await db.Roles.AsNoTracking()
            .OrderBy(r => r.Position)
            .Select(r => new Role { Name = r.Name, Description = r.Description })
            .ToListAsync(ct);

        return new RolesContent { Items = items };
    }

    public async Task ReplaceAsync(RolesContent content, CancellationToken ct)
    {
        await db.Roles.ExecuteDeleteAsync(ct);

        db.Roles.AddRange(content.Items.Select((role, position) => new RoleEntity
        {
            Position = position,
            Name = role.Name,
            Description = role.Description
        }));
    }
}
