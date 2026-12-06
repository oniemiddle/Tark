using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveSubIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class RemoveSubIssueHandler(
    IIssueRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveSubIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveSubIssueCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null || !issue.ParentId.HasValue)
            return false;

        issue.SetParent(null);
        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
