using Microsoft.EntityFrameworkCore;
using Tark.Application.UseCases.Projects;
using Tark.Domain;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories.Projects;

public sealed class ProjectCascadeDeleter(AppDbContext db, TimeProvider time) : IProjectCascadeDeleter
{
    public async Task DeleteAsync(Guid projectId, CancellationToken token)
    {
        if (db.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Project deletion requires an active transaction.");

        var now = time.GetUtcNow();
        Task Mark<T>(IQueryable<T> rows) where T : Entity =>
            rows.ExecuteUpdateAsync(set => set.SetProperty(e => e.DeletedAt, now)
                .SetProperty(e => e.UpdatedAt, now), token);

        // These are live subqueries. Update dependent rows before their parents disappear from the filters.
        var issues = db.Issues.Where(x => x.ProjectId == projectId);
        var ids = issues.Select(x => x.Id);
        var modules = db.Modules.Where(x => x.ProjectId == projectId);
        var cycles = db.Cycles.Where(x => x.ProjectId == projectId);
        var estimates = db.Estimates.Where(x => x.ProjectId == projectId);

        await Mark(db.IssueLabels.Where(x => ids.Contains(x.IssueId)));
        await Mark(db.IssueBlockers.Where(x => ids.Contains(x.BlockId) || ids.Contains(x.BlockedById)));
        await Mark(db.IssueRelations.Where(x => ids.Contains(x.IssueId) || ids.Contains(x.RelatedIssueId)));
        await Mark(db.IssueLinks.Where(x => ids.Contains(x.IssueId)));
        await Mark(db.IssueSequences.Where(x => x.ProjectId == projectId));
        await Mark(db.CycleIssues.Where(x => ids.Contains(x.IssueId) || cycles.Any(c => c.Id == x.CycleId)));
        await Mark(db.ModuleIssues.Where(x => ids.Contains(x.IssueId) || modules.Any(m => m.Id == x.ModuleId)));
        await Mark(db.ModuleLinks.Where(x => modules.Any(m => m.Id == x.ModuleId)));
        await Mark(db.EstimatePoints.Where(x => estimates.Any(e => e.Id == x.EstimateId)));
        await Mark(issues);
        await Mark(cycles);
        await Mark(modules);
        await Mark(estimates);
        await Mark(db.States.Where(x => x.ProjectId == projectId));
        await Mark(db.IssueTypes.Where(x => x.ProjectId == projectId));
        await Mark(db.Labels.Where(x => x.ProjectId == projectId));
        await Mark(db.Projects.Where(x => x.Id == projectId));
    }
}
