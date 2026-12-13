using Microsoft.EntityFrameworkCore;
using ContentSection = ZootopiaAio.Web.Contracts.EditContent.ContentSection;
using ZootopiaAio.Web.Data.Entities;

namespace ZootopiaAio.Web.Data;

/// <summary>
/// The editable site content, its section versions and the audit log, all in the <c>web</c> schema. Table and
/// column names come from the snake case naming convention, so none are configured here.
/// </summary>
public sealed class SiteContentDbContext(DbContextOptions<SiteContentDbContext> options) : DbContext(options)
{
    public const string Schema = "web";

    public DbSet<Rule> Rules => Set<Rule>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ChannelCategory> ChannelCategories => Set<ChannelCategory>();
    public DbSet<Channel> Channels => Set<Channel>();
    public DbSet<Bot> Bots => Set<Bot>();
    public DbSet<MinorBot> MinorBots => Set<MinorBot>();
    public DbSet<Moderator> Moderators => Set<Moderator>();
    public DbSet<SectionVersion> SectionVersions => Set<SectionVersion>();
    public DbSet<ContentChange> ContentChanges => Set<ContentChange>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Stored by name, so the rows stay readable and reordering the enums cannot change their meaning.
        configurationBuilder.Properties<RuleKind>().HaveConversion<string>();
        configurationBuilder.Properties<ContentSection>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // Each entity's configuration lives in the entity's own file.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SiteContentDbContext).Assembly);
    }
}
