using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Projects;

public sealed record DeleteProjectCommand(Guid ProjectId)
    : IRequest<bool>;

public sealed class DeleteProjectHandler(
    IProjectRepository repository,
    IProjectCascadeDeleter cascadeDeleter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProjectCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteProjectCommand command,
        CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var project = await repository.GetByIdAsync(
            command.ProjectId,
            cancellationToken);
        if (project is null)
            return false;

        await cascadeDeleter.DeleteAsync(project.Id, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
