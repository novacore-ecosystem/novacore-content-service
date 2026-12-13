namespace NovaCore.Content.Application.Features.Contents.Commands.AddContentRelationship;

public sealed record AddContentRelationshipCommand(
    Guid Id,
    RelationshipType Type,
    Guid TargetId) : ICommand<Guid>;
