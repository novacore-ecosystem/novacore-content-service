namespace NovaCore.Content.Application.Features.Taxonomies.DTOs;

public sealed record TaxonomyDto(
    Guid Id,
    TaxonomyKind Kind,
    string Slug,
    string Name,
    string Description,
    Guid? ParentId,
    int SortOrder,
    bool IsActive)
{
    /// <summary>
    /// Maps a term.
    /// </summary>
    /// <param name="taxonomy">Term</param>
    /// <returns>The DTO</returns>
    public static TaxonomyDto From(Taxonomy taxonomy)
        => new(
            taxonomy.Id,
            taxonomy.Kind,
            taxonomy.Slug.Value,
            taxonomy.Name,
            taxonomy.Description,
            taxonomy.ParentId,
            taxonomy.SortOrder,
            taxonomy.IsActive);
}
