namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentTypeConfig : IEntityTypeConfiguration<ContentType>
{
    public void Configure(EntityTypeBuilder<ContentType> builder)
    {
        builder.ToTable("content_types");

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
            .HasMaxLength(ContentType.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(ContentType.MaxDescriptionLength);

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .HasMany(x => x.Fields)
            .WithOne()
            .HasForeignKey(x => x.ContentTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Key)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
