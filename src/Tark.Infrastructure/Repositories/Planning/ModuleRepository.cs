using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Planning;

public sealed class ModuleRepository(AppDbContext context)
    : Repository<Module>(context), IModuleRepository
{
    public async Task<IReadOnlyList<Module>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(module => module.ProjectId == projectId)
            .OrderBy(module => module.SortOrder)
            .ThenBy(module => module.Name)
            .ToListAsync(cancellationToken);
    }
}
