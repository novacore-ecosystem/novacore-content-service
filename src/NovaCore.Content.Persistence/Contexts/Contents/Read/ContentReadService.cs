using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.Contents.Read;

public sealed class ContentReadService(ContentDbContext context)
    : IContentReadService, IPersistenceService
{
    public async Task<ContentItem?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.ContentItems
            .AsNoTracking()
            .Include(x => x.Versions)
                .ThenInclude(x => x.Localizations)
            .Include(x => x.Publications)
            .Include(x => x.Contributors)
            .Include(x => x.Relationships)
            .Include(x => x.Taxonomies)
            .Include(x => x.Review)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<ContentItem?> FindDeletedAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.ContentItems
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted, ct);
    }

    public async Task<ContentItem?> FindPublishedAsync(
        Guid contentTypeId,
        Slug slug,
        CancellationToken ct = default)
    {
        var item = await context.ContentItems
            .AsNoTracking()
            .Include(x => x.Contributors)
            .Include(x => x.Relationships)
            .Include(x => x.Taxonomies)
            .Include(x => x.Review)
            .AsSplitQuery()
            .FirstOrDefaultAsync(
                x => x.ContentTypeId == contentTypeId
                    && x.Slug == slug
                    && x.Status == ContentStatus.Published,
                ct);
        if (item is null)
            return null;

        var published = await context
            .Set<ContentVersion>()
            .AsNoTracking()
            .Include(x => x.Localizations)
            .FirstAsync(x => x.Id == item.PublishedVersionId, ct);
        item.Versions.Add(published);

        return item;
    }

    public async Task<PaginatedResult<ContentListRow>> SearchAsync(
        ContentSearch search,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = Filter(context.ContentItems.AsNoTracking(), search);
        var ordered = search.PublishedOnly
            ? query.OrderByDescending(x => x.PublishedAt)
            : query.OrderByDescending(x => x.UpdatedAt);

        var publishedOnly = search.PublishedOnly;
        var rows = ordered
            .ThenByDescending(x => x.Id)
            .Select(x => new
            {
                Item = x,
                ProductId = x.Review == null
                    ? (Guid?)null
                    : x.Review.ProductId,
                Rating = x.Review == null
                    ? null
                    : x.Review.Rating,
                Texts = x.Versions
                    .Where(v => v.Id == (publishedOnly
                        ? x.PublishedVersionId
                        : x.CurrentVersionId))
                    .SelectMany(v => v.Localizations)
                    .Select(l => new { l.Culture, l.Title, l.Summary })
                    .ToList(),
            });
        var result = await rows.ToPageAsync(
            page,
            pageSize,
            ct);
        var items = result.Items
            .Select(x => new ContentListRow(
                x.Item.Id,
                x.Item.ContentTypeId,
                x.Item.Slug.Value,
                x.Item.Status,
                x.Item.Visibility,
                x.Item.AuthorId,
                x.Item.ThumbnailUrl,
                x.Item.PublishedAt,
                x.Item.UpdatedAt,
                x.ProductId,
                x.Rating,
                x.Texts
                    .Select(t => new ContentTitle(
                        t.Culture.Value,
                        t.Title,
                        t.Summary))
                    .ToList()))
            .ToList();

        return PaginatedResult<ContentListRow>.Create(
            items,
            result.PageNumber,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<bool> IsSlugTakenAsync(
        Guid contentTypeId,
        Slug slug,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        return await context.ContentItems
            .AnyAsync(
                x => x.ContentTypeId == contentTypeId && x.Slug == slug && x.Id != exceptId,
                ct);
    }

    public async Task<IReadOnlyList<Guid>> ListDueIdsAsync(
        DateTime now,
        CancellationToken ct = default)
    {
        return await context.ContentItems
            .Where(x => x.Publications.Any(p =>
                (p.Status == PublicationStatus.Scheduled && p.ScheduledAt <= now)
                || (p.Status == PublicationStatus.Published && p.ExpiresAt <= now)))
            .Select(x => x.Id)
            .ToListAsync(ct);
    }

    /// <summary>
    /// Narrows the query to what the filters ask for
    /// </summary>
    /// <param name="query">Query of content</param>
    /// <param name="search">Filters</param>
    /// <returns>The query</returns>
    private static IQueryable<ContentItem> Filter(
        IQueryable<ContentItem> query,
        ContentSearch search)
    {
        if (search.PublishedOnly)
            query = query.Where(x => x.Status == ContentStatus.Published);

        if (search.Status is not null)
            query = query.Where(x => x.Status == search.Status);

        if (search.ContentTypeId is not null)
            query = query.Where(x => x.ContentTypeId == search.ContentTypeId);

        if (search.Visibilities is not null)
            query = query.Where(x => search.Visibilities.Contains(x.Visibility));

        if (search.AuthorId is not null)
            query = query.Where(x => x.AuthorId == search.AuthorId);

        if (search.ProductId is not null)
            query = query.Where(x => x.Review != null && x.Review.ProductId == search.ProductId);

        if (search.CategoryIds is not null)
            query = query.Where(x => x.Taxonomies.Any(t => search.CategoryIds.Contains(t.TaxonomyId)));

        if (search.TagIds is not null)
            query = query.Where(x => x.Taxonomies.Any(t => search.TagIds.Contains(t.TaxonomyId)));

        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            var pattern = LikePattern.Contains(search.Text);
            var publishedOnly = search.PublishedOnly;
            query = query.Where(x => x.Versions.Any(v =>
                v.Id == (publishedOnly
                    ? x.PublishedVersionId
                    : x.CurrentVersionId)
                && v.Localizations.Any(l => EF.Functions.ILike(
                    l.Title,
                    pattern))));
        }

        return query;
    }
}
