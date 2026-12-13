using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.UnpublishContent;

public sealed class UnpublishContentHandler(
    IContentWriteService contentWriteService) : ICommandHandler<UnpublishContentCommand>
{
    public async Task Handle(
        UnpublishContentCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.UnpublishAsync(request.Id, ct);
    }
}
