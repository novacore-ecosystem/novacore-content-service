namespace NovaCore.Content.Application.Abstractions.Persistence.Embeds;

public interface IEmbedTemplateWriteService
{
    /// <summary>
    /// Saves a new template; the first template of a module becomes its default
    /// </summary>
    /// <param name="template">Template</param>
    Task AddAsync(
        EmbedTemplate template,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the name and settings
    /// </summary>
    /// <param name="id">Template id</param>
    /// <param name="name">Name</param>
    /// <param name="settings">Settings as a JSON object</param>
    Task UpdateAsync(
        Guid id,
        string name,
        string settings,
        CancellationToken ct = default);

    /// <summary>
    /// Makes a template the fallback of its module
    /// </summary>
    /// <param name="id">Template id</param>
    Task SetDefaultAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes a template that is not the default
    /// </summary>
    /// <param name="id">Template id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);
}
