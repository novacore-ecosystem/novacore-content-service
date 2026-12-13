namespace NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

public interface IContentTypeReadService
{
    /// <summary>
    /// Reads a type with its fields.
    /// </summary>
    /// <param name="id">Type id</param>
    /// <returns>The type, or null</returns>
    Task<ContentType?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads a type with its fields by key.
    /// </summary>
    /// <param name="key">Key</param>
    /// <returns>The type, or null</returns>
    Task<ContentType?> FindByKeyAsync(
        ContentKey key,
        CancellationToken ct = default);

    /// <summary>
    /// Reads every type with its fields, ordered by name.
    /// </summary>
    /// <returns>A collection of types</returns>
    Task<IReadOnlyList<ContentType>> ListAsync(CancellationToken ct = default);
}
