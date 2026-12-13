namespace NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;

public interface ITaxonomyWriteService
{
    /// <summary>
    /// Saves a new term.
    /// </summary>
    /// <param name="taxonomy">Term</param>
    Task AddAsync(
        Taxonomy taxonomy,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces labels, position and parent.
    /// </summary>
    /// <param name="id">Term id</param>
    /// <param name="change">New values</param>
    Task UpdateDefinitionAsync(
        Guid id,
        TaxonomyChange change,
        CancellationToken ct = default);

    /// <summary>
    /// Lets content be filed under the term.
    /// </summary>
    /// <param name="id">Term id</param>
    Task ActivateAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Keeps new content from being filed under the term.
    /// </summary>
    /// <param name="id">Term id</param>
    Task DeactivateAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a term nothing uses.
    /// </summary>
    /// <param name="id">Term id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);
}
