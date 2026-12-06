using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record ReopenIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class ReopenIssueHandler(
    IIssueRepository repository,
    IStateRepository stateRepository,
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

        var states = await stateRepository.ListByProjectAsync(
            issue.ProjectId,
            cancellationToken);
        var reopenState = states.FirstOrDefault(
                state => state.Group == StateGroup.Unstarted)
            ?? states.FirstOrDefault(
                state => state.Group == StateGroup.Backlog);
        if (reopenState is not null)
            issue.SetState(reopenState.Id);

        issue.Reopen();

        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
