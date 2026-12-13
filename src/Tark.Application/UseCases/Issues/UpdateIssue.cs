using Tark.Application.Services.Issues;
using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record UpdateIssueCommand(
    Guid IssueId,
    IssueUpdateDto Issue) : IRequest<bool>;

public sealed class UpdateIssueHandler(
    IIssueRepository repository,
    IssueReferenceValidator validator,
    IssueWorkflowService workflow,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateIssueCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateIssueCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        if (issue is null)
            return false;

        var dto = command.Issue;

        await validator.ValidateAsync(issue.ProjectId, null, dto.TypeId, dto.EstimatePointId, cancellationToken);
        var state = await workflow.ResolveAsync(issue.ProjectId, dto.StateId, cancellationToken);

        issue.Rename(dto.Name);
        issue.UpdateDescription(
            dto.DescriptionJson,
            dto.DescriptionHtml,
            dto.DescriptionStripped);
        issue.SetPriority(dto.Priority);
        issue.SetDates(dto.StartDate, dto.TargetDate);
        workflow.Apply(issue, state);
        issue.SetType(dto.TypeId);
        issue.SetEstimatePoint(dto.EstimatePointId);
        issue.SetPoint(dto.Point);
        issue.SetSortOrder(dto.SortOrder);
        if (dto.PublishDraft)
            issue.SetDraft(false);

        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
