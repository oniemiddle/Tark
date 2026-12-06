using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Projects;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Projects;

public sealed class ProjectRepository(AppDbContext context)
    : Repository<Project>(context), IProjectRepository
{
    public Task<Project?> GetByIdentifierAsync(
        Guid workspaceId,
        string identifier,
        CancellationToken cancellationToken = default)
    {
        return Set.FirstOrDefaultAsync(
            project => project.WorkspaceId == workspaceId &&
                project.Identifier == identifier,
            cancellationToken);
    }

    public Task<bool> IdentifierExistsAsync(
        Guid workspaceId,
        string identifier,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        return Set.AnyAsync(
            project => project.WorkspaceId == workspaceId &&
                project.Identifier == identifier &&
                (!excludingId.HasValue || project.Id != excludingId.Value),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> ListByWorkspaceAsync(
        Guid workspaceId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(project => project.WorkspaceId == workspaceId)
            .OrderBy(project => project.Name)
            .ToListAsync(cancellationToken);
    }
}
