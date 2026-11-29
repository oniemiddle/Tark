using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues
{
    public sealed record GetIssueQuery(Guid IssueId) : IRequest<IssueDto?>;

    public sealed class GetIssueHandler(IIssueRepository repository, IssueMapper mapper)
        : IRequestHandler<GetIssueQuery, IssueDto?>
    {
        public async ValueTask<IssueDto?> Handle(GetIssueQuery query, CancellationToken cancellationToken)
        {
            var issue = await repository.GetByIdAsync(query.IssueId);
            return issue is null ? null : mapper.ToDto(issue);
        }
    }
}
