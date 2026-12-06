using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Risks;

namespace Tark.Application.UseCases.Modules;

public sealed record DeleteModuleCommand(Guid ModuleId)
    : IRequest<bool>;

public sealed class DeleteModuleHandler(
    IModuleRepository repository,
    IRepository<ModuleIssue> moduleIssueRepository,
    IRepository<ModuleLink> moduleLinkRepository,
    IRepository<Risk> riskRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteModuleCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteModuleCommand command,
        CancellationToken cancellationToken)
    {
        var module = await repository.GetByIdAsync(
            command.ModuleId,
            cancellationToken);
        if (module is null)
            return false;

        var issueLinks = await moduleIssueRepository.ListAsync(
            link => link.ModuleId == module.Id,
            cancellationToken);
        foreach (var link in issueLinks)
            await moduleIssueRepository.DeleteAsync(link, cancellationToken);

        var links = await moduleLinkRepository.ListAsync(
            link => link.ModuleId == module.Id,
            cancellationToken);
        foreach (var link in links)
            await moduleLinkRepository.DeleteAsync(link, cancellationToken);

        var risks = await riskRepository.ListAsync(
            risk => risk.ModuleId == module.Id,
            cancellationToken);
        foreach (var risk in risks)
        {
            risk.LinkModule(null);
            await riskRepository.UpdateAsync(risk, cancellationToken);
        }

        await repository.DeleteAsync(module, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
