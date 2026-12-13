namespace NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

public sealed record TaxonomyChange(
    Slug Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder);
