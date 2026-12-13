using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssuePageQuery(GetIssuesQuery Filter, int Offset = 0, int Limit = 50)
    : IRequest<IReadOnlyList<IssueListItem>>;

public sealed class GetIssuePageHandler(IIssueQueries queries)
    : IRequestHandler<GetIssuePageQuery, IReadOnlyList<IssueListItem>>
{
    public async ValueTask<IReadOnlyList<IssueListItem>> Handle(
        GetIssuePageQuery page, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(page.Offset, nameof(page.Offset));
        if (page.Limit is < 1 or > 500)
            throw new ArgumentOutOfRangeException(nameof(page.Limit), page.Limit, "Page size must be between 1 and 500.");
        return await queries.PageAsync(page, token);
    }
}
