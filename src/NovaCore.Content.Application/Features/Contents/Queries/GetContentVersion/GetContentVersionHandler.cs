using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.GetContentVersion;

public sealed class GetContentVersionHandler(
    IContentReadService contentReadService) : IQueryHandler<GetContentVersionQuery, ContentVersionDto>
{
    public async Task<ContentVersionDto> Handle(
        GetContentVersionQuery request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);
        var version = item.Versions.FirstOrDefault(x => x.Id == request.VersionId)
            ?? throw new NotFoundException(nameof(ContentVersion), request.VersionId);

        return ContentVersionDto.From(version);
    }
}
