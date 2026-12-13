using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.DeactivateContentType;

public sealed class DeactivateContentTypeHandler(
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<DeactivateContentTypeCommand>
{
    public async Task Handle(
        DeactivateContentTypeCommand request,
        CancellationToken ct = default)
    {
        await contentTypeWriteService.DeactivateAsync(request.Id, ct);
    }
}
