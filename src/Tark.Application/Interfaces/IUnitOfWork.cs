namespace Tark.Application.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken token = default);

    Task<IUnitOfWorkTransaction> BeginTransactionAsync(
        CancellationToken token = default);
}

/// <summary>
/// An explicit database transaction. Disposing without committing rolls the
/// transaction back.
/// </summary>
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken token = default);

    Task RollbackAsync(CancellationToken token = default);
}
