using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Common;

namespace NovaCore.Content.Application.Features.Taxonomies.Commands.UpdateTaxonomy;

public sealed class UpdateTaxonomyHandler(
    ITaxonomyReadService taxonomyReadService,
    ITaxonomyWriteService taxonomyWriteService) : ICommandHandler<UpdateTaxonomyCommand>
{
    public async Task Handle(
        UpdateTaxonomyCommand request,
        CancellationToken ct = default)
    {
        var taxonomy = await taxonomyReadService.FindAsync(request.Id, ct);
        if (taxonomy?.Kind != request.Kind)
            throw new NotFoundException(nameof(Taxonomy), request.Id);

        var slug = Domain.ValueObjects.Slug.Create(request.Slug);
        var taken = await taxonomyReadService.IsSlugTakenAsync(
            request.Kind,
            slug,
            request.Id,
            ct);
        if (taken)
            throw new ConflictException($"The slug '{slug}' is already used.");

        if (request.ParentId is not null)
        {
            var categories = await taxonomyReadService.ListAsync(
                TaxonomyKind.Category,
                ct);
            if (categories.All(x => x.Id != request.ParentId))
                throw new NotFoundException(nameof(Taxonomy), request.ParentId);

            var loops = CategoryTree.WouldLoop(
                categories,
                request.Id,
                request.ParentId.Value);
            if (loops)
                throw new BadRequestException("A category cannot sit below itself.");
        }

        var change = new TaxonomyChange(
            slug,
            request.Name,
            request.Description,
            request.ParentId,
            request.SortOrder);
        await taxonomyWriteService.UpdateDefinitionAsync(
            request.Id,
            change,
            ct);
    }
}
