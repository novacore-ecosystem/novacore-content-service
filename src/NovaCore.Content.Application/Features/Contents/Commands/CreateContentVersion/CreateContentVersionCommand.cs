namespace NovaCore.Content.Application.Features.Contents.Commands.CreateContentVersion;

public sealed record CreateContentVersionCommand(
    Guid Id,
    Guid? SourceVersionId) : ICommand<Guid>;
