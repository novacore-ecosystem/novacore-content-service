using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.UpdateContentField;

public sealed class UpdateContentFieldHandler(
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<UpdateContentFieldCommand>
{
    public async Task Handle(
        UpdateContentFieldCommand request,
        CancellationToken ct = default)
    {
        var change = new ContentFieldChange(
            request.Name,
            request.Description,
            request.IsRequired,
            request.DisplayOrder);
        await contentTypeWriteService.UpdateFieldAsync(
            request.ContentTypeId,
            request.FieldId,
            change,
            ct);
    }
}
