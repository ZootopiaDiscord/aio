using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Data.Entities;

/// <summary>
/// The current version of one section. A save names the version it was based on and only succeeds while
/// that version is still current, so concurrent saves of the same section cannot overwrite each other.
/// </summary>
public sealed class SectionVersion
{
    public ContentSection Section { get; set; }
    public int Version { get; set; }
}

internal sealed class SectionVersionConfiguration : IEntityTypeConfiguration<SectionVersion>
{
    public void Configure(EntityTypeBuilder<SectionVersion> entity)
    {
        entity.HasKey(v => v.Section);

        // Every section has its row from the start, so a save only ever updates it.
        entity.HasData(Enum.GetValues<ContentSection>()
            .Select(section => new SectionVersion { Section = section, Version = 0 }));
    }
}
