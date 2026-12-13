namespace NovaCore.Content.Application.Features.Taxonomies.DTOs;

public sealed record CategoryNodeDto(
    TaxonomyDto Category,
    IReadOnlyList<CategoryNodeDto> Children);
