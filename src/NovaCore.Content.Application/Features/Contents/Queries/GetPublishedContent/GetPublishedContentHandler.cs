using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Common;
using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.GetPublishedContent;

public sealed class GetPublishedContentHandler(
    IContentTypeReadService contentTypeReadService,
    IContentReadService contentReadService,
    ICurrentUserService currentUser) : IQueryHandler<GetPublishedContentQuery, PublishedContentDto>
{
    public async Task<PublishedContentDto> Handle(
        GetPublishedContentQuery request,
        CancellationToken ct = default)
    {
        var key = ContentKey.Create(request.TypeKey);
        var contentType = await contentTypeReadService.FindByKeyAsync(key, ct)
            ?? throw new NotFoundException(nameof(ContentType), request.TypeKey);

        var slug = Domain.ValueObjects.Slug.Create(request.Slug);
        var item = await contentReadService.FindPublishedAsync(
            contentType.Id,
            slug,
            ct);
        var readable = ContentAccess.ReadableBy(currentUser);
        if (item is null || !readable.Contains(item.Visibility))
            throw new NotFoundException(nameof(ContentItem), request.Slug);

        var version = item.Versions.Single();
        var text = ContentLanguages.Pick(
            version.Localizations,
            x => x.Culture.Value,
            request.Culture)
            ?? throw new NotFoundException(nameof(ContentItem), request.Slug);

        return PublishedContentDto.From(
            item,
            contentType.Key.Value,
            text);
    }
}
