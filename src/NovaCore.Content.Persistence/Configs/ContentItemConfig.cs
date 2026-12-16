namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentItemConfig : IEntityTypeConfiguration<ContentItem>
{
    public void Configure(EntityTypeBuilder<ContentItem> builder)
    {
        builder.ToTable("content_items");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Slug)
            .HasConversion(
                x => x.Value,
                x => Slug.Create(x))
            .HasMaxLength(Slug.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Visibility)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.ThumbnailUrl)
            .HasMaxLength(ContentItem.MaxThumbnailLength);

        builder
            .HasOne<ContentType>()
            .WithMany()
            .HasForeignKey(x => x.ContentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(x => x.Versions)
            .WithOne()
            .HasForeignKey(x => x.ContentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Publications)
            .WithOne()
            .HasForeignKey(x => x.ContentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Contributors)
            .WithOne()
            .HasForeignKey(x => x.ContentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Relationships)
            .WithOne()
            .HasForeignKey(x => x.ContentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Taxonomies)
            .WithOne()
            .HasForeignKey(x => x.ContentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Review)
            .WithOne()
            .HasForeignKey<ProductReview>(x => x.ContentItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.ContentTypeId, x.Slug })
            .IsUnique()
            .HasFilter("is_deleted = false");
        builder.HasIndex(x => new { x.Status, x.PublishedAt });
        builder.HasIndex(x => x.AuthorId);
        builder.HasIndex(x => x.DeletedAt);

        builder.ConfigureCommonFields();
    }
}
