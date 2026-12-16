using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Domain.Taxonomies.Enums;
using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.Taxonomies.Read;

public sealed class TaxonomyReadService(ContentDbContext context)
    : ITaxonomyReadService, IPersistenceService
{
    public async Task<Taxonomy?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Taxonomies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<Taxonomy>> ListAsync(
        TaxonomyKind kind,
        CancellationToken ct = default)
    {
        return await context.Taxonomies
            .AsNoTracking()
            .Where(x => x.Kind == kind)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResult<Taxonomy>> SearchAsync(
        TaxonomyKind kind,
        string? text,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = context.Taxonomies
            .AsNoTracking()
            .Where(x => x.Kind == kind);
        if (!string.IsNullOrWhiteSpace(text))
        {
            var pattern = LikePattern.Contains(text);
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern));
        }

        return await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
    }

    public async Task<IReadOnlyList<Taxonomy>> ListByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default)
    {
        return await context.Taxonomies
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);
    }

    public async Task<bool> IsSlugTakenAsync(
        TaxonomyKind kind,
        Slug slug,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        return await context.Taxonomies
            .AnyAsync(
                x => x.Kind == kind && x.Slug == slug && x.Id != exceptId,
                ct);
    }

    public async Task<bool> IsInUseAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var hasChildren = await context.Taxonomies
            .AnyAsync(x => x.ParentId == id, ct);
        if (hasChildren) return true;

        // Deleted content keeps its terms until it is purged, so it still counts
        return await context.ContentItems
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Taxonomies.Any(a => a.TaxonomyId == id), ct);
    }
}
