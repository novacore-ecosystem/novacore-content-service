namespace NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

public interface IContentTypeWriteService
{
    /// <summary>
    /// Saves a new type.
    /// </summary>
    /// <param name="contentType">Type</param>
    Task AddAsync(
        ContentType contentType,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the labels.
    /// </summary>
    /// <param name="id">Type id</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    Task RenameAsync(
        Guid id,
        string name,
        string? description,
        CancellationToken ct = default);

    /// <summary>
    /// Lets new content use the type.
    /// </summary>
    /// <param name="id">Type id</param>
    Task ActivateAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Keeps new content from using the type.
    /// </summary>
    /// <param name="id">Type id</param>
    Task DeactivateAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a field.
    /// </summary>
    /// <param name="id">Type id</param>
    /// <param name="field">Settings of the field</param>
    /// <returns>Id of the field</returns>
    Task<Guid> AddFieldAsync(
        Guid id,
        NewContentField field,
        CancellationToken ct = default);

    /// <summary>
    /// Changes a field.
    /// </summary>
    /// <param name="id">Type id</param>
    /// <param name="fieldId">Field id</param>
    /// <param name="change">Editable settings</param>
    Task UpdateFieldAsync(
        Guid id,
        Guid fieldId,
        ContentFieldChange change,
        CancellationToken ct = default);

    /// <summary>
    /// Drops a field.
    /// </summary>
    /// <param name="id">Type id</param>
    /// <param name="fieldId">Field id</param>
    Task RemoveFieldAsync(
        Guid id,
        Guid fieldId,
        CancellationToken ct = default);
}
