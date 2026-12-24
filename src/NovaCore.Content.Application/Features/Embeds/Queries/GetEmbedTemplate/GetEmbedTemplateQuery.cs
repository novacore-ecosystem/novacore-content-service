using NovaCore.Content.Application.Features.Embeds.DTOs;

namespace NovaCore.Content.Application.Features.Embeds.Queries.GetEmbedTemplate;

public sealed record GetEmbedTemplateQuery(Guid Id) : IQuery<EmbedTemplateDto>;
