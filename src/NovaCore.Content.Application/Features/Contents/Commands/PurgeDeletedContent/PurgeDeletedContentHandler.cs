using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.PurgeDeletedContent;

public sealed class PurgeDeletedContentHandler(
    IContentWriteService contentWriteService) : ICommandHandler<PurgeDeletedContentCommand, int>
{
    public async Task<int> Handle(
        PurgeDeletedContentCommand request,
        CancellationToken ct = default)
    {
        return await contentWriteService.PurgeDeletedAsync(
            request.DeletedBefore,
            request.BatchSize,
            ct);
    }
}
