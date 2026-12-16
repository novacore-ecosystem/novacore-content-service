using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

namespace NovaCore.Content.Application.Features.Taxonomies.Commands.CreateTaxonomy;

public sealed class CreateTaxonomyHandler(
    ITaxonomyReadService taxonomyReadService,
    ITaxonomyWriteService taxonomyWriteService) : ICommandHandler<CreateTaxonomyCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTaxonomyCommand request,
        CancellationToken ct = default)
    {
        var slug = Domain.ValueObjects.Slug.Create(request.Slug);
        var taken = await taxonomyReadService.IsSlugTakenAsync(
            request.Kind,
            slug,
            exceptId: null,
            ct);
        if (taken)
            throw new ConflictException($"The slug '{slug}' is already used.");

        if (request.ParentId is not null)
        {
            var parent = await taxonomyReadService.FindAsync(
                request.ParentId.Value,
                ct);
            if (parent?.Kind != TaxonomyKind.Category)
                throw new NotFoundException(nameof(Taxonomy), request.ParentId);
        }

        var taxonomy = Taxonomy.Create(
            request.Kind,
            slug,
            request.Name,
            request.Description,
            request.ParentId,
            request.SortOrder);
        await taxonomyWriteService.AddAsync(taxonomy, ct);

        return taxonomy.Id;
    }
}
