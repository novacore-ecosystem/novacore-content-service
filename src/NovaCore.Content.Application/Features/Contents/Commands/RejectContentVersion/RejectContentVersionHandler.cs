using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.RejectContentVersion;

public sealed class RejectContentVersionHandler(
    IContentWriteService contentWriteService) : ICommandHandler<RejectContentVersionCommand>
{
    public async Task Handle(
        RejectContentVersionCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.RejectVersionAsync(
            request.Id,
            request.VersionId,
            ct);
    }
}
