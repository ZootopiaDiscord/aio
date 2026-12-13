namespace ZootopiaAio.App.Features.History;

/// <summary>Whether a line is in both texts, only in the old one or only in the new one.</summary>
public enum DiffKind
{
    Unchanged,
    Removed,
    Added
}

public sealed record DiffLine(DiffKind Kind, string Text);

/// <summary>A run of lines, either shown or hidden behind a button because it only holds unchanged lines.</summary>
public sealed record DiffSegment(IReadOnlyList<DiffLine> Lines, bool Collapsed);

/// <summary>One row of the side-by-side view. A side is <c>null</c> where the other side has no counterpart.</summary>
public sealed record SplitRow(DiffLine? Before, DiffLine? After);

/// <summary>Line diff of two texts, based on their longest common subsequence of lines.</summary>
internal static class LineDiff
{
    /// <summary>Hidden runs shorter than this stay visible, because a button would take the same space.</summary>
    private const int MinHidden = 2;

    /// <summary>
    /// Compare two texts line by line, keeping as many lines unchanged as possible. Between two unchanged lines, all
    /// removed lines come before all added ones.
    /// </summary>
    public static List<DiffLine> Compare(string before, string after)
    {
        var oldLines = before.Split('\n');
        var newLines = after.Split('\n');

        // Common start and end are cut off first, so the table below only covers the changed middle.
        var prefix = 0;
        while (prefix < oldLines.Length && prefix < newLines.Length && oldLines[prefix] == newLines[prefix])
        {
            prefix++;
        }

        var suffix = 0;
        while (suffix < oldLines.Length - prefix && suffix < newLines.Length - prefix
                                                 && oldLines[^(suffix + 1)] == newLines[^(suffix + 1)])
        {
            suffix++;
        }

        var oldMiddle = oldLines[prefix..^suffix];
        var newMiddle = newLines[prefix..^suffix];

        // common[i, j]: length of the longest common subsequence of oldMiddle[i..] and newMiddle[j..].
        var common = new int[oldMiddle.Length + 1, newMiddle.Length + 1];
        for (var i = oldMiddle.Length - 1; i >= 0; i--)
        {
            for (var j = newMiddle.Length - 1; j >= 0; j--)
            {
                common[i, j] = oldMiddle[i] == newMiddle[j]
                    ? common[i + 1, j + 1] + 1
                    : Math.Max(common[i + 1, j], common[i, j + 1]);
            }
        }

        List<DiffLine> lines = [with(oldLines.Length + newLines.Length)];
        lines.AddRange(oldLines[..prefix].Select(Unchanged));

        List<DiffLine> removed = [];
        List<DiffLine> added = [];
        int o = 0, n = 0;

        while (o < oldMiddle.Length || n < newMiddle.Length)
        {
            if (o < oldMiddle.Length && n < newMiddle.Length && oldMiddle[o] == newMiddle[n])
            {
                Flush();
                lines.Add(Unchanged(oldMiddle[o]));
                o++;
                n++;
            }
            else if (n == newMiddle.Length || (o < oldMiddle.Length && common[o + 1, n] >= common[o, n + 1]))
            {
                removed.Add(new DiffLine(DiffKind.Removed, oldMiddle[o++]));
            }
            else
            {
                added.Add(new DiffLine(DiffKind.Added, newMiddle[n++]));
            }
        }

        Flush();
        lines.AddRange(oldLines[^suffix..].Select(Unchanged));
        return lines;

        void Flush()
        {
            lines.AddRange(removed);
            lines.AddRange(added);
            removed.Clear();
            added.Clear();
        }
    }

    /// <summary>
    /// Split the lines into segments: changed lines with up to <paramref name="context" /> unchanged lines around
    /// them stay visible, longer unchanged runs between them are collapsed.
    /// </summary>
    public static List<DiffSegment> Collapse(IReadOnlyList<DiffLine> lines, int context = 3)
    {
        var visible = new bool[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            if (lines[i].Kind == DiffKind.Unchanged)
            {
                continue;
            }

            for (var j = Math.Max(0, i - context); j <= Math.Min(lines.Count - 1, i + context); j++)
            {
                visible[j] = true;
            }
        }

        List<DiffSegment> segments = [];
        var start = 0;
        while (start < lines.Count)
        {
            var end = start;
            while (end < lines.Count && visible[end] == visible[start])
            {
                end++;
            }

            var collapsed = !visible[start] && end - start >= MinHidden;

            // A short hidden run joins the visible segment before it, and so does the visible run after it.
            if (!collapsed && segments is [.., { Collapsed: false } last])
            {
                segments[^1] = last with { Lines = [.. last.Lines, .. lines.Skip(start).Take(end - start)] };
            }
            else
            {
                segments.Add(new DiffSegment([.. lines.Skip(start).Take(end - start)], collapsed));
            }

            start = end;
        }

        return segments;
    }

    /// <summary>
    /// Pair the lines for the side-by-side view: unchanged lines on both sides, and within each run of changes the
    /// n-th removed line next to the n-th added line.
    /// </summary>
    public static List<SplitRow> ToSplitRows(IReadOnlyList<DiffLine> lines)
    {
        List<SplitRow> rows = [];
        var i = 0;

        while (i < lines.Count)
        {
            if (lines[i].Kind == DiffKind.Unchanged)
            {
                rows.Add(new SplitRow(lines[i], lines[i]));
                i++;
                continue;
            }

            List<DiffLine> removed = [];
            List<DiffLine> added = [];
            for (; i < lines.Count && lines[i].Kind != DiffKind.Unchanged; i++)
            {
                (lines[i].Kind == DiffKind.Removed ? removed : added).Add(lines[i]);
            }

            for (var row = 0; row < Math.Max(removed.Count, added.Count); row++)
            {
                rows.Add(new SplitRow(removed.ElementAtOrDefault(row), added.ElementAtOrDefault(row)));
            }
        }

        return rows;
    }

    private static DiffLine Unchanged(string text)
    {
        return new DiffLine(DiffKind.Unchanged, text);
    }
}
