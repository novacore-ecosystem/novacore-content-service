using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.UpdateContentDetails;

public sealed class UpdateContentDetailsHandler(
    IContentReadService contentReadService,
    IContentWriteService contentWriteService) : ICommandHandler<UpdateContentDetailsCommand>
{
    public async Task Handle(
        UpdateContentDetailsCommand request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);

        var slug = Domain.ValueObjects.Slug.Create(request.Slug);
        var taken = await contentReadService.IsSlugTakenAsync(
            item.ContentTypeId,
            slug,
            request.Id,
            ct);
        if (taken)
            throw new ConflictException($"The slug '{slug}' is already used.");

        var details = new ContentDetails(
            slug,
            request.Visibility,
            request.AuthorId,
            request.ThumbnailUrl);
        await contentWriteService.UpdateDetailsAsync(
            request.Id,
            details,
            ct);
    }
}
