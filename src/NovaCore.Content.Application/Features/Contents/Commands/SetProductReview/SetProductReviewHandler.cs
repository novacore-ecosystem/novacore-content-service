using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.SetProductReview;

public sealed class SetProductReviewHandler(
    IContentTypeReadService contentTypeReadService,
    IContentReadService contentReadService,
    IContentWriteService contentWriteService) : ICommandHandler<SetProductReviewCommand>
{
    public async Task Handle(
        SetProductReviewCommand request,
        CancellationToken ct = default)
    {
        var item = await contentReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContentItem), request.Id);
        var contentType = await contentTypeReadService.FindAsync(
            item.ContentTypeId,
            ct)
            ?? throw new NotFoundException(nameof(ContentType), item.ContentTypeId);
        if (contentType.Key.Value != SystemContentTypes.ProductReview)
            throw new BadRequestException("Only a product review carries a reviewed product.");

        await contentWriteService.SetReviewAsync(
            request.Id,
            request.Verdict,
            ct);
    }
}
