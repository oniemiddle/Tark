using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record CompleteIssueCommand(Guid IssueId)
    : IRequest<bool>;

public sealed class CompleteIssueHandler(
    IIssueRepository repository,
    IStateRepository stateRepository,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        CompleteIssueCommand command,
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
        var completed = states.FirstOrDefault(
            state => state.Group == StateGroup.Completed);
        if (completed is not null)
            issue.SetState(completed.Id);

        issue.Complete(timeProvider.GetUtcNow());

        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
