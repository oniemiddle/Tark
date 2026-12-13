using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record MoveIssueStateCommand(
    Guid IssueId,
    Guid? StateId) : IRequest<bool>;

public sealed class MoveIssueStateHandler(
    IIssueRepository repository,
    IssueWorkflowService workflow,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MoveIssueStateCommand, bool>
{
    public async ValueTask<bool> Handle(
        MoveIssueStateCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        workflow.Apply(issue, await workflow.ResolveAsync(issue.ProjectId, command.StateId, cancellationToken));
        await repository.UpdateAsync(issue, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
