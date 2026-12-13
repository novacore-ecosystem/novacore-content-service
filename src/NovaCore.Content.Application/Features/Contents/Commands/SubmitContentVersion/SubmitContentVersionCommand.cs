namespace NovaCore.Content.Application.Features.Contents.Commands.SubmitContentVersion;

public sealed record SubmitContentVersionCommand(
    Guid Id,
    Guid VersionId) : ICommand;
