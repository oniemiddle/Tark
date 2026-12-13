using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record ReopenIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class ReopenIssueHandler(
    IIssueRepository repository,
    IssueWorkflowService workflow,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReopenIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        ReopenIssueCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        await workflow.SetCompletionAsync(issue, false, cancellationToken);
        await repository.UpdateAsync(issue, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
