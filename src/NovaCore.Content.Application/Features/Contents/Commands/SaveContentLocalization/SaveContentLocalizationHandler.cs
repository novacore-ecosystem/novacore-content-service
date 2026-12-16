using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Common;

namespace NovaCore.Content.Application.Features.Contents.Commands.SaveContentLocalization;

public sealed class SaveContentLocalizationHandler(
    IContentTypeReadService contentTypeReadService,
    IContentReadService contentReadService,
    IContentWriteService contentWriteService) : ICommandHandler<SaveContentLocalizationCommand>
{
    public async Task Handle(
        SaveContentLocalizationCommand request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);
        var contentType = await contentTypeReadService.FindAsync(
            item.ContentTypeId,
            ct)
            ?? throw new NotFoundException(nameof(ContentType), item.ContentTypeId);
        ContentFieldRules.EnsureValid(contentType, request.Text.Fields);

        await contentWriteService.SaveLocalizationAsync(
            request.Id,
            request.VersionId,
            request.Text,
            ct);
    }
}
