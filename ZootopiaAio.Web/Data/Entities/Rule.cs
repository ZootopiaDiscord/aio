namespace ZootopiaAio.Web.Data.Entities;

public sealed class Rule
{
    public int Id { get; set; }
    public RuleKind Kind { get; set; }
    public int Position { get; set; }
    public required string Text { get; set; }
    public List<string> SubItems { get; set; } = [];
}
