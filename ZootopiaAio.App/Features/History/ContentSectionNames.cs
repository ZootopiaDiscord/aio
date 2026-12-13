using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.App.Features.History;

internal static class ContentSectionNames
{
    extension(ContentSection section)
    {
        /// <summary>Name as the landing page overview shows it, e.g. "Other Rules".</summary>
        public string DisplayName => section switch
        {
            ContentSection.Rules => "Rules",
            ContentSection.OtherRules => "Other Rules",
            ContentSection.ZpdRules => "ZPD Rules",
            ContentSection.Channels => "Channels",
            ContentSection.Roles => "Roles",
            ContentSection.Bots => "Bots",
            ContentSection.MinorBots => "Minor Bots",
            ContentSection.Moderators => "Moderators",
            _ => section.ToString()
        };
    }
}
