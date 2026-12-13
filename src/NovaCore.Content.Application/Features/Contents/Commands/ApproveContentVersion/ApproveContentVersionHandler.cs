using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.ApproveContentVersion;

public sealed class ApproveContentVersionHandler(
    IContentWriteService contentWriteService) : ICommandHandler<ApproveContentVersionCommand>
{
    public async Task Handle(
        ApproveContentVersionCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.ApproveVersionAsync(
            request.Id,
            request.VersionId,
            ct);
    }
}
