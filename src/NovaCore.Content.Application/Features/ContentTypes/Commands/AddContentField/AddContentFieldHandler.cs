using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.AddContentField;

public sealed class AddContentFieldHandler(
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<AddContentFieldCommand, Guid>
{
    public async Task<Guid> Handle(
        AddContentFieldCommand request,
        CancellationToken ct = default)
    {
        var field = new NewContentField(
            ContentKey.Create(request.Key),
            request.FieldType,
            request.Name,
            request.Description,
            request.IsRequired,
            request.DisplayOrder);

        return await contentTypeWriteService.AddFieldAsync(
            request.ContentTypeId,
            field,
            ct);
    }
}
