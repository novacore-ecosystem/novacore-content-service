using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.Content.Persistence.Engine;

public sealed class ContentDbContext(DbContextOptions<ContentDbContext> options)
    : DbContextBase(options)
{
    public DbSet<ContentType> ContentTypes { get; set; } = null!;
    public DbSet<Taxonomy> Taxonomies { get; set; } = null!;
    public DbSet<EmbedTemplate> EmbedTemplates { get; set; } = null!;
    public DbSet<ContentItem> ContentItems { get; set; } = null!;
}
