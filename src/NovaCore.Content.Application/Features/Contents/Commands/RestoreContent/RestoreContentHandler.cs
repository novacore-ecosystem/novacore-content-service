using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.RestoreContent;

public sealed class RestoreContentHandler(
    IContentReadService contentReadService,
    IContentWriteService contentWriteService) : ICommandHandler<RestoreContentCommand>
{
    public async Task Handle(
        RestoreContentCommand request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindDeletedAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);
        var taken = await contentReadService.IsSlugTakenAsync(
            item.ContentTypeId,
            item.Slug,
            item.Id,
            ct);
        if (taken)
            throw new ConflictException($"The slug '{item.Slug}' was taken meanwhile; change it there first.");

        await contentWriteService.RestoreAsync(request.Id, ct);
    }
}
