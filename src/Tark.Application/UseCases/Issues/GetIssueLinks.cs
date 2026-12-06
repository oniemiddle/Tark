using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues;

public sealed record GetIssueLinksQuery(Guid IssueId)
    : IRequest<IReadOnlyList<IssueLinkDto>>;

public sealed class GetIssueLinksHandler(
    IIssueRepository repository,
    IssueLinkMapper mapper)
    : IRequestHandler<GetIssueLinksQuery, IReadOnlyList<IssueLinkDto>>
{
    public async ValueTask<IReadOnlyList<IssueLinkDto>> Handle(
        GetIssueLinksQuery query,
        CancellationToken cancellationToken)
    {
        var links = await repository.ListLinksAsync(
            query.IssueId,
            cancellationToken);

        return links.Select(mapper.ToDto).ToArray();
    }
}
