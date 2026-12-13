using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Services.Issues;

public sealed class IssueWorkflowService(IStateRepository states, TimeProvider time)
{
    public async Task<State?> ResolveAsync(Guid projectId, Guid? stateId, CancellationToken token)
    {
        if (!stateId.HasValue) return null;
        var state = await states.GetByIdAsync(stateId.Value, token);
        if (state is null || state.ProjectId != projectId)
            throw new ArgumentException("State must belong to the project.", nameof(stateId));
        return state;
    }

    public void Apply(Issue issue, State? state)
    {
        if (state is not null && state.ProjectId != issue.ProjectId)
            throw new ArgumentException("State must belong to the issue project.", nameof(state));
        issue.ChangeState(state?.Id, state?.Group, time.GetUtcNow());
    }

    public async Task SetCompletionAsync(Issue issue, bool completed, CancellationToken token)
    {
        var options = await states.ListByProjectAsync(issue.ProjectId, token);
        var target = completed
            ? options.FirstOrDefault(x => x.Group == StateGroup.Completed)
            : options.FirstOrDefault(x => x.Group == StateGroup.Unstarted)
                ?? options.FirstOrDefault(x => x.Group == StateGroup.Backlog);
        Apply(issue, target ?? throw new InvalidOperationException(completed
            ? "The project has no completed state."
            : "The project has no unstarted or backlog state."));
    }
}
