using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

namespace NovaCore.Content.Application.Features.Taxonomies.Commands.DeleteTaxonomy;

public sealed class DeleteTaxonomyHandler(
    ITaxonomyReadService taxonomyReadService,
    ITaxonomyWriteService taxonomyWriteService) : ICommandHandler<DeleteTaxonomyCommand>
{
    public async Task Handle(
        DeleteTaxonomyCommand request,
        CancellationToken ct = default)
    {
        var taxonomy = await taxonomyReadService.FindAsync(request.Id, ct);
        if (taxonomy?.Kind != request.Kind)
            throw new NotFoundException(nameof(Taxonomy), request.Id);

        var inUse = await taxonomyReadService.IsInUseAsync(request.Id, ct);
        if (inUse)
            throw new ConflictException("The term still has subcategories or content; move them first or deactivate it.");

        await taxonomyWriteService.DeleteAsync(request.Id, ct);
    }
}
