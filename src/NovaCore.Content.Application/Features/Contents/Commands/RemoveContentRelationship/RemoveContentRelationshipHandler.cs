using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.RemoveContentRelationship;

public sealed class RemoveContentRelationshipHandler(
    IContentWriteService contentWriteService) : ICommandHandler<RemoveContentRelationshipCommand>
{
    public async Task Handle(
        RemoveContentRelationshipCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.RemoveRelationshipAsync(
            request.Id,
            request.RelationshipId,
            ct);
    }
}
