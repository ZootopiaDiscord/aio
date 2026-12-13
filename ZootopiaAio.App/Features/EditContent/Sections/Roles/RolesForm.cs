using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Contracts.Landing;

namespace ZootopiaAio.App.Features.EditContent.Sections.Roles;

/// <summary>Mutable copy of <see cref="RolesContent" /> for form binding.</summary>
internal sealed class RolesForm : ISectionForm<RolesForm, RolesContent>
{
    public List<RoleForm> Items { get; } = [];

    public static RolesForm From(RolesContent content)
    {
        var form = new RolesForm();
        form.Items.AddRange(content.Items.Select(RoleForm.From));
        return form;
    }

    public RolesContent ToContent()
    {
        return new RolesContent { Items = [.. Items.Select(r => r.ToRole())] };
    }
}

internal sealed class RoleForm
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public static RoleForm From(Role role)
    {
        return new RoleForm { Name = role.Name, Description = role.Description };
    }

    public Role ToRole()
    {
        return new Role { Name = Name, Description = Description };
    }
}
