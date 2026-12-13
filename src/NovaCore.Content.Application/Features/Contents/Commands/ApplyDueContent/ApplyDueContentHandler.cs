using NovaCore.BuildingBlock.Contract.Content.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.ApplyDueContent;

public sealed class ApplyDueContentHandler(
    IContentWriteService contentWriteService,
    IEventOutbox eventOutbox) : ICommandHandler<ApplyDueContentCommand>
{
    public async Task Handle(
        ApplyDueContentCommand request,
        CancellationToken ct = default)
    {
        var released = await contentWriteService.ApplyDueAsync(request.Id, ct);
        if (released?.PublishedVersionId is null)
            return;

        var integrationEvent = new ContentPublishedIntegrationEvent(
            released.Id,
            released.PublishedVersionId.Value,
            released.Slug.Value,
            released.PublishedAt!.Value);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }
}
