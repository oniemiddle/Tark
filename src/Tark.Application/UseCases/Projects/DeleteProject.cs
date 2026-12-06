using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Projects;

public sealed record DeleteProjectCommand(Guid ProjectId)
    : IRequest<bool>;

public sealed class DeleteProjectHandler(
    IProjectRepository repository,
    ProjectCascadeDeleter cascadeDeleter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProjectCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteProjectCommand command,
        CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(
            command.ProjectId,
            cancellationToken);
        if (project is null)
            return false;

        await cascadeDeleter.DeleteAsync(project, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
