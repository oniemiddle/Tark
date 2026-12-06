using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Modules;

public sealed record AddIssueToModuleCommand(
    Guid ModuleId,
    Guid IssueId) : IRequest<bool>;

public sealed class AddIssueToModuleHandler(
    IModuleRepository moduleRepository,
    IIssueRepository issueRepository,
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

        var added = await moduleRepository.AddIssueAsync(
            module.Id,
            issue.Id,
            cancellationToken);

        if (!added)
            return true;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
