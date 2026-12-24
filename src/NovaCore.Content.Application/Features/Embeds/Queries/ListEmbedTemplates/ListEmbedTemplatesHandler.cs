using NovaCore.Content.Application.Features.Embeds.DTOs;

namespace NovaCore.Content.Application.Features.Embeds.Queries.ListEmbedTemplates;

public sealed class ListEmbedTemplatesHandler(
    IEmbedTemplateReadService readService) : IQueryHandler<ListEmbedTemplatesQuery, EmbedTemplateDto[]>
{
    public async Task<EmbedTemplateDto[]> Handle(
        ListEmbedTemplatesQuery request,
        CancellationToken ct = default)
    {
        var templates = await readService.ListAsync(request.Module, ct);

        return templates
            .Select(EmbedTemplateDto.From)
            .ToArray();
    }
}
