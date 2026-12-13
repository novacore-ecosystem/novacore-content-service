using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Persistence.Contexts.Taxonomies.Repositories;

namespace NovaCore.Content.Persistence.Contexts.Taxonomies.Write;

public sealed class TaxonomyWriteService(
    ITaxonomyRepository repository,
    IUnitOfWork unitOfWork) : ITaxonomyWriteService, IPersistenceService
{
    public async Task AddAsync(
        Taxonomy taxonomy,
        CancellationToken ct = default)
    {
        await repository.AddAsync(taxonomy, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateDefinitionAsync(
        Guid id,
        TaxonomyChange change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            taxonomy =>
            {
                taxonomy.Update(
                    change.Slug,
                    change.Name,
                    change.Description,
                    change.SortOrder);
                taxonomy.MoveUnder(change.ParentId);
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            taxonomy => taxonomy.Activate(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeactivateAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            taxonomy => taxonomy.Deactivate(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.DeleteByIdAsync(id, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
