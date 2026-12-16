namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentRelationshipConfig : IEntityTypeConfiguration<ContentRelationship>
{
    public void Configure(EntityTypeBuilder<ContentRelationship> builder)
    {
        builder.ToTable("content_relationships");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .HasIndex(x => new { x.ContentItemId, x.Type, x.TargetId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
