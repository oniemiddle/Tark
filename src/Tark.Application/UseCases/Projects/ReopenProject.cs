using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record ReopenProjectCommand(Guid ProjectId) : IRequest<bool>;

    public sealed class ReopenProjectHandler(
        IProjectRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<ReopenProjectCommand, bool>
    {
        public async ValueTask<bool> Handle(
            ReopenProjectCommand command,
            CancellationToken cancellationToken)
        {
            var project = await repository.GetByIdAsync(command.ProjectId);
            if (project is null)
                return false;

            project.Reopen();
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
