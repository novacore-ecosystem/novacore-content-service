using NovaCore.Content.Application.Features.Taxonomies.DTOs;

namespace NovaCore.Content.Application.Features.Taxonomies.Queries.GetTaxonomy;

public sealed record GetTaxonomyQuery(
    Guid Id,
    TaxonomyKind Kind) : IQuery<TaxonomyDto>;
