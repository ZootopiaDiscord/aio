using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace ZootopiaAio.Web.Client;

/// <summary>
/// Expands <c>&lt;channel&gt;…&lt;/&gt;</c>, <c>&lt;command&gt;…&lt;/&gt;</c> and <c>&lt;u&gt;…&lt;/u&gt;</c> into HTML.
/// Content comes from mods, so all text is HTML-encoded first and any other tag stays text.
/// </summary>
public static partial class ContentMarkup
{
    public const string ChannelsAnchor = "channels";

    public static MarkupString ToHtml(string text)
    {
        var html = WebUtility.HtmlEncode(text);
        html = ChannelTag().Replace(html, $"""<a class="channel" href="#{ChannelsAnchor}">$1</a>""");
        html = CommandTag().Replace(html, """<span class="command">$1</span>""");
        html = UnderlineTag().Replace(html, "<u>$1</u>");

        return new MarkupString(html);
    }

    public static IReadOnlyList<string> FindDisallowedTags(string text) =>
        [.. AnyTag().Matches(text).Select(match => match.Value).Where(tag => !AllowedTags.Contains(tag))];

    private static readonly HashSet<string> AllowedTags = ["<channel>", "<command>", "</>", "<u>", "</u>"];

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
