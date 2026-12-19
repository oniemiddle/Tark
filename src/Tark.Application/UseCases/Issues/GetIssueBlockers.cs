using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssueBlockersQuery(Guid IssueId, bool BlocksTarget = false)
    : IRequest<IReadOnlyList<IssueBlockerDto>>;

public sealed class GetIssueBlockersHandler(
    IIssueRepository repository)
    : IRequestHandler<GetIssueBlockersQuery, IReadOnlyList<IssueBlockerDto>>
{
    public async ValueTask<IReadOnlyList<IssueBlockerDto>> Handle(
        GetIssueBlockersQuery query,
        CancellationToken cancellationToken)
    {
        var edges = query.BlocksTarget
            ? await repository.ListBlockedIssuesAsync(query.IssueId, cancellationToken)
            : await repository.ListBlockersAsync(query.IssueId, cancellationToken);
        var ids = edges.Select(b => query.BlocksTarget ? b.BlockId : b.BlockedById).Distinct().ToArray();
        var issues = await repository.ListByIdsAsync(
            ids,
            cancellationToken);
        return issues.Select(issue => new IssueBlockerDto(
            issue.Id, issue.SequenceId, issue.Name, issue.IsCompleted)).ToArray();
    }
}
