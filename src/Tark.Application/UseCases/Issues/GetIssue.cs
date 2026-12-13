using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssueQuery(Guid IssueId)
    : IRequest<IssueDto?>;

public sealed class GetIssueHandler(IIssueQueries queries)
    : IRequestHandler<GetIssueQuery, IssueDto?>
{
    public async ValueTask<IssueDto?> Handle(
        GetIssueQuery query, CancellationToken token) =>
        await queries.FindAsync(query.IssueId, token);
}
