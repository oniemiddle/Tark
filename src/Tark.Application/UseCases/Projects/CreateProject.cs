using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.UseCases.Projects;

public sealed record CreateProjectCommand(ProjectCreateDto Project)
    : IRequest<ProjectDto>;

public sealed class CreateProjectHandler(
    IProjectRepository repository,
    IWorkspaceRepository workspaceRepository,
    IStateRepository stateRepository,
    IIssueTypeRepository issueTypeRepository,
    IUnitOfWork unitOfWork,
    ProjectMapper mapper)
    : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    public async ValueTask<ProjectDto> Handle(
        CreateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Project;

        if (await workspaceRepository.GetByIdAsync(
                dto.WorkspaceId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Workspace was not found.");
        }

        var identifier = dto.Identifier.Trim().ToUpperInvariant();
        if (await repository.IdentifierExistsAsync(
                dto.WorkspaceId,
                identifier,
                null,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "Project identifier already exists in this workspace.");
        }

        var project = mapper.ToEntity(dto);
        await repository.AddAsync(project, cancellationToken);

        var states = new[]
        {
            new State(project.Id, "Backlog", "backlog",
                "#6B7280", 0, StateGroup.Backlog),
            new State(project.Id, "Todo", "todo",
                "#3B82F6", 1, StateGroup.Unstarted, isDefault: true),
            new State(project.Id, "In Progress", "in-progress",
                "#F59E0B", 2, StateGroup.Started),
            new State(project.Id, "Done", "done",
                "#10B981", 3, StateGroup.Completed),
            new State(project.Id, "Cancelled", "cancelled",
                "#EF4444", 4, StateGroup.Cancelled)
        };
        await stateRepository.AddRangeAsync(states, cancellationToken);

        var defaultType = new IssueType(project.Id, "Task");
        await issueTypeRepository.AddAsync(
            defaultType,
            cancellationToken);

        // Save the project and its reference data first. DefaultStateId
        // points back at a state, so setting it before the states exist
        // would create an insert cycle. Both saves share one transaction so
        // a failure cannot leave a project without its default state.
        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Project creation failed.");

        var defaultState = states.Single(state => state.IsDefault);
        project.SetDefaultState(defaultState.Id);

        result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Project creation failed.");

        await transaction.CommitAsync(cancellationToken);
        return mapper.ToDto(project);
    }
}
