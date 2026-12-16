namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentVersionConfig : IEntityTypeConfiguration<ContentVersion>
{
    public void Configure(EntityTypeBuilder<ContentVersion> builder)
    {
        builder.ToTable("content_versions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .HasMany(x => x.Localizations)
            .WithOne()
            .HasForeignKey(x => x.VersionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.ContentItemId, x.Number })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
