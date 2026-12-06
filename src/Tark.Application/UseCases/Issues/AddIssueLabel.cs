using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record AddIssueLabelCommand(
    Guid IssueId,
    Guid LabelId) : IRequest<bool>;

public sealed class AddIssueLabelHandler(
    IIssueRepository repository,
    ILabelRepository labelRepository,
    IProjectRepository projectRepository,
    IRepository<IssueLabel> issueLabelRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddIssueLabelCommand, bool>
{
    public async ValueTask<bool> Handle(
        AddIssueLabelCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        var label = await labelRepository.GetByIdAsync(
            command.LabelId,
            cancellationToken);
        if (label is null)
            throw new InvalidOperationException(
                "Label was not found.");

        var project = await projectRepository.GetByIdAsync(
            issue.ProjectId,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "Project was not found.");

        if (label.WorkspaceId != project.WorkspaceId)
            throw new InvalidOperationException(
                "Label does not belong to this workspace.");

        if (label.ProjectId.HasValue &&
            label.ProjectId.Value != issue.ProjectId)
        {
            throw new InvalidOperationException(
                "Label does not belong to this project.");
        }

        var existing = await issueLabelRepository.FirstOrDefaultAsync(
            link => link.IssueId == issue.Id &&
                link.LabelId == label.Id,
            cancellationToken);

        if (existing is not null)
            return true;

        await issueLabelRepository.AddAsync(
            new IssueLabel(issue.Id, label.Id),
            cancellationToken);

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
