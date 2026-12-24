namespace NovaCore.Content.Application.Features.Embeds.DTOs;

public sealed record PublicEmbedTemplateDto(
    EmbedModule Module,
    string Code,
    string Settings,
    bool IsFallback);
