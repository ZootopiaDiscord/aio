using ZootopiaAio.App.Features.History;

namespace ZootopiaAio.App.Tests.History;

public sealed class LineDiffTests
{
    [Fact]
    public void Compare_SameText_AllUnchanged()
    {
        var lines = LineDiff.Compare("a\nb\nc", "a\nb\nc");

        Assert.Equal([U("a"), U("b"), U("c")], lines);
    }

    [Fact]
    public void Compare_ChangedLine_RemovedBeforeAdded()
    {
        var lines = LineDiff.Compare("a\nb\nc", "a\nx\nc");

        Assert.Equal([U("a"), R("b"), A("x"), U("c")], lines);
    }

    [Fact]
    public void Compare_InsertedAndDeletedLines_KeepsCommonLines()
    {
        var lines = LineDiff.Compare("a\nb\nc\nd", "a\nc\nd\ne");

        Assert.Equal([U("a"), R("b"), U("c"), U("d"), A("e")], lines);
    }

    [Fact]
    public void Compare_SeveralChangedLines_GroupsRemovedBeforeAdded()
    {
        var lines = LineDiff.Compare("a\nb\nc\nz", "x\ny\nz");

        Assert.Equal([R("a"), R("b"), R("c"), A("x"), A("y"), U("z")], lines);
    }

    [Fact]
    public void Compare_FromSingleLine_AddsTheRest()
    {
        var lines = LineDiff.Compare("{}", "{\n  \"items\": []\n}");

        Assert.Equal([R("{}"), A("{"), A("  \"items\": []"), A("}")], lines);
    }

    [Fact]
    public void Collapse_LongUnchangedRunBetweenChanges_HidesItsMiddle()
    {
        List<DiffLine> lines = [R("r"), .. Unchanged(10), A("a")];

        var segments = LineDiff.Collapse(lines, 3);

        Assert.Equal(3, segments.Count);
        Assert.Equal(4, segments[0].Lines.Count);
        Assert.False(segments[0].Collapsed);
        Assert.Equal(4, segments[1].Lines.Count);
        Assert.True(segments[1].Collapsed);
        Assert.Equal(4, segments[2].Lines.Count);
        Assert.False(segments[2].Collapsed);
    }

    [Fact]
    public void Collapse_KeepsEveryLineInOrder()
    {
        List<DiffLine> lines = [.. Unchanged(8), R("r"), .. Unchanged(12), A("a"), .. Unchanged(5)];

        var segments = LineDiff.Collapse(lines);

        Assert.Equal(lines, segments.SelectMany(s => s.Lines));
    }

    [Fact]
    public void Collapse_SingleHiddenLine_StaysVisible()
    {
        List<DiffLine> lines = [R("r"), .. Unchanged(7), A("a")];

        var segment = Assert.Single(LineDiff.Collapse(lines, 3));

        Assert.False(segment.Collapsed);
        Assert.Equal(9, segment.Lines.Count);
    }

    [Fact]
    public void Collapse_NoChanges_CollapsesEverything()
    {
        var segment = Assert.Single(LineDiff.Collapse(Unchanged(5)));

        Assert.True(segment.Collapsed);
    }

    [Fact]
    public void ToSplitRows_PairsRemovedWithAddedLines()
    {
        var rows = LineDiff.ToSplitRows([U("a"), R("b"), R("c"), A("x"), U("d")]);

        Assert.Equal([
            new SplitRow(U("a"), U("a")),
            new SplitRow(R("b"), A("x")),
            new SplitRow(R("c"), null),
            new SplitRow(U("d"), U("d"))
        ], rows);
    }

    [Fact]
    public void ToSplitRows_OnlyAdded_LeavesBeforeEmpty()
    {
        var rows = LineDiff.ToSplitRows([A("x"), A("y")]);

        Assert.Equal([new SplitRow(null, A("x")), new SplitRow(null, A("y"))], rows);
    }

    private static DiffLine U(string text)
    {
        return new DiffLine(DiffKind.Unchanged, text);
    }

    private static DiffLine R(string text)
    {
        return new DiffLine(DiffKind.Removed, text);
    }

    private static DiffLine A(string text)
    {
        return new DiffLine(DiffKind.Added, text);
    }

    private static List<DiffLine> Unchanged(int count)
    {
        return [.. Enumerable.Range(0, count).Select(i => U($"line {i}"))];
    }
}
