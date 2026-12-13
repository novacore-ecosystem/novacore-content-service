using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Content.Persistence.Engine.UnitOfWork;

public sealed class ContentUnitOfWork(ContentDbContext context)
    : PostgreSqlUnitOfWork<ContentDbContext>(context), IUnitOfWork
{
}
