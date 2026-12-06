using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Risks;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Risks;

public sealed class RiskRepository(AppDbContext context)
    : Repository<Risk>(context), IRiskRepository
{
    public async Task<IReadOnlyList<Risk>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(risk => risk.ProjectId == projectId)
            .OrderBy(risk => risk.Name)
            .ToListAsync(cancellationToken);
    }
}
