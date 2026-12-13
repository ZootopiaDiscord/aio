using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using ZootopiaAio.Web.Contracts.EditContent;
using ZootopiaAio.Web.Data.Entities;

namespace ZootopiaAio.Web.Features.History;

/// <summary>
/// Read audit entries in their section's current shape. Never deserialize <see cref="ContentChange.Content" /> directly.
/// </summary>
public static class SnapshotReader
{
    // Each upgrades JSON from FromVersion to FromVersion + 1. Add one whenever a section's SchemaVersion is raised.
    private static readonly Dictionary<(ContentSection Section, int FromVersion), Func<JsonNode, JsonNode>> Upgraders = [];

    /// <exception cref="InvalidOperationException">The type does not fit the section, or the version cannot be upgraded.</exception>
    public static TContent Read<TContent>(ContentChange entry)
    {
        var (contentType, currentVersion) = Describe(entry.Section);

        if (typeof(TContent) != contentType)
        {
            throw new InvalidOperationException(
                $"Audit entry {entry.Id} of {entry.Section} holds {contentType.Name}, not {typeof(TContent).Name}.");
        }

        var json = Upgrade(entry, currentVersion);
        var typeInfo = (JsonTypeInfo<TContent>)EditContentJsonContext.Default.GetTypeInfo(typeof(TContent))!;

        return json.Deserialize(typeInfo)
               ?? throw new InvalidOperationException($"Audit entry {entry.Id} has no content.");
    }

    private static JsonNode Upgrade(ContentChange entry, int currentVersion)
    {
        // A newer version comes from a newer build. Reading it would drop what this build does not know.
        if (entry.SchemaVersion < 1 || entry.SchemaVersion > currentVersion)
        {
            throw new InvalidOperationException(
                $"Audit entry {entry.Id} of {entry.Section} has schema version {entry.SchemaVersion}, expected 1 to {currentVersion}.");
        }

        var json = JsonNode.Parse(entry.Content)
                   ?? throw new InvalidOperationException($"Audit entry {entry.Id} has no content.");

        for (var version = entry.SchemaVersion; version < currentVersion; version++)
        {
            if (!Upgraders.TryGetValue((entry.Section, version), out var upgrade))
            {
                throw new InvalidOperationException(
                    $"Section {entry.Section} has no upgrader from schema version {version}, needed to read audit entry {entry.Id}.");
            }

            json = upgrade(json);
        }

        return json;
    }

    private static (Type ContentType, int CurrentVersion) Describe(ContentSection section)
    {
        return section switch
        {
            ContentSection.Rules => (typeof(RulesContent), RulesContent.SchemaVersion),
            ContentSection.OtherRules => (typeof(OtherRulesContent), OtherRulesContent.SchemaVersion),
            ContentSection.ZpdRules => (typeof(ZpdRulesContent), ZpdRulesContent.SchemaVersion),
            ContentSection.Channels => (typeof(ChannelsContent), ChannelsContent.SchemaVersion),
            ContentSection.Roles => (typeof(RolesContent), RolesContent.SchemaVersion),
            ContentSection.Bots => (typeof(BotsContent), BotsContent.SchemaVersion),
            ContentSection.MinorBots => (typeof(MinorBotsContent), MinorBotsContent.SchemaVersion),
            ContentSection.Moderators => (typeof(ModeratorsContent), ModeratorsContent.SchemaVersion),
            _ => throw new ArgumentOutOfRangeException(nameof(section), section, "Unknown section.")
        };
    }
}
