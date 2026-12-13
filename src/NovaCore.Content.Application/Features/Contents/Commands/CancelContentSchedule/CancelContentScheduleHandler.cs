using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.CancelContentSchedule;

public sealed class CancelContentScheduleHandler(
    IContentWriteService contentWriteService) : ICommandHandler<CancelContentScheduleCommand>
{
    public async Task Handle(
        CancelContentScheduleCommand request,
        CancellationToken ct = default)
    {
        await contentWriteService.CancelScheduleAsync(request.Id, ct);
    }
}
