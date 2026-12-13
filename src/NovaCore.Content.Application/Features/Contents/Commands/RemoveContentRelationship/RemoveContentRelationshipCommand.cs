namespace NovaCore.Content.Application.Features.Contents.Commands.RemoveContentRelationship;

public sealed record RemoveContentRelationshipCommand(
    Guid Id,
    Guid RelationshipId) : ICommand;
