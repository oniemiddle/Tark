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
        if (page.Offset < 0 || page.Limit is < 1 or > 500)
            throw new BusinessException("issue.invalid_page");
        return await queries.PageAsync(page, token);
    }
}
