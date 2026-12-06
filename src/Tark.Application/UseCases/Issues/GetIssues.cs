using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssuesQuery(
    Guid ProjectId,
    Guid? CycleId = null,
    Guid? ModuleId = null,
    Guid? ParentId = null,
    bool IncludeArchived = false) : IRequest<IReadOnlyList<IssueDto>>;

public sealed class GetIssuesHandler(
    IIssueRepository repository,
    IssueMapper mapper)
    : IRequestHandler<GetIssuesQuery, IReadOnlyList<IssueDto>>
{
    public async ValueTask<IReadOnlyList<IssueDto>> Handle(
        GetIssuesQuery query,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Issue> issues;

        if (query.ParentId.HasValue)
        {
            issues = await repository.ListSubIssuesAsync(
                query.ParentId.Value,
                cancellationToken);
        }
        else if (query.CycleId.HasValue)
        {
            issues = await repository.ListByCycleAsync(
                query.CycleId.Value,
                cancellationToken);
        }
        else if (query.ModuleId.HasValue)
        {
            issues = await repository.ListByModuleAsync(
                query.ModuleId.Value,
                cancellationToken);
        }
        else
        {
            issues = await repository.ListByProjectAsync(
                query.ProjectId,
                cancellationToken);
        }

        return issues
            .Where(issue => issue.ProjectId == query.ProjectId)
            .Where(issue => query.IncludeArchived || !issue.IsArchived)
            .Select(mapper.ToDto)
            .ToArray();
    }
}
