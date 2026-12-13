using NovaCore.Content.Application.Abstractions.Persistence.Contents;

namespace NovaCore.Content.Application.Features.Contents.Commands.CreateContentVersion;

public sealed class CreateContentVersionHandler(
    IContentWriteService contentWriteService,
    ICurrentUserService currentUser) : ICommandHandler<CreateContentVersionCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateContentVersionCommand request,
        CancellationToken ct = default)
    {
        var userId = currentUser.GetUserId()
            ?? throw new UnauthorizedException("Sign in to write content.");

        return await contentWriteService.CreateVersionAsync(
            request.Id,
            request.SourceVersionId,
            userId,
            ct);
    }
}
