using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentContributors;

public sealed class SetContentContributorsHandler(
    IContentWriteService contentWriteService) : ICommandHandler<SetContentContributorsCommand>
{
    public async Task Handle(
        SetContentContributorsCommand request,
        CancellationToken ct = default)
    {
        var contributors = request.Contributors
            .Select(x => (x.UserId, x.Role))
            .ToList();
        await contentWriteService.SetContributorsAsync(
            request.Id,
            contributors,
            ct);
    }
}
