using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Common;
using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.SearchContents;

public sealed class SearchContentsHandler(
    IContentTypeReadService contentTypeReadService,
    ITaxonomyReadService taxonomyReadService,
    IContentReadService contentReadService,
    ICurrentUserService currentUser) : IQueryHandler<SearchContentsQuery, PaginatedResult<ContentListItemDto>>
{
    public async Task<PaginatedResult<ContentListItemDto>> Handle(
        SearchContentsQuery request,
        CancellationToken ct = default)
    {
        Guid? contentTypeId = null;
        if (!string.IsNullOrWhiteSpace(request.TypeKey))
        {
            var key = ContentKey.Create(request.TypeKey);
            var contentType = await contentTypeReadService.FindByKeyAsync(
                key,
                ct)
                ?? throw new NotFoundException(nameof(ContentType), request.TypeKey);
            contentTypeId = contentType.Id;
        }

        IReadOnlyList<Guid>? categoryIds = null;
        if (request.CategoryId is not null)
        {
            var categories = await taxonomyReadService.ListAsync(
                TaxonomyKind.Category,
                ct);
            categoryIds = CategoryTree.SelfAndBelow(
                categories,
                request.CategoryId.Value);
        }

        var visibilities = request.PublishedOnly
            ? ContentAccess.ReadableBy(currentUser)
            : null;

        var search = new ContentSearch(
            contentTypeId,
            request.Status,
            request.Text,
            categoryIds,
            request.TagIds is { Length: > 0 }
                ? request.TagIds
                : null,
            request.AuthorId,
            request.ProductId,
            visibilities,
            request.PublishedOnly);
        var page = await contentReadService.SearchAsync(
            search,
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(x => ContentListItemDto.From(x, request.Culture))
            .ToList();

        return PaginatedResult<ContentListItemDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
