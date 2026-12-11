namespace ZootopiaAio.Web.Data.Entities;

public sealed class Role
{
    public int Id { get; set; }
    public int Position { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
}
