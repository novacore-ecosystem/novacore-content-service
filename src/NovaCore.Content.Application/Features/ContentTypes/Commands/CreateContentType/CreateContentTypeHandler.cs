using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

namespace NovaCore.Content.Application.Features.ContentTypes.Commands.CreateContentType;

public sealed class CreateContentTypeHandler(
    IContentTypeReadService contentTypeReadService,
    IContentTypeWriteService contentTypeWriteService) : ICommandHandler<CreateContentTypeCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateContentTypeCommand request,
        CancellationToken ct = default)
    {
        var key = ContentKey.Create(request.Key);
        var existing = await contentTypeReadService.FindByKeyAsync(key, ct);
        if (existing is not null)
            throw new ConflictException($"The content type '{key}' already exists.");

        var contentType = ContentType.Create(
            key,
            request.Name,
            request.Description);
        await contentTypeWriteService.AddAsync(contentType, ct);

        return contentType.Id;
    }
}
