using System.Text.Json;

using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Content.Domain.Contents.ValueObjects;

namespace NovaCore.Content.Persistence.Configs;

public sealed class ContentLocalizationConfig : IEntityTypeConfiguration<ContentLocalization>
{
    public void Configure(EntityTypeBuilder<ContentLocalization> builder)
    {
        builder.ToTable("content_localizations");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Culture)
            .HasConversion(
                x => x.Value,
                x => LanguageCode.Create(x))
            .HasMaxLength(10)
            .IsRequired();

        builder
            .Property(x => x.Title)
            .HasMaxLength(ContentLocalization.MaxTitleLength)
            .IsRequired();

        builder
            .Property(x => x.Summary)
            .HasMaxLength(ContentLocalization.MaxSummaryLength);

        builder
            .Property(x => x.Body)
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .Property(x => x.Fields)
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .Property(x => x.Seo)
            .HasConversion(
                x => JsonSerializer.Serialize(x, JsonSerializerOptions.Web),
                x => JsonSerializer.Deserialize<SeoMetadata>(
                    x,
                    JsonSerializerOptions.Web) ?? new SeoMetadata())
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .HasIndex(x => new { x.VersionId, x.Culture })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
