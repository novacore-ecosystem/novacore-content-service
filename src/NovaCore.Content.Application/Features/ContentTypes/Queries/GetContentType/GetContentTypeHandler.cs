using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Features.ContentTypes.DTOs;

namespace NovaCore.Content.Application.Features.ContentTypes.Queries.GetContentType;

public sealed class GetContentTypeHandler(
    IContentTypeReadService contentTypeReadService) : IQueryHandler<GetContentTypeQuery, ContentTypeDto>
{
    public async Task<ContentTypeDto> Handle(
        GetContentTypeQuery request,
        CancellationToken ct = default)
    {
        var contentType = await contentTypeReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentType), request.Id);

        return ContentTypeDto.From(contentType);
    }
}
