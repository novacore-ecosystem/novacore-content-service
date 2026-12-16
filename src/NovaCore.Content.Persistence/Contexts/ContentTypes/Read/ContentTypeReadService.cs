using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.ContentTypes.Read;

public sealed class ContentTypeReadService(ContentDbContext context)
    : IContentTypeReadService, IPersistenceService
{
    public async Task<ContentType?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.ContentTypes
            .AsNoTracking()
            .Include(x => x.Fields)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<ContentType?> FindByKeyAsync(
        ContentKey key,
        CancellationToken ct = default)
    {
        return await context.ContentTypes
            .AsNoTracking()
            .Include(x => x.Fields)
            .FirstOrDefaultAsync(x => x.Key == key, ct);
    }

    public async Task<IReadOnlyList<ContentType>> ListAsync(
        CancellationToken ct = default)
    {
        return await context.ContentTypes
            .AsNoTracking()
            .Include(x => x.Fields)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }
}
