using NovaCore.BuildingBlock.Contract.Content.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.PublishContent;

public sealed class PublishContentHandler(
    IContentWriteService contentWriteService,
    IEventOutbox eventOutbox) : ICommandHandler<PublishContentCommand>
{
    public async Task Handle(
        PublishContentCommand request,
        CancellationToken ct = default)
    {
        var item = await contentWriteService.PublishAsync(
            request.Id,
            request.VersionId,
            request.ExpiresAt,
            ct);

        var integrationEvent = new ContentPublishedIntegrationEvent(
            item.Id,
            request.VersionId,
            item.Slug.Value,
            item.PublishedAt!.Value);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }
}
