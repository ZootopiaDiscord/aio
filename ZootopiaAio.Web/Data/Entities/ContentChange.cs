using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZootopiaAio.Web.Contracts.EditContent;

namespace ZootopiaAio.Web.Data.Entities;

/// <summary>
/// One audit log entry: the state of a section after a save or restore. The state before it is the content of
/// the previous entry for the same section, so entries are never deleted.
/// </summary>
public sealed class ContentChange
{
    public long Id { get; set; }
    public ContentSection Section { get; set; }

    /// <summary>Subject of the mod who saved, as issued by Keycloak.</summary>
    public required string ChangedBySub { get; set; }

    /// <summary>Display name of the mod at the time of the save.</summary>
    public required string ChangedByName { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    /// <summary>The section's content DTO as JSON.</summary>
    public required string Content { get; set; }

    /// <summary>The shape of <see cref="Content" />, the section's schema version at the time of the save.</summary>
    public int SchemaVersion { get; set; }

    /// <summary>The entry whose content a restore brought back, or <c>null</c> for an ordinary save.</summary>
    public long? RestoredFromId { get; set; }

    public ContentChange? RestoredFrom { get; set; }
}

internal sealed class ContentChangeConfiguration : IEntityTypeConfiguration<ContentChange>
{
    public void Configure(EntityTypeBuilder<ContentChange> entity)
    {
        entity.Property(c => c.Content).HasColumnType("jsonb");

        // Finds the previous entry of a section, which holds the state before a change.
        entity.HasIndex(c => new { c.Section, c.Id });

        entity.HasOne(c => c.RestoredFrom)
            .WithMany()
            .HasForeignKey(c => c.RestoredFromId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
