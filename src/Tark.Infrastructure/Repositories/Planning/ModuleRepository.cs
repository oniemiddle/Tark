using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;
using Tark.Infrastructure.Data;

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

    public async Task<IReadOnlyList<Module>> ListByIssueAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        return await Context.ModuleIssues
            .Where(link => link.IssueId == issueId)
            .Join(Set, link => link.ModuleId, module => module.Id, (_, module) => module)
            .OrderBy(module => module.SortOrder)
            .ThenBy(module => module.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AddIssueAsync(
        Guid moduleId,
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var exists = await Context.ModuleIssues.AnyAsync(
            link => link.ModuleId == moduleId && link.IssueId == issueId,
            cancellationToken);
        if (exists)
            return false;

        await Context.ModuleIssues.AddAsync(
            new ModuleIssue(moduleId, issueId),
            cancellationToken);
        return true;
    }

    public async Task<bool> RemoveIssueAsync(
        Guid moduleId,
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var link = await Context.ModuleIssues.FirstOrDefaultAsync(
            item => item.ModuleId == moduleId && item.IssueId == issueId,
            cancellationToken);
        if (link is null)
            return false;

        Context.ModuleIssues.Remove(link);
        return true;
    }

    public async Task RemoveAllIssuesAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.ModuleIssues
            .Where(link => link.ModuleId == moduleId)
            .ToListAsync(cancellationToken);
        Context.ModuleIssues.RemoveRange(links);
    }

    public async Task RemoveIssuesAsync(
        IReadOnlyCollection<Guid> moduleIds,
        CancellationToken cancellationToken = default)
    {
        var ids = moduleIds.ToArray();
        var links = await Context.ModuleIssues
            .Where(link => ids.Contains(link.ModuleId))
            .ToListAsync(cancellationToken);
        Context.ModuleIssues.RemoveRange(links);
    }

    public async Task RemoveIssueLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.ModuleIssues
            .Where(link => link.IssueId == issueId)
            .ToListAsync(cancellationToken);
        Context.ModuleIssues.RemoveRange(links);
    }

    public async Task<IReadOnlyList<ModuleLink>> ListLinksAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.ModuleLinks
            .Where(link => link.ModuleId == moduleId)
            .ToListAsync(cancellationToken);

        // SQLite cannot order by DateTimeOffset.
        return links
            .OrderBy(link => link.CreatedAt)
            .ToArray();
    }

    public async Task<ModuleLink> AddLinkAsync(
        Guid moduleId,
        string title,
        string url,
        CancellationToken cancellationToken = default)
    {
        var link = new ModuleLink(moduleId, title, url);
        await Context.ModuleLinks.AddAsync(link, cancellationToken);
        return link;
    }

    public async Task<bool> RemoveLinkAsync(
        Guid moduleLinkId,
        CancellationToken cancellationToken = default)
    {
        var link = await Context.ModuleLinks.FirstOrDefaultAsync(
            item => item.Id == moduleLinkId,
            cancellationToken);
        if (link is null)
            return false;

        Context.ModuleLinks.Remove(link);
        return true;
    }

    public async Task RemoveAllLinksAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.ModuleLinks
            .Where(link => link.ModuleId == moduleId)
            .ToListAsync(cancellationToken);
        Context.ModuleLinks.RemoveRange(links);
    }

    public async Task RemoveLinksAsync(
        IReadOnlyCollection<Guid> moduleIds,
        CancellationToken cancellationToken = default)
    {
        var ids = moduleIds.ToArray();
        var links = await Context.ModuleLinks
            .Where(link => ids.Contains(link.ModuleId))
            .ToListAsync(cancellationToken);
        Context.ModuleLinks.RemoveRange(links);
    }
}
