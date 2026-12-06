using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.UseCases.Modules;

public sealed record AddIssueToModuleCommand(
    Guid ModuleId,
    Guid IssueId) : IRequest<bool>;

public sealed class AddIssueToModuleHandler(
    IModuleRepository moduleRepository,
    IIssueRepository issueRepository,
    IRepository<ModuleIssue> moduleIssueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddIssueToModuleCommand, bool>
{
    public async ValueTask<bool> Handle(
        AddIssueToModuleCommand command,
        CancellationToken cancellationToken)
    {
        var module = await moduleRepository.GetByIdAsync(
            command.ModuleId,
            cancellationToken);
        var issue = await issueRepository.GetByIdAsync(
            command.IssueId,
            cancellationToken);

        if (module is null || issue is null)
            return false;

        if (module.ProjectId != issue.ProjectId)
            throw new InvalidOperationException(
                "Module and issue must belong to the same project.");

        var existing = await moduleIssueRepository.FirstOrDefaultAsync(
            link => link.ModuleId == module.Id &&
                link.IssueId == issue.Id,
            cancellationToken);

        if (existing is not null)
            return true;

        await moduleIssueRepository.AddAsync(
            new ModuleIssue(module.Id, issue.Id),
            cancellationToken);

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
