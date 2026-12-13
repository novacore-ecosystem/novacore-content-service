using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Features.ContentTypes.DTOs;

namespace NovaCore.Content.Application.Features.ContentTypes.Queries.ListContentTypes;

public sealed class ListContentTypesHandler(
    IContentTypeReadService contentTypeReadService) : IQueryHandler<ListContentTypesQuery, IReadOnlyList<ContentTypeDto>>
{
    public async Task<IReadOnlyList<ContentTypeDto>> Handle(
        ListContentTypesQuery request,
        CancellationToken ct = default)
    {
        var contentTypes = await contentTypeReadService.ListAsync(ct);
        var items = contentTypes
            .Select(ContentTypeDto.From)
            .ToList();

        return items;
    }
}
