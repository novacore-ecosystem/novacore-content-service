using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.ScheduleContent;

public sealed class ScheduleContentHandler(
    IContentWriteService contentWriteService) : ICommandHandler<ScheduleContentCommand>
{
    public async Task Handle(
        ScheduleContentCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.ScheduleAsync(
            request.Id,
            request.VersionId,
            request.ScheduledAt,
            request.ExpiresAt,
            ct);
    }
}
