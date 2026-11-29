using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record CompleteProjectCommand(Guid ProjectId) : IRequest<bool>;

    public sealed class CompleteProjectHandler(
        IProjectRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<CompleteProjectCommand, bool>
    {
        public async ValueTask<bool> Handle(
            CompleteProjectCommand command,
            CancellationToken cancellationToken)
        {
            var project = await repository.GetByIdAsync(command.ProjectId);
            if (project is null)
                return false;

            project.Complete();
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
