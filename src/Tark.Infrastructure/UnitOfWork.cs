using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using Tark.Application.Interfaces;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc cref="Microsoft.EntityFrameworkCore.DbContext.SaveChangesAsync(CancellationToken)"/>
    public async Task<int> SaveChangesAsync(CancellationToken token = default)
    {
        return await context.SaveChangesAsync(token);
    }

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(
        CancellationToken token = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(token);
        return new UnitOfWorkTransaction(transaction);
    }

    private sealed class UnitOfWorkTransaction(
        IDbContextTransaction transaction) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken token = default)
        {
            return transaction.CommitAsync(token);
        }

        public Task RollbackAsync(CancellationToken token = default)
        {
            return transaction.RollbackAsync(token);
        }

        // Disposing an uncommitted transaction rolls it back.
        public ValueTask DisposeAsync()
        {
            return transaction.DisposeAsync();
        }
    }
}
