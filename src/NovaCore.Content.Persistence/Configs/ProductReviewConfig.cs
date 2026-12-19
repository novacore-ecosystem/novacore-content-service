namespace NovaCore.Content.Persistence.Configs;

public sealed class ProductReviewConfig : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        builder.ToTable("product_reviews");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Rating)
            .HasPrecision(3, 1);

        builder
            .HasIndex(x => x.ContentItemId)
            .IsUnique();
        builder.HasIndex(x => x.ProductId);

        builder.ConfigureCommonFields();
    }
}
