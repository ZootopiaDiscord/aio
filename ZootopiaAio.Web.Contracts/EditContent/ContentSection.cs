using System.Text.Json.Serialization;

namespace ZootopiaAio.Web.Contracts.EditContent;

/// <summary>
/// A part of the site content that mods edit, version and audit as one unit.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<ContentSection>))]
public enum ContentSection
{
    Rules,
    OtherRules,
    ZpdRules,
    Channels,
    Roles,
    Bots,
    MinorBots,
    Moderators
}
