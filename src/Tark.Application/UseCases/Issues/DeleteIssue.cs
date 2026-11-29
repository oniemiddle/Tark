using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Issues
{
    public sealed record DeleteIssueCommand(Guid IssueId) : IRequest<bool>;

    public sealed class DeleteIssueHandler(IIssueRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteIssueCommand, bool>
    {
        public async ValueTask<bool> Handle(DeleteIssueCommand command, CancellationToken cancellationToken)
        {
            var issue = await repository.GetByIdAsync(command.IssueId);
            if (issue is null)
                return false;

            await repository.DeleteAsync(issue);
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
