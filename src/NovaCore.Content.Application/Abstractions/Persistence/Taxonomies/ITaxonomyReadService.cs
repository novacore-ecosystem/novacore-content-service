namespace NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

public interface ITaxonomyReadService
{
    /// <summary>
    /// Reads one term
    /// </summary>
    /// <param name="id">Term id</param>
    /// <returns>The term, or null</returns>
    Task<Taxonomy?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads every term of a kind in display order
    /// </summary>
    /// <param name="kind">Category or tag</param>
    /// <returns>A collection of terms</returns>
    Task<IReadOnlyList<Taxonomy>> ListAsync(
        TaxonomyKind kind,
        CancellationToken ct = default);

    /// <summary>
    /// Reads one page of terms whose name contains the text
    /// </summary>
    /// <param name="kind">Category or tag</param>
    /// <param name="text">Part of the name</param>
    /// <param name="page">Page number from one</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>The page</returns>
    Task<PaginatedResult<Taxonomy>> SearchAsync(
        TaxonomyKind kind,
        string? text,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the terms with the given ids
    /// </summary>
    /// <param name="ids">Term ids</param>
    /// <returns>A collection of found terms</returns>
    Task<IReadOnlyList<Taxonomy>> ListByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default);

    /// <summary>
    /// Whether another term of the kind already has the slug
    /// </summary>
    /// <param name="kind">Category or tag</param>
    /// <param name="slug">Slug</param>
    /// <param name="exceptId">Term to ignore</param>
    /// <returns>True when taken</returns>
    Task<bool> IsSlugTakenAsync(
        TaxonomyKind kind,
        TaxonomySlug slug,
        Guid? exceptId,
        CancellationToken ct = default);

    /// <summary>
    /// Whether the term has terms below it or content filed under it
    /// </summary>
    /// <param name="id">Term id</param>
    /// <returns>True when in use</returns>
    Task<bool> IsInUseAsync(
        Guid id,
        CancellationToken ct = default);
}
