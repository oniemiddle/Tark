using Microsoft.EntityFrameworkCore;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Queries;

public sealed class WorkspaceQueries(AppDbContext db) : IWorkspaceQueries
{
    private static readonly System.Linq.Expressions.Expression<Func<Tark.Domain.Entities.Workspaces.Workspace, WorkspaceDto>>
        Row = w => new WorkspaceDto(w.Id, w.Name, w.Slug, w.Logo, w.Timezone, w.CreatedAt, w.UpdatedAt);

    public async Task<IReadOnlyList<WorkspaceDto>> ListAsync(CancellationToken token) =>
        await db.Workspaces.AsNoTracking().OrderBy(w => w.Name).ThenBy(w => w.Id)
            .Select(Row)
            .ToListAsync(token);

    public Task<WorkspaceDto?> FindAsync(Guid id, CancellationToken token) =>
        db.Workspaces.AsNoTracking().Where(w => w.Id == id)
            .Select(Row)
            .SingleOrDefaultAsync(token);
}

public sealed class ProjectQueries(AppDbContext db) : IProjectQueries
{
    private static readonly System.Linq.Expressions.Expression<Func<Tark.Domain.Entities.Projects.Project, ProjectDto>>
        ProjectRow = p => new ProjectDto(p.Id, p.WorkspaceId, p.Name, p.Description, p.Identifier,
            p.Emoji, p.CoverImage, p.EstimateId, p.DefaultStateId, p.Timezone, p.ArchivedAt != null,
            p.ArchivedAt, p.IsTimeTrackingEnabled, p.IsIssueTypeEnabled, p.CreatedAt, p.UpdatedAt);

    public async Task<IReadOnlyList<ProjectDto>> ListAsync(Guid? workspaceId, CancellationToken token) =>
        await db.Projects.AsNoTracking().Where(p => !workspaceId.HasValue || p.WorkspaceId == workspaceId)
            .OrderBy(p => p.Name).ThenBy(p => p.Id).Select(ProjectRow).ToListAsync(token);

    public Task<ProjectDto?> FindAsync(Guid id, CancellationToken token) =>
        db.Projects.AsNoTracking().Where(p => p.Id == id).Select(ProjectRow).SingleOrDefaultAsync(token);
}

public sealed class IssueQueries(AppDbContext db) : IIssueQueries
{
    public async Task<WorkspaceWork> GetWorkspaceWorkAsync(Guid workspaceId, CancellationToken token)
    {
        var projects = db.Projects.Where(p => p.WorkspaceId == workspaceId && p.ArchivedAt == null)
            .Select(p => p.Id);
        var items = await db.Issues
            .Where(i => projects.Contains(i.ProjectId) && i.ArchivedAt == null)
            .Select(i => new WorkItemSummary(i.Id, i.ProjectId, i.SequenceId, i.Name,
                i.StateId, i.ParentId, i.Priority, i.TargetDate, i.CompletedAt != null, i.IsDraft,
                i.UpdatedAt ?? i.CreatedAt))
            .ToListAsync(token);
        var states = await db.States
            .Where(s => projects.Contains(s.ProjectId))
            .OrderBy(s => s.Sequence)
            .Select(s => new WorkflowState(s.Id, s.ProjectId, s.Name, s.Color, s.Group, s.Sequence))
            .ToListAsync(token);
        return new(items, states);
    }

    private static readonly System.Linq.Expressions.Expression<Func<Issue, IssueDto>> Row =
        i => new IssueDto(i.Id, i.ProjectId, i.ParentId, i.StateId, i.TypeId, i.Name,
            i.DescriptionJson, i.DescriptionHtml, i.DescriptionStripped, i.Priority, i.StartDate,
            i.TargetDate, i.SequenceId, i.Point, i.EstimatePointId, i.SortOrder, i.CompletedAt != null,
            i.CompletedAt, i.ArchivedAt != null, i.ArchivedAt, i.IsDraft, i.ExternalSource,
            i.ExternalId, i.CreatedAt, i.UpdatedAt);

    private IQueryable<Issue> Filter(GetIssuesQuery query)
    {
        var rows = db.Issues.AsNoTracking().Where(i => i.ProjectId == query.ProjectId);
        if (!query.IncludeArchived)
            rows = rows.Where(i => i.ArchivedAt == null);
        if (query.ParentId.HasValue)
            rows = rows.Where(i => i.ParentId == query.ParentId);
        if (query.CycleId.HasValue)
            rows = rows.Where(i => db.CycleIssues.Any(l => l.IssueId == i.Id && l.CycleId == query.CycleId));
        if (query.ModuleId.HasValue)
            rows = rows.Where(i => db.ModuleIssues.Any(l => l.IssueId == i.Id && l.ModuleId == query.ModuleId));
        return rows.OrderBy(i => i.SortOrder).ThenBy(i => i.SequenceId);
    }

    public Task<IssueDto?> FindAsync(Guid id, CancellationToken token) =>
        db.Issues.AsNoTracking().Where(i => i.Id == id).Select(Row).SingleOrDefaultAsync(token);

    public async Task<IReadOnlyList<IssueDto>> ListAsync(GetIssuesQuery filter, CancellationToken token) =>
        await Filter(filter).Select(Row).ToListAsync(token);

    public async Task<IReadOnlyList<IssueListItem>> PageAsync(GetIssuePageQuery page, CancellationToken token) =>
        await Filter(page.Filter).Skip(page.Offset).Take(page.Limit)
            .Select(i => new IssueListItem(i.Id, i.ProjectId, i.SequenceId, i.Name, i.StateId,
                i.ParentId, i.Priority, i.TargetDate, i.CompletedAt != null, i.ArchivedAt != null))
            .ToListAsync(token);
}
