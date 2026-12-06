using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Projects;

public sealed record UpdateProjectCommand(
    Guid ProjectId,
    ProjectUpdateDto Project) : IRequest<bool>;

public sealed class UpdateProjectHandler(
    IProjectRepository repository,
    IStateRepository stateRepository,
    IEstimateRepository estimateRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProjectCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(
            command.ProjectId,
            cancellationToken);
        if (project is null)
            return false;

        var dto = command.Project;
        var identifier = dto.Identifier.Trim().ToUpperInvariant();

        if (await repository.IdentifierExistsAsync(
                project.WorkspaceId,
                identifier,
                project.Id,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "Project identifier already exists in this workspace.");
        }

        if (dto.DefaultStateId.HasValue)
        {
            var state = await stateRepository.GetByIdAsync(
                dto.DefaultStateId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Default state was not found.");

            if (state.ProjectId != project.Id)
            {
                throw new InvalidOperationException(
                    "Default state does not belong to this project.");
            }
        }

        if (dto.EstimateId.HasValue)
        {
            var estimate = await estimateRepository.GetByIdAsync(
                dto.EstimateId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Estimate was not found.");

            if (estimate.ProjectId != project.Id)
            {
                throw new InvalidOperationException(
                    "Estimate does not belong to this project.");
            }
        }

        project.Rename(dto.Name);
        project.UpdateIdentifier(dto.Identifier);
        project.UpdateDescription(dto.Description);
        project.UpdateAppearance(dto.Emoji, dto.CoverImage);
        project.SetTimezone(dto.Timezone);
        project.SetEstimate(dto.EstimateId);
        project.SetDefaultState(dto.DefaultStateId);
        project.SetTimeTracking(dto.IsTimeTrackingEnabled);
        project.SetIssueTypeEnabled(dto.IsIssueTypeEnabled);

        await repository.UpdateAsync(project, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
