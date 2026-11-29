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
}
