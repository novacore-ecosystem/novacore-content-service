namespace NovaCore.Content.Application.Features.Contents.Commands.PublishContent;

public sealed record PublishContentCommand(
    Guid Id,
    Guid VersionId,
    DateTime? ExpiresAt) : ICommand;
