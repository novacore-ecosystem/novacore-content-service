using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Common;

namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentTaxonomies;

public sealed class SetContentTaxonomiesHandler(
    ITaxonomyReadService taxonomyReadService,
    IContentReadService contentReadService,
    IContentWriteService contentWriteService) : ICommandHandler<SetContentTaxonomiesCommand>
{
    public async Task Handle(
        SetContentTaxonomiesCommand request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);

        var terms = await taxonomyReadService.ListByIdsAsync(
            request.TaxonomyIds,
            ct);
        var held = item.Taxonomies
            .Select(x => x.TaxonomyId)
            .ToHashSet();
        ContentTermRules.EnsureUsable(
            request.TaxonomyIds,
            terms,
            held);

        await contentWriteService.SetTaxonomiesAsync(
            request.Id,
            request.TaxonomyIds,
            ct);
    }
}
