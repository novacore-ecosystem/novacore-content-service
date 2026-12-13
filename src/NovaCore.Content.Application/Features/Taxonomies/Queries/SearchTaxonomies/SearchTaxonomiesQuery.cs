using NovaCore.Content.Application.Features.Taxonomies.DTOs;

namespace NovaCore.Content.Application.Features.Taxonomies.Queries.SearchTaxonomies;

public sealed record SearchTaxonomiesQuery(
    TaxonomyKind Kind,
    string? Text,
    int Page,
    int PageSize) : IQuery<PaginatedResult<TaxonomyDto>>;
