using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Data.Entities;
using ZootopiaAio.Web.Features.History;

namespace ZootopiaAio.Web.Tests.History;

public sealed class SnapshotReaderTests
{
    private const string RulesJson = """{"items":[{"text":"Be kind","subItems":["Always"]}]}""";

    [Fact]
    public void Read_CurrentVersion_ReturnsContent()
    {
        var content = SnapshotReader.Read<RulesContent>(Entry(ContentSection.Rules, RulesContent.SchemaVersion));

        var item = Assert.Single(content.Items);
        Assert.Equal("Be kind", item.Text);
        Assert.Equal(["Always"], item.SubItems);
    }

    [Fact]
    public void Read_NewerVersion_Throws()
    {
        var entry = Entry(ContentSection.Rules, RulesContent.SchemaVersion + 1);

        var exception = Assert.Throws<InvalidOperationException>(() => SnapshotReader.Read<RulesContent>(entry));

        Assert.Contains($"schema version {RulesContent.SchemaVersion + 1}", exception.Message);
    }

    [Fact]
    public void Read_VersionBelowOne_Throws()
    {
        var entry = Entry(ContentSection.Rules, 0);

        var exception = Assert.Throws<InvalidOperationException>(() => SnapshotReader.Read<RulesContent>(entry));

        Assert.Contains("schema version 0", exception.Message);
    }

    [Fact]
    public void Read_ContentTypeOfOtherSection_Throws()
    {
        var entry = Entry(ContentSection.ZpdRules, ZpdRulesContent.SchemaVersion);

        var exception = Assert.Throws<InvalidOperationException>(() => SnapshotReader.Read<RulesContent>(entry));

        Assert.Contains(nameof(ZpdRulesContent), exception.Message);
    }

    private static ContentChange Entry(ContentSection section, int schemaVersion)
    {
        return new ContentChange
        {
            Id = 42,
            Section = section,
            ChangedBySub = "sub",
            ChangedByName = "Mod",
            Content = RulesJson,
            SchemaVersion = schemaVersion
        };
    }
}
