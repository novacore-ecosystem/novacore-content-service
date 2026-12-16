namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentContributorConfig : IEntityTypeConfiguration<ContentContributor>
{
    public void Configure(EntityTypeBuilder<ContentContributor> builder)
    {
        builder.ToTable("content_contributors");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .HasIndex(x => new { x.ContentItemId, x.UserId, x.Role })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
