using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.Application.Abstractions.Persistence.Embeds;

public interface IEmbedTemplateReadService
{
    /// <summary>
    /// Reads a template
    /// </summary>
    /// <param name="id">Template id</param>
    /// <returns>The template, or null</returns>
    Task<EmbedTemplate?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the template of a module by its code
    /// </summary>
    /// <param name="module">Module</param>
    /// <param name="code">Code</param>
    /// <returns>The template, or null</returns>
    Task<EmbedTemplate?> FindByCodeAsync(
        EmbedModule module,
        string code,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the fallback template of a module
    /// </summary>
    /// <param name="module">Module</param>
    /// <returns>The template, or null</returns>
    Task<EmbedTemplate?> FindDefaultAsync(
        EmbedModule module,
        CancellationToken ct = default);

    /// <summary>
    /// Lists templates, optionally of one module
    /// </summary>
    /// <param name="module">Module, or null for all</param>
    /// <returns>A collection of templates</returns>
    Task<IReadOnlyList<EmbedTemplate>> ListAsync(
        EmbedModule? module,
        CancellationToken ct = default);
}
