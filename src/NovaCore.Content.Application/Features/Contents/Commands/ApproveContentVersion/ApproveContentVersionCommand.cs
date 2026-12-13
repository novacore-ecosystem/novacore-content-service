namespace NovaCore.Content.Application.Features.Contents.Commands.ApproveContentVersion;

public sealed record ApproveContentVersionCommand(
    Guid Id,
    Guid VersionId) : ICommand;
