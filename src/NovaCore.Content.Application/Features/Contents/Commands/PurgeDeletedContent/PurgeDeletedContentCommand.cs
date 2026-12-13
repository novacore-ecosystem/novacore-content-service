namespace NovaCore.Content.Application.Features.Contents.Commands.PurgeDeletedContent;

public sealed record PurgeDeletedContentCommand(
    DateTime DeletedBefore,
    int BatchSize) : ICommand<int>;
