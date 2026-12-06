using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Projects;

public sealed record UnarchiveProjectCommand(Guid ProjectId)
    : IRequest<bool>;

public sealed class UnarchiveProjectHandler(
    IProjectRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UnarchiveProjectCommand, bool>
{
    public async ValueTask<bool> Handle(
        UnarchiveProjectCommand command,
        CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(
            command.ProjectId,
            cancellationToken);
        if (project is null)
            return false;

        project.Unarchive();
        await repository.UpdateAsync(project, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
