using NovaCore.BuildingBlock.Contract.Content.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Common;

namespace NovaCore.Content.Application.Features.Contents.Commands.CreateContent;

public sealed class CreateContentHandler(
    IContentTypeReadService contentTypeReadService,
    ITaxonomyReadService taxonomyReadService,
    IContentReadService contentReadService,
    IContentWriteService contentWriteService,
    ICurrentUserService currentUser,
    IEventOutbox eventOutbox) : ICommandHandler<CreateContentCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateContentCommand request,
        CancellationToken ct = default)
    {
        var userId = currentUser.GetUserId()
            ?? throw new UnauthorizedException("Sign in to write content.");

        var key = ContentKey.Create(request.TypeKey);
        var contentType = await contentTypeReadService.FindByKeyAsync(key, ct)
            ?? throw new NotFoundException(nameof(ContentType), request.TypeKey);
        if (contentType.Status != ContentTypeStatus.Active)
            throw new BadRequestException($"The content type '{key}' is not active.");

        var isProductReview = contentType.Key.Value == SystemContentTypes.ProductReview;
        if (isProductReview != request.Review is not null)
            throw new BadRequestException("Product reviews, and only they, carry a reviewed product.");

        var slug = Domain.ValueObjects.Slug.Create(request.Slug);
        var taken = await contentReadService.IsSlugTakenAsync(
            contentType.Id,
            slug,
            exceptId: null,
            ct);
        if (taken)
            throw new ConflictException($"The slug '{slug}' is already used.");

        Guid[] taxonomyIds = request.TaxonomyIds ?? [];
        var terms = await taxonomyReadService.ListByIdsAsync(taxonomyIds, ct);
        ContentTermRules.EnsureUsable(
            taxonomyIds,
            terms,
            new HashSet<Guid>());
        ContentFieldRules.EnsureValid(contentType, request.Text.Fields);

        var item = ContentItem.Create(
            contentType.Id,
            slug,
            userId,
            request.Visibility,
            request.Text);
        item.UpdateDetails(
            slug,
            request.Visibility,
            userId,
            request.ThumbnailUrl);
        item.SetTaxonomies(taxonomyIds);
        if (request.Review is not null)
            item.SetReview(
                request.Review.ProductId,
                request.Review.Rating,
                request.Review.Pros,
                request.Review.Cons);

        await contentWriteService.AddAsync(item, ct);

        var integrationEvent = new ContentCreatedIntegrationEvent(
            item.Id,
            item.ContentTypeId,
            slug.Value,
            userId);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        return item.Id;
    }
}
