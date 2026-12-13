using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.States;

public sealed record DeleteStateCommand(Guid StateId)
    : IRequest<bool>;

public sealed class DeleteStateHandler(
    IStateRepository repository,
    IProjectRepository projectRepository,
    IIssueRepository issueRepository,
    IssueWorkflowService workflow,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteStateCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteStateCommand command,
        CancellationToken cancellationToken)
    {
        var state = await repository.GetByIdAsync(
            command.StateId,
            cancellationToken);
        if (state is null)
            return false;

        var project = await projectRepository.GetByIdAsync(
            state.ProjectId,
            cancellationToken);

        if (project?.DefaultStateId == state.Id)
            project.SetDefaultState(null);

        var issues = await issueRepository.ListByProjectAsync(
            state.ProjectId,
            cancellationToken);
        foreach (var issue in issues.Where(
            issue => issue.StateId == state.Id))
        {
            workflow.Apply(issue, null);
            await issueRepository.UpdateAsync(issue, cancellationToken);
        }

        await repository.DeleteAsync(state, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
