using NovaCore.Content.Application.Features.Embeds.DTOs;

namespace NovaCore.Content.Application.Features.Embeds.Queries.GetPublicEmbedTemplate;

public sealed class GetPublicEmbedTemplateHandler(
    IEmbedTemplateReadService readService) : IQueryHandler<GetPublicEmbedTemplateQuery, PublicEmbedTemplateDto>
{
    public async Task<PublicEmbedTemplateDto> Handle(
        GetPublicEmbedTemplateQuery request,
        CancellationToken ct = default)
    {
        var requested = string.IsNullOrWhiteSpace(request.Code)
            ? null
            : await readService.FindByCodeAsync(
                request.Module,
                request.Code,
                ct);
        var template = requested
            ?? await readService.FindDefaultAsync(request.Module, ct)
            ?? throw new NotFoundException(nameof(EmbedTemplate), request.Module);

        return new PublicEmbedTemplateDto(
            template.Module,
            template.Code,
            template.Settings,
            requested is null);
    }
}
