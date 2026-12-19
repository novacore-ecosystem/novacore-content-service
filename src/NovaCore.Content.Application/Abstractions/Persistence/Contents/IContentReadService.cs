namespace NovaCore.Content.Application.Abstractions.Persistence.Contents;

public interface IContentReadService
{
    /// <summary>
    /// Reads content with everything it holds
    /// </summary>
    /// <param name="id">Content id</param>
    /// <returns>The content, or null</returns>
    Task<ContentItem?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads deleted content
    /// </summary>
    /// <param name="id">Content id</param>
    /// <returns>The content, or null when it is not deleted</returns>
    Task<ContentItem?> FindDeletedAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads published content of a type by its address
    /// </summary>
    /// <param name="contentTypeId">Content type id</param>
    /// <param name="slug">Slug</param>
    /// <returns>The content, or null</returns>
    Task<ContentItem?> FindPublishedAsync(
        Guid contentTypeId,
        ContentSlug slug,
        CancellationToken ct = default);

    /// <summary>
    /// Reads one page of matching content without bodies, newest first
    /// </summary>
    /// <param name="search">Filters</param>
    /// <param name="page">Page number from one</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>The page</returns>
    Task<PaginatedResult<ContentListRow>> SearchAsync(
        ContentSearch search,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Whether other content of the type already has the slug
    /// </summary>
    /// <param name="contentTypeId">Content type id</param>
    /// <param name="slug">Slug</param>
    /// <param name="exceptId">Content to ignore</param>
    /// <returns>True when taken</returns>
    Task<bool> IsSlugTakenAsync(
        Guid contentTypeId,
        ContentSlug slug,
        Guid? exceptId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists content with a planned release or an expiry that is due
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>A collection of content ids</returns>
    Task<IReadOnlyList<Guid>> ListDueIdsAsync(
        DateTime now,
        CancellationToken ct = default);
}
