namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentFieldDefinitionConfig : IEntityTypeConfiguration<ContentFieldDefinition>
{
    public void Configure(EntityTypeBuilder<ContentFieldDefinition> builder)
    {
        builder.ToTable("content_field_definitions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Key)
            .HasConversion(
                x => x.Value,
                x => ContentKey.Create(x))
            .HasMaxLength(ContentKey.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(ContentFieldDefinition.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(ContentFieldDefinition.MaxDescriptionLength);

        builder
            .Property(x => x.FieldType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .HasIndex(x => new { x.ContentTypeId, x.Key })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
