using Tark.Application.DTOs;
using Tark.Application.UseCases.Issues;

namespace Tark.Application.Interfaces.Queries;

public interface IWorkspaceQueries
{
    Task<IReadOnlyList<WorkspaceDto>> ListAsync(CancellationToken token);
    Task<WorkspaceDto?> FindAsync(Guid id, CancellationToken token);
}

public interface IProjectQueries
{
    Task<IReadOnlyList<ProjectDto>> ListAsync(Guid? workspaceId, CancellationToken token);
    Task<ProjectDto?> FindAsync(Guid id, CancellationToken token);
}

public interface IIssueQueries
{
    Task<WorkspaceWork> GetWorkspaceWorkAsync(Guid workspaceId, CancellationToken token);
    Task<IReadOnlyList<IssueDto>> ListAsync(GetIssuesQuery filter, CancellationToken token);
    Task<IReadOnlyList<IssueListItem>> PageAsync(GetIssuePageQuery page, CancellationToken token);
    Task<IssueDto?> FindAsync(Guid id, CancellationToken token);
}
