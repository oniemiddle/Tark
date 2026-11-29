using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record CreateProjectCommand(ProjectCreateDto Project) : IRequest<ProjectDto>;

    public sealed class CreateProjectHandler(
        IProjectRepository repository,
        IUnitOfWork unitOfWork,
        ProjectMapper mapper)
        : IRequestHandler<CreateProjectCommand, ProjectDto>
    {
        public async ValueTask<ProjectDto> Handle(
            CreateProjectCommand command,
            CancellationToken cancellationToken)
        {
            var project = mapper.ToEntity(command.Project);
            await repository.AddAsync(project);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException("Project creation failed.");

            return mapper.ToDto(project);
        }
    }
}
