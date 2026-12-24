using NovaCore.Content.Application.Abstractions.Persistence.Embeds;
using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.Persistence.Contexts.Embeds.Read;

public sealed class EmbedTemplateReadService(ContentDbContext context)
    : IEmbedTemplateReadService, IPersistenceService
{
    public async Task<EmbedTemplate?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.EmbedTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<EmbedTemplate?> FindByCodeAsync(
        EmbedModule module,
        string code,
        CancellationToken ct = default)
    {
        var normalized = code.Trim().ToLowerInvariant();

        return await context.EmbedTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Module == module && x.Code == normalized,
                ct);
    }

    public async Task<EmbedTemplate?> FindDefaultAsync(
        EmbedModule module,
        CancellationToken ct = default)
    {
        return await context.EmbedTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Module == module && x.IsDefault,
                ct);
    }

    public async Task<IReadOnlyList<EmbedTemplate>> ListAsync(
        EmbedModule? module,
        CancellationToken ct = default)
    {
        return await context.EmbedTemplates
            .AsNoTracking()
            .Where(x => module == null || x.Module == module)
            .OrderBy(x => x.Module)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);
    }
}
