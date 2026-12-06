using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssueBlockersQuery(Guid IssueId)
    : IRequest<IReadOnlyList<IssueBlockerDto>>;

public sealed class GetIssueBlockersHandler(
    IIssueRepository repository)
    : IRequestHandler<GetIssueBlockersQuery, IReadOnlyList<IssueBlockerDto>>
{
    public async ValueTask<IReadOnlyList<IssueBlockerDto>> Handle(
        GetIssueBlockersQuery query,
        CancellationToken cancellationToken)
    {
        var blockers = await repository.ListBlockersAsync(
            query.IssueId,
            cancellationToken);

        var ids = blockers
            .Select(blocker => blocker.BlockedById)
            .Distinct()
            .ToArray();
        var issues = await repository.ListByIdsAsync(
            ids,
            cancellationToken);
        var byId = issues.ToDictionary(issue => issue.Id);

        return blockers
            .Where(blocker => byId.ContainsKey(blocker.BlockedById))
            .Select(blocker =>
            {
                var issue = byId[blocker.BlockedById];
                return new IssueBlockerDto(
                    issue.Id,
                    issue.SequenceId,
                    issue.Name,
                    issue.IsCompleted);
            })
            .ToArray();
    }
}
