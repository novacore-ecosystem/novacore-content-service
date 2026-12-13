using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;
using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts;

public abstract class ContentBaseRepository<TEntity>(ContentDbContext context)
    : EntityGenericRepository<ContentDbContext, TEntity, Guid>(context)
    where TEntity : class, IEntity<Guid>
{
}
