using NovaCore.BuildingBlock.Contract.Content.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.DeleteContent;

public sealed class DeleteContentHandler(
    IContentWriteService contentWriteService,
    IEventOutbox eventOutbox) : ICommandHandler<DeleteContentCommand>
{
    public async Task Handle(
        DeleteContentCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.DeleteAsync(request.Id, ct);

        var integrationEvent = new ContentDeletedIntegrationEvent(request.Id);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }
}
