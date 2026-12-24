using NovaCore.Content.Application.Features.Embeds.DTOs;

namespace NovaCore.Content.Application.Features.Embeds.Queries.ListEmbedTemplates;

public sealed record ListEmbedTemplatesQuery(EmbedModule? Module) : IQuery<EmbedTemplateDto[]>;
