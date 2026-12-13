using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

namespace NovaCore.Content.Application.Features.Taxonomies.Commands.ActivateTaxonomy;

public sealed class ActivateTaxonomyHandler(
    ITaxonomyReadService taxonomyReadService,
    ITaxonomyWriteService taxonomyWriteService) : ICommandHandler<ActivateTaxonomyCommand>
{
    public async Task Handle(
        ActivateTaxonomyCommand request,
        CancellationToken ct = default)
    {
        var taxonomy = await taxonomyReadService.FindAsync(request.Id, ct);
        if (taxonomy?.Kind != request.Kind)
            throw new NotFoundException(nameof(Taxonomy), request.Id);

        await taxonomyWriteService.ActivateAsync(request.Id, ct);
    }
}
