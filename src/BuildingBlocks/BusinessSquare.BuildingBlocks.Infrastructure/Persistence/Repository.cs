using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Loads and stores one kind of record. Nothing is written until the module's unit of work commits.</summary>
public abstract class Repository<TContext, TEntity>(TContext db)
    where TContext : ModuleDbContext
    where TEntity : AuditedEntity
{
    protected TContext Db { get; } = db;

    public void Add(TEntity entity) => Db.Add(entity);
    public void Remove(TEntity entity) => Db.Remove(entity);
    public void ExpectVersion(TEntity entity, uint version) => Db.ExpectVersion(entity, version);
}
