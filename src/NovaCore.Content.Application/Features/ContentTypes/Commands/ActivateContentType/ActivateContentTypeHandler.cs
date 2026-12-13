using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.ActivateContentType;

public sealed class ActivateContentTypeHandler(
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<ActivateContentTypeCommand>
{
    public async Task Handle(
        ActivateContentTypeCommand request,
        CancellationToken ct = default)
    {
        await contentTypeWriteService.ActivateAsync(request.Id, ct);
    }
}
