using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssueRelationsQuery(Guid IssueId)
    : IRequest<IReadOnlyList<IssueRelationDto>>;

public sealed class GetIssueRelationsHandler(
    IIssueRepository repository)
    : IRequestHandler<GetIssueRelationsQuery, IReadOnlyList<IssueRelationDto>>
{
    public async ValueTask<IReadOnlyList<IssueRelationDto>> Handle(
        GetIssueRelationsQuery query,
        CancellationToken cancellationToken)
    {
        var relations = await repository.ListRelationsAsync(
            query.IssueId,
            cancellationToken);

        var ids = relations
            .Select(relation => relation.RelatedIssueId)
            .Distinct()
            .ToArray();
        var issues = await repository.ListByIdsAsync(
            ids,
            cancellationToken);
        var byId = issues.ToDictionary(issue => issue.Id);

        return relations
            .Where(relation => byId.ContainsKey(relation.RelatedIssueId))
            .Select(relation =>
            {
                var issue = byId[relation.RelatedIssueId];
                return new IssueRelationDto(
                    issue.Id,
                    relation.RelationType,
                    issue.SequenceId,
                    issue.Name,
                    issue.IsCompleted);
            })
            .ToArray();
    }
}
