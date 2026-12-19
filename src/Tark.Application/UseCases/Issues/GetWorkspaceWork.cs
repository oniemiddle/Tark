using Mediator;

using Tark.Application.Interfaces.Queries;
using Tark.Domain.Enums;

namespace Tark.Application.UseCases.Issues;

public sealed record WorkItemSummary(
    Guid Id, Guid ProjectId, int SequenceId, string Name,
    Guid? StateId, Guid? ParentId, IssuePriority Priority, DateOnly? TargetDate,
    bool IsCompleted, bool IsDraft, DateTimeOffset LastChanged, bool IsArchived = false);

public sealed record WorkflowState(
    Guid Id, Guid ProjectId, string Name, string Color, StateGroup Group, double Sequence);

public sealed record WorkspaceWork(
    IReadOnlyList<WorkItemSummary> Items, IReadOnlyList<WorkflowState> States);

public sealed record GetWorkspaceWorkQuery(Guid WorkspaceId) : IRequest<WorkspaceWork>;

public sealed class GetWorkspaceWorkHandler(IIssueQueries queries)
    : IRequestHandler<GetWorkspaceWorkQuery, WorkspaceWork>
{
    public async ValueTask<WorkspaceWork> Handle(GetWorkspaceWorkQuery query, CancellationToken token) =>
        await queries.GetWorkspaceWorkAsync(query.WorkspaceId, token);
}
