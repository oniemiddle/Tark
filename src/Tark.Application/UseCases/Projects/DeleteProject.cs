using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record DeleteProjectCommand(Guid ProjectId) : IRequest<bool>;

    public sealed class DeleteProjectHandler(
        IProjectRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteProjectCommand, bool>
    {
        public async ValueTask<bool> Handle(
            DeleteProjectCommand command,
            CancellationToken cancellationToken)
        {
            var project = await repository.GetByIdAsync(command.ProjectId);
            if (project is null)
                return false;

            await repository.DeleteAsync(project);
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
