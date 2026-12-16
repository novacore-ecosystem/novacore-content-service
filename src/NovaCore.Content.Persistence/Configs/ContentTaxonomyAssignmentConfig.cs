namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentTaxonomyAssignmentConfig : IEntityTypeConfiguration<ContentTaxonomyAssignment>
{
    public void Configure(EntityTypeBuilder<ContentTaxonomyAssignment> builder)
    {
        builder.ToTable("content_taxonomy_assignments");

        builder.HasKey(x => new { x.ContentItemId, x.TaxonomyId });

        builder
            .HasOne<Taxonomy>()
            .WithMany()
            .HasForeignKey(x => x.TaxonomyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.TaxonomyId);

        builder.ConfigureAuditFields();
    }
}
