using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record UnarchiveIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class UnarchiveIssueHandler(
    IIssueRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UnarchiveIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        UnarchiveIssueCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        issue.Unarchive();
        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
