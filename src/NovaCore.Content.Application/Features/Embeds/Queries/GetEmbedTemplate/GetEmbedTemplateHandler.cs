using NovaCore.Content.Application.Features.Embeds.DTOs;

namespace NovaCore.Content.Application.Features.Embeds.Queries.GetEmbedTemplate;

public sealed class GetEmbedTemplateHandler(
    IEmbedTemplateReadService readService) : IQueryHandler<GetEmbedTemplateQuery, EmbedTemplateDto>
{
    public async Task<EmbedTemplateDto> Handle(
        GetEmbedTemplateQuery request,
        CancellationToken ct = default)
    {
        var template = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(EmbedTemplate), request.Id);

        return EmbedTemplateDto.From(template);
    }
}
