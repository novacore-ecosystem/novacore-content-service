namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentPublicationConfig : IEntityTypeConfiguration<ContentPublication>
{
    public void Configure(EntityTypeBuilder<ContentPublication> builder)
    {
        builder.ToTable("content_publications");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(x => x.ContentItemId);
        builder.HasIndex(x => new { x.Status, x.ScheduledAt });
        builder.HasIndex(x => new { x.Status, x.ExpiresAt });

        builder.ConfigureCommonFields();
    }
}
