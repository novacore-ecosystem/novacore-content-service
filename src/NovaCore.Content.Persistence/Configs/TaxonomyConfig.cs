namespace NovaCore.Content.Persistence.Configs;

public sealed class TaxonomyConfig : IEntityTypeConfiguration<Taxonomy>
{
    public void Configure(EntityTypeBuilder<Taxonomy> builder)
    {
        builder.ToTable("taxonomies");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Kind)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Slug)
            .HasConversion(
                x => x.Value,
                x => Slug.Create(x))
            .HasMaxLength(Slug.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(Taxonomy.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(Taxonomy.MaxDescriptionLength);

        builder
            .HasOne<Taxonomy>()
            .WithMany()
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.Kind, x.Slug })
            .IsUnique();
        builder.HasIndex(x => x.ParentId);

        builder.ConfigureCommonFields();
    }
}
