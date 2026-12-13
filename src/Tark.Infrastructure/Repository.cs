using System.Linq.Expressions;

using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure;

public class Repository<TEntity>(AppDbContext context)
    : IRepository<TEntity>
    where TEntity : Entity
{
    protected AppDbContext Context { get; } = context;

    protected DbSet<TEntity> Set => Context.Set<TEntity>();

    public async Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await Set.FirstOrDefaultAsync(
            entity => entity.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Set.ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Set.FirstOrDefaultAsync(
            predicate,
            cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Set.Where(predicate).ToListAsync(
            cancellationToken);
    }

    public async Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await Set.CountAsync(predicate, cancellationToken);
    }

    public async Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default)
    {
        await Set.AddRangeAsync(entities, cancellationToken);
    }

    public Task UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        if (Context.Entry(entity).State == EntityState.Detached)
            Set.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        Set.Remove(entity);
        return Task.CompletedTask;
    }
}
