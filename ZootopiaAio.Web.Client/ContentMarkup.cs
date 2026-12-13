using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace ZootopiaAio.Web.Client;

/// <summary>
/// Expands <c>&lt;channel&gt;…&lt;/&gt;</c>, <c>&lt;command&gt;…&lt;/&gt;</c> and <c>&lt;u&gt;…&lt;/u&gt;</c> into HTML.
/// A line break becomes <c>&lt;br&gt;</c>, and lines starting with <c>"- "</c> become the items of a bulleted list.
/// Content comes from mods, so all text is HTML-encoded first and any other tag stays text.
/// </summary>
public static partial class ContentMarkup
{
    public const string ChannelsAnchor = "channels";

    private const string BulletPrefix = "- ";

    private static readonly HashSet<string> AllowedTags = ["<channel>", "<command>", "</>", "<u>", "</u>"];

    public static MarkupString ToHtml(string text)
    {
        var html = new StringBuilder();
        var inList = false;
        var afterText = false;

        foreach (var line in text.ReplaceLineEndings("\n").Split('\n'))
        {
            var trimmed = line.TrimStart();

            if (trimmed.StartsWith(BulletPrefix, StringComparison.Ordinal))
            {
                if (!inList)
                {
                    html.Append("<ul>");
                    inList = true;
                }

                html.Append("<li>").Append(ExpandTags(trimmed[BulletPrefix.Length..])).Append("</li>");
                afterText = false;
                continue;
            }

            // A list is a block of its own, so the line after it needs no break.
            if (inList)
            {
                html.Append("</ul>");
                inList = false;
            }
            else if (afterText)
            {
                html.Append("<br>");
            }

            html.Append(ExpandTags(line));
            afterText = true;
        }

        if (inList)
        {
            html.Append("</ul>");
        }

        return new MarkupString(html.ToString());
    }

    /// <summary>Whether <paramref name="text" /> has a line break, for fields that are shown as plain text.</summary>
    public static bool HasLineBreak(string text)
    {
        return text.AsSpan().ContainsAny('\r', '\n');
    }

    /// <summary>Find every tag in <paramref name="text" />, for fields that are shown as plain text.</summary>
    public static IReadOnlyList<string> FindTags(string text)
    {
        return [.. AnyTag().Matches(text).Select(match => match.Value)];
    }

    /// <summary>Find every tag in <paramref name="text" /> that <see cref="ToHtml" /> does not expand.</summary>
    public static IReadOnlyList<string> FindDisallowedTags(string text)
    {
        return [.. FindTags(text).Where(tag => !AllowedTags.Contains(tag))];
    }

    /// <summary>Encode one line and expand the allowed tags in it.</summary>
    private static string ExpandTags(string line)
    {
        var html = WebUtility.HtmlEncode(line);
        html = ChannelTag().Replace(html, $"""<a class="channel" href="#{ChannelsAnchor}">$1</a>""");
        html = CommandTag().Replace(html, """<span class="command">$1</span>""");
        return UnderlineTag().Replace(html, "<u>$1</u>");
    }

    [GeneratedRegex("&lt;channel&gt;(.*?)&lt;/&gt;", RegexOptions.Singleline)]
    private static partial Regex ChannelTag();

    [GeneratedRegex("&lt;command&gt;(.*?)&lt;/&gt;", RegexOptions.Singleline)]
    private static partial Regex CommandTag();

    [GeneratedRegex("&lt;u&gt;(.*?)&lt;/u&gt;", RegexOptions.Singleline)]
    private static partial Regex UnderlineTag();

    // Requires a letter, "/" or "!" after "<", so "a < b" and "<3" are no tags.
    [GeneratedRegex("<[a-zA-Z/!][^>]*>")]
    private static partial Regex AnyTag();
}
