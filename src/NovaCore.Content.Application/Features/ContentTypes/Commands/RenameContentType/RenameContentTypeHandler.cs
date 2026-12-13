using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.RenameContentType;

public sealed class RenameContentTypeHandler(
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<RenameContentTypeCommand>
{
    public async Task Handle(
        RenameContentTypeCommand request,
        CancellationToken ct = default)
    {
        await contentTypeWriteService.RenameAsync(
            request.Id,
            request.Name,
            request.Description,
            ct);
    }
}
