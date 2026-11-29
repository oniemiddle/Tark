using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues
{
    public sealed record CreateIssueCommand(IssueCreateDto Issue) : IRequest<IssueDto>;

    public sealed class CreateIssueHandler(IIssueRepository repository, IUnitOfWork unitOfWork, IssueMapper mapper)
        : IRequestHandler<CreateIssueCommand, IssueDto>
    {
        public async ValueTask<IssueDto> Handle(CreateIssueCommand command, CancellationToken cancellationToken)
        {
            var issue = mapper.ToEntity(command.Issue);
            await repository.AddAsync(issue);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException("Issue creation failed.");

            return mapper.ToDto(issue);
        }
    }
}
