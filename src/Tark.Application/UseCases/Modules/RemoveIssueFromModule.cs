using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Modules;

public sealed record RemoveIssueFromModuleCommand(
    Guid ModuleId,
    Guid IssueId) : IRequest<bool>;

public sealed class RemoveIssueFromModuleHandler(
    IModuleRepository moduleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueFromModuleCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueFromModuleCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await moduleRepository.RemoveIssueAsync(
            command.ModuleId,
            command.IssueId,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
