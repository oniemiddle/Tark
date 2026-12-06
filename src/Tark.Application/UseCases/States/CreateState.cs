using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.States;

public sealed record CreateStateCommand(StateCreateDto State)
    : IRequest<StateDto>;

public sealed class CreateStateHandler(
    IStateRepository repository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    StateMapper mapper)
    : IRequestHandler<CreateStateCommand, StateDto>
{
    public async ValueTask<StateDto> Handle(
        CreateStateCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.State;

        var project = await projectRepository.GetByIdAsync(
            dto.ProjectId,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "Project was not found.");

        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        // Clear the previous default before inserting the new one so the
        // filtered unique index never sees two defaults at once.
        if (dto.IsDefault)
        {
            var currentDefault = await repository.GetDefaultAsync(
                dto.ProjectId,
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

        var state = mapper.ToEntity(dto);
        await repository.AddAsync(state, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "State creation failed.");

        // Project.DefaultStateId points back at State, so the state row must
        // exist before the project can reference it.
        if (state.IsDefault)
        {
            project.SetDefaultState(state.Id);
            result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException(
                    "State creation failed.");
        }

        await transaction.CommitAsync(cancellationToken);
        return mapper.ToDto(state);
    }
}
