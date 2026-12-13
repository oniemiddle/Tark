using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.States;

public sealed record UpdateStateCommand(
    Guid StateId,
    StateUpdateDto State) : IRequest<bool>;

public sealed class UpdateStateHandler(
    IStateRepository repository,
    IProjectRepository projectRepository,
    IIssueRepository issues,
    IssueWorkflowService workflow,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStateCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateStateCommand command,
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

        var dto = command.State;
        var wasDefault = state.IsDefault;

        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        // A project has at most one default state (filtered unique index), so
        // the old default must be persisted as unset before the new one is
        // set. Relying on a single SaveChanges leaves the statement order up
        // to EF and can trip the unique index.
        if (dto.IsDefault && !wasDefault)
        {
            var currentDefault = await repository.GetDefaultAsync(
                state.ProjectId,
                cancellationToken);
            if (currentDefault is not null)
            {
                currentDefault.SetDefault(false);
                await repository.UpdateAsync(
                    currentDefault,
                    cancellationToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        state.Rename(dto.Name);
        state.UpdateDescription(dto.Description);
        state.SetColor(dto.Color);
        state.SetSequence(dto.Sequence);
        if (state.Group != dto.Group)
        {
            state.SetGroup(dto.Group);
            foreach (var issue in await issues.ListAsync(x => x.StateId == state.Id, cancellationToken))
                workflow.Apply(issue, state);
        }
        state.SetTriage(dto.IsTriage);
        state.SetDefault(dto.IsDefault);

        await repository.UpdateAsync(state, cancellationToken);

        if (project is not null)
        {
            if (state.IsDefault)
                project.SetDefaultState(state.Id);
            else if (wasDefault && project.DefaultStateId == state.Id)
                project.SetDefaultState(null);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
