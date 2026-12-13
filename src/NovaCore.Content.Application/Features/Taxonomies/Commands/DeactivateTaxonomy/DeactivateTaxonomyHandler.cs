using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

namespace NovaCore.Content.Application.Features.Taxonomies.Commands.DeactivateTaxonomy;

public sealed class DeactivateTaxonomyHandler(
    ITaxonomyReadService taxonomyReadService,
    ITaxonomyWriteService taxonomyWriteService) : ICommandHandler<DeactivateTaxonomyCommand>
{
    public async Task Handle(
        DeactivateTaxonomyCommand request,
        CancellationToken ct = default)
    {
        var taxonomy = await taxonomyReadService.FindAsync(request.Id, ct);
        if (taxonomy?.Kind != request.Kind)
            throw new NotFoundException(nameof(Taxonomy), request.Id);

        await taxonomyWriteService.DeactivateAsync(request.Id, ct);
    }
}
