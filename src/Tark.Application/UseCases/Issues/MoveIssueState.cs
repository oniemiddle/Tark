using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record MoveIssueStateCommand(
    Guid IssueId,
    Guid? StateId) : IRequest<bool>;

public sealed class MoveIssueStateHandler(
    IIssueRepository repository,
    IStateRepository stateRepository,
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

        if (command.StateId.HasValue)
        {
            var state = await stateRepository.GetByIdAsync(
                command.StateId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "State was not found.");

            if (state.ProjectId != issue.ProjectId)
                throw new InvalidOperationException(
                    "State does not belong to this project.");
        }

        issue.SetState(command.StateId);
        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
