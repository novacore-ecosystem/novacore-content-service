using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.RemoveContentField;

public sealed class RemoveContentFieldHandler(
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<RemoveContentFieldCommand>
{
    public async Task Handle(
        RemoveContentFieldCommand request,
        CancellationToken ct = default)
    {
        await contentTypeWriteService.RemoveFieldAsync(
            request.ContentTypeId,
            request.FieldId,
            ct);
    }
}
