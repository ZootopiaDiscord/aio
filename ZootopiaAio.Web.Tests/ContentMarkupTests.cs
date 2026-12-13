using ZootopiaAio.Web.Client;

namespace ZootopiaAio.Web.Tests;

public class ContentMarkupTests
{
    [Fact]
    public void ToHtml_EncodesScriptTag()
    {
        var html = ContentMarkup.ToHtml("<script>alert(1)</script>").Value;

        Assert.Equal("&lt;script&gt;alert(1)&lt;/script&gt;", html);
    }

    [Fact]
    public void ToHtml_EncodesImageWithEventHandler()
    {
        var html = ContentMarkup.ToHtml("<img src=x onerror=alert(1)>").Value;

        Assert.Equal("&lt;img src=x onerror=alert(1)&gt;", html);
    }

    [Fact]
    public void ToHtml_EncodesTagInsideChannel()
    {
        var html = ContentMarkup.ToHtml("<channel><b onclick=alert(1)>rules</b></>").Value;

        Assert.Equal(
            """<a class="channel" href="#channels">&lt;b onclick=alert(1)&gt;rules&lt;/b&gt;</a>""",
            html);
    }

    [Fact]
    public void ToHtml_ExpandsChannel()
    {
        var html = ContentMarkup.ToHtml("See <channel>rules</>.").Value;

        Assert.Equal("""See <a class="channel" href="#channels">rules</a>.""", html);
    }

    [Fact]
    public void ToHtml_ExpandsCommand()
    {
        var html = ContentMarkup.ToHtml("Use <command>/help</>.").Value;

        Assert.Equal("""Use <span class="command">/help</span>.""", html);
    }

    [Fact]
    public void ToHtml_ExpandsUnderline()
    {
        var html = ContentMarkup.ToHtml("Do <u>not</u> ping.").Value;

        Assert.Equal("Do <u>not</u> ping.", html);
    }

    [Fact]
    public void ToHtml_EncodesAmpersandAndQuotes()
    {
        var html = ContentMarkup.ToHtml("""Tom & "Jerry" """).Value;

        Assert.Equal("Tom &amp; &quot;Jerry&quot; ", html);
    }

    [Fact]
    public void FindDisallowedTags_IgnoresAllowedTags()
    {
        var tags = ContentMarkup.FindDisallowedTags("<channel>a</> <command>b</> <u>c</u>");

        Assert.Empty(tags);
    }

    [Fact]
    public void FindDisallowedTags_IgnoresTextThatIsNoTag()
    {
        var tags = ContentMarkup.FindDisallowedTags("1 < 2 and 3 > 2, <3");

        Assert.Empty(tags);
    }

    [Fact]
    public void FindDisallowedTags_FindsOtherTags()
    {
        var tags = ContentMarkup.FindDisallowedTags(
            "<script>alert(1)</script> <img src=x onerror=alert(1)> <channel><b>a</b></>");

        Assert.Equal(["<script>", "</script>", "<img src=x onerror=alert(1)>", "<b>", "</b>"], tags);
    }

    [Fact]
    public void FindTags_FindsAllowedAndOtherTags()
    {
        var tags = ContentMarkup.FindTags("<channel>a</> <u>b</u> <b>c</b> and 1 < 2");

        Assert.Equal(["<channel>", "</>", "<u>", "</u>", "<b>", "</b>"], tags);
    }

    [Fact]
    public void ToHtml_TurnsLineBreaksIntoBr()
    {
        var html = ContentMarkup.ToHtml("One\r\nTwo\n\nThree").Value;

        Assert.Equal("One<br>Two<br><br>Three", html);
    }

    [Fact]
    public void ToHtml_TurnsDashLinesIntoOneList()
    {
        var html = ContentMarkup.ToHtml("Events:\n- <command>movie-night</>\n  - party-games\nHave fun!").Value;

        Assert.Equal(
            """Events:<ul><li><span class="command">movie-night</span></li><li>party-games</li></ul>Have fun!""",
            html);
    }

    [Fact]
    public void ToHtml_KeepsDashWithoutSpaceAsText()
    {
        var html = ContentMarkup.ToHtml("-5 degrees\n--").Value;

        Assert.Equal("-5 degrees<br>--", html);
    }

    [Fact]
    public void ToHtml_EncodesTagsInListItems()
    {
        var html = ContentMarkup.ToHtml("- <script>alert(1)</script>").Value;

        Assert.Equal("<ul><li>&lt;script&gt;alert(1)&lt;/script&gt;</li></ul>", html);
    }

    [Fact]
    public void HasLineBreak_FindsBothLineEndings()
    {
        Assert.True(ContentMarkup.HasLineBreak("a\nb"));
        Assert.True(ContentMarkup.HasLineBreak("a\rb"));
        Assert.False(ContentMarkup.HasLineBreak("a b"));
    }
}
