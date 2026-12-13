using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.ArchiveContent;

public sealed class ArchiveContentHandler(
    IContentWriteService contentWriteService) : ICommandHandler<ArchiveContentCommand>
{
    public async Task Handle(
        ArchiveContentCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.ArchiveAsync(request.Id, ct);
    }
}
