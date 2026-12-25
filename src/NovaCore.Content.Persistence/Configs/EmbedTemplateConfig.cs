using NovaCore.Content.Domain.Embeds;

namespace NovaCore.Content.Persistence.Configs;

public sealed class EmbedTemplateConfig : IEntityTypeConfiguration<EmbedTemplate>
{
    public void Configure(EntityTypeBuilder<EmbedTemplate> builder)
    {
        builder.ToTable("embed_templates");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Module)
            .IsRequired();

        builder
            .Property(x => x.Code)
            .HasMaxLength(EmbedTemplate.MaxCodeLength)
            .IsRequired();

        builder
            .Property(x => x.Name)
            .HasMaxLength(EmbedTemplate.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Settings)
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .HasIndex(x => new { x.Module, x.Code })
            .IsUnique();
        builder
            .HasIndex(x => x.Module)
            .HasFilter("\"is_default\" = true")
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
