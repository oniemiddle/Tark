using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues
{
    public sealed record UpdateIssueCommand(Guid IssueId, IssueUpdateDto Issue) : IRequest<bool>;

    public sealed class UpdateIssueHandler(IIssueRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateIssueCommand, bool>
    {
        public async ValueTask<bool> Handle(UpdateIssueCommand command, CancellationToken cancellationToken)
        {
            var issue = await repository.GetByIdAsync(command.IssueId);
            if (issue is null)
                return false;

            issue.Rename(command.Issue.Title);
            issue.UpdateDescription(command.Issue.Description);
            await repository.UpdateAsync(issue);

            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
