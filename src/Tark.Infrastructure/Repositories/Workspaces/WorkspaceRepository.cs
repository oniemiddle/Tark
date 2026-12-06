using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workspaces;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Workspaces;

public sealed class WorkspaceRepository(AppDbContext context)
    : Repository<Workspace>(context), IWorkspaceRepository
{
    public Task<Workspace?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return Set.FirstOrDefaultAsync(
            workspace => workspace.Slug == slug,
            cancellationToken);
    }

    public Task<bool> SlugExistsAsync(
        string slug,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        return Set.AnyAsync(
            workspace => workspace.Slug == slug &&
                (!excludingId.HasValue || workspace.Id != excludingId.Value),
            cancellationToken);
    }
}
