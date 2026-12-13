using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.SubmitContentVersion;

public sealed class SubmitContentVersionHandler(
    IContentWriteService contentWriteService) : ICommandHandler<SubmitContentVersionCommand>
{
    public async Task Handle(
        SubmitContentVersionCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.SubmitVersionAsync(
            request.Id,
            request.VersionId,
            ct);
    }
}
