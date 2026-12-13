using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.AddContentRelationship;

public sealed class AddContentRelationshipHandler(
    IContentWriteService contentWriteService) : ICommandHandler<AddContentRelationshipCommand, Guid>
{
    public async Task<Guid> Handle(
        AddContentRelationshipCommand request,
        CancellationToken ct = default)
    {
        return await contentWriteService.AddRelationshipAsync(
            request.Id,
            request.Type,
            request.TargetId,
            ct);
    }
}
