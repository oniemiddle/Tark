using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record DeleteIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class DeleteIssueHandler(
    IIssueRepository repository,
    IssueCascadeDeleter cascadeDeleter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteIssueCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        await cascadeDeleter.DeleteAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
