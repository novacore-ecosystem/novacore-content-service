using NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;
using NovaCore.Content.Persistence.Contexts.ContentTypes.Repositories;

namespace NovaCore.Content.Persistence.Contexts.ContentTypes.Write;

public sealed class ContentTypeWriteService(
    IContentTypeRepository repository,
    IUnitOfWork unitOfWork) : IContentTypeWriteService, IPersistenceService
{
    public async Task AddAsync(
        ContentType contentType,
        CancellationToken ct = default)
    {
        await repository.AddAsync(contentType, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RenameAsync(
        Guid id,
        string name,
        string? description,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            contentType => contentType.Rename(name, description),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            contentType => contentType.Activate(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeactivateAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            contentType => contentType.Deactivate(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<Guid> AddFieldAsync(
        Guid id,
        NewContentField field,
        CancellationToken ct = default)
    {
        var fieldId = Guid.Empty;
        await repository.UpdateAsync(
            id,
            IncludeFields,
            contentType => fieldId = contentType.AddField(
                field.Key,
                field.Name,
                field.Description,
                field.FieldType,
                field.IsRequired,
                field.DisplayOrder).Id,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        return fieldId;
    }

    public async Task UpdateFieldAsync(
        Guid id,
        Guid fieldId,
        ContentFieldChange change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeFields,
            contentType => contentType.UpdateField(
                fieldId,
                change.Name,
                change.Description,
                change.IsRequired,
                change.DisplayOrder),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveFieldAsync(
        Guid id,
        Guid fieldId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeFields,
            contentType => contentType.RemoveField(fieldId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Loads the fields with the type
    /// </summary>
    /// <param name="query">Query of types</param>
    /// <returns>The query</returns>
    private static IQueryable<ContentType> IncludeFields(
        IQueryable<ContentType> query)
        => query.Include(x => x.Fields);
}
