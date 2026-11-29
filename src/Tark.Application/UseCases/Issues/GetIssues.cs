using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues
{
    public sealed record GetIssuesQuery : IRequest<IEnumerable<IssueDto>>;

    public sealed class GetIssuesHandler(IIssueRepository repository, IssueMapper mapper)
        : IRequestHandler<GetIssuesQuery, IEnumerable<IssueDto>>
    {
        public async ValueTask<IEnumerable<IssueDto>> Handle(GetIssuesQuery query, CancellationToken cancellationToken)
        {
            var issues = await repository.GetAllAsync();
            return issues.Select(mapper.ToDto).ToArray();
        }
    }
}
