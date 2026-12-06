using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Projects;

public sealed record ArchiveProjectCommand(Guid ProjectId)
    : IRequest<bool>;

public sealed class ArchiveProjectHandler(
    IProjectRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ArchiveProjectCommand, bool>
{
    public async ValueTask<bool> Handle(
        ArchiveProjectCommand command,
        CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(
            command.ProjectId,
            cancellationToken);
        if (project is null)
            return false;

        project.Archive();
        await repository.UpdateAsync(project, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
