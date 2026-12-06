using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Workflow;

public sealed class IssueTypeRepository(AppDbContext context)
    : Repository<IssueType>(context), IIssueTypeRepository
{
    public async Task<IReadOnlyList<IssueType>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(type => type.ProjectId == projectId)
            .OrderBy(type => type.Name)
            .ToListAsync(cancellationToken);
    }
}
