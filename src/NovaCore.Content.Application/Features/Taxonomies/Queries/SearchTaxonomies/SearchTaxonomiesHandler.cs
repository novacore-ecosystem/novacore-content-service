using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;

namespace NovaCore.Content.Application.Features.Taxonomies.Queries.SearchTaxonomies;

public sealed class SearchTaxonomiesHandler(
    ITaxonomyReadService taxonomyReadService) : IQueryHandler<SearchTaxonomiesQuery, PaginatedResult<TaxonomyDto>>
{
    public async Task<PaginatedResult<TaxonomyDto>> Handle(
        SearchTaxonomiesQuery request,
        CancellationToken ct = default)
    {
        var page = await taxonomyReadService.SearchAsync(
            request.Kind,
            request.Text,
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(TaxonomyDto.From)
            .ToList();

        return PaginatedResult<TaxonomyDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
