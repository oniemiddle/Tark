using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record UpdateProjectCommand(Guid ProjectId, ProjectUpdateDto Project) : IRequest<bool>;

    public sealed class UpdateProjectHandler(
        IProjectRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateProjectCommand, bool>
    {
        public async ValueTask<bool> Handle(
            UpdateProjectCommand command,
            CancellationToken cancellationToken)
        {
            var project = await repository.GetByIdAsync(command.ProjectId);
            if (project is null)
                return false;

            project.Rename(command.Project.Name);
            project.UpdateDescription(command.Project.Description);
            project.SetDeadline(command.Project.Deadline);
            project.SetPlannedEffort(command.Project.PlannedEffort);

            await repository.UpdateAsync(project);
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
