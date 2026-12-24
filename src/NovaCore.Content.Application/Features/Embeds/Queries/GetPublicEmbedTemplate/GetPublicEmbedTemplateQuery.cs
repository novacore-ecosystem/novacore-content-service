using NovaCore.Content.Application.Features.Embeds.DTOs;

namespace NovaCore.Content.Application.Features.Embeds.Queries.GetPublicEmbedTemplate;

public sealed record GetPublicEmbedTemplateQuery(
    EmbedModule Module,
    string? Code) : IQuery<PublicEmbedTemplateDto>;
