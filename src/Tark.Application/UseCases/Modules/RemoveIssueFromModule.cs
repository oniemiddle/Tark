using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.UseCases.Modules;

public sealed record RemoveIssueFromModuleCommand(
    Guid ModuleId,
    Guid IssueId) : IRequest<bool>;

public sealed class RemoveIssueFromModuleHandler(
    IRepository<ModuleIssue> moduleIssueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueFromModuleCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueFromModuleCommand command,
        CancellationToken cancellationToken)
    {
        var link = await moduleIssueRepository.FirstOrDefaultAsync(
            item => item.ModuleId == command.ModuleId &&
                item.IssueId == command.IssueId,
            cancellationToken);

        if (link is null)
            return false;

        await moduleIssueRepository.DeleteAsync(link, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
