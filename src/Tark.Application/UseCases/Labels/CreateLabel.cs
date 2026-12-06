using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Labels;

public sealed record CreateLabelCommand(LabelCreateDto Label)
    : IRequest<LabelDto>;

public sealed class CreateLabelHandler(
    ILabelRepository repository,
    IWorkspaceRepository workspaceRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    LabelMapper mapper)
    : IRequestHandler<CreateLabelCommand, LabelDto>
{
    public async ValueTask<LabelDto> Handle(
        CreateLabelCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Label;

        if (await workspaceRepository.GetByIdAsync(
                dto.WorkspaceId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Workspace was not found.");
        }

        if (dto.ProjectId.HasValue)
        {
            var project = await projectRepository.GetByIdAsync(
                dto.ProjectId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Project was not found.");

            if (project.WorkspaceId != dto.WorkspaceId)
            {
                throw new InvalidOperationException(
                    "Project does not belong to this workspace.");
            }
        }

        if (dto.ParentId.HasValue)
        {
            var parent = await repository.GetByIdAsync(
                dto.ParentId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Parent label was not found.");

            if (parent.WorkspaceId != dto.WorkspaceId ||
                parent.ProjectId != dto.ProjectId)
            {
                throw new InvalidOperationException(
                    "Parent label must belong to the same scope.");
            }
        }

        var label = mapper.ToEntity(dto);
        await repository.AddAsync(label, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Label creation failed.");

        return mapper.ToDto(label);
    }
}
