namespace NovaCore.Content.Application.Features.Contents.Commands.RejectContentVersion;

public sealed record RejectContentVersionCommand(
    Guid Id,
    Guid VersionId) : ICommand;
