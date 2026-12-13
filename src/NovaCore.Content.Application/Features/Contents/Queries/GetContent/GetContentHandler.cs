using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.GetContent;

public sealed class GetContentHandler(
    IContentReadService contentReadService) : IQueryHandler<GetContentQuery, ContentDto>
{
    public async Task<ContentDto> Handle(
        GetContentQuery request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);

        return ContentDto.From(item);
    }
}
