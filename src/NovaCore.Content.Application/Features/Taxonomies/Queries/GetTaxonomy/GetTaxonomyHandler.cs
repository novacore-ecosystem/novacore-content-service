using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;

namespace NovaCore.Content.Application.Features.Taxonomies.Queries.GetTaxonomy;

public sealed class GetTaxonomyHandler(
    ITaxonomyReadService taxonomyReadService) : IQueryHandler<GetTaxonomyQuery, TaxonomyDto>
{
    public async Task<TaxonomyDto> Handle(
        GetTaxonomyQuery request,
        CancellationToken ct = default)
    {
        var taxonomy = await taxonomyReadService.FindAsync(request.Id, ct);
        if (taxonomy?.Kind != request.Kind)
            throw new NotFoundException(nameof(Taxonomy), request.Id);

        return TaxonomyDto.From(taxonomy);
    }
}
