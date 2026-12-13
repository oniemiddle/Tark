using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssuesQuery(
    Guid ProjectId,
    Guid? CycleId = null,
    Guid? ModuleId = null,
    Guid? ParentId = null,
    bool IncludeArchived = false) : IRequest<IReadOnlyList<IssueDto>>;

public sealed class GetIssuesHandler(IIssueQueries queries)
    : IRequestHandler<GetIssuesQuery, IReadOnlyList<IssueDto>>
{
    public async ValueTask<IReadOnlyList<IssueDto>> Handle(
        GetIssuesQuery query, CancellationToken token) =>
        await queries.ListAsync(query, token);
}
