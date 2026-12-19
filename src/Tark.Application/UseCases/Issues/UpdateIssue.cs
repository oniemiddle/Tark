using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Services.Issues;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.Modules;

namespace Tark.Application.UseCases.Issues;

public sealed record UpdateIssueCommand(
    Guid IssueId,
    IssueUpdateDto Issue) : IRequest<bool>
{
    public IssueDetailChanges? Details { get; init; }
    public IReadOnlyList<Guid> LabelIds { get; init; } = [];
    public IReadOnlyList<Guid> CycleIds { get; init; } = [];
    public IReadOnlyList<Guid> ModuleIds { get; init; } = [];
}

public sealed class UpdateIssueHandler(
    IIssueRepository repository,
    ILabelRepository labelRepository,
    ICycleRepository cycleRepository,
    IModuleRepository moduleRepository,
    IssueReferenceValidator validator,
    IssueWorkflowService workflow,
    ISender sender,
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

        await validator.ValidateAsync(issue.ProjectId, dto.ParentId, dto.TypeId, dto.EstimatePointId, cancellationToken);
        await EnsureParentIsNotDescendantAsync(issue.Id, dto.ParentId, cancellationToken);
        var state = await workflow.ResolveAsync(issue.ProjectId, dto.StateId, cancellationToken);

        var currentLabels = await labelRepository.ListByIssueAsync(issue.Id, cancellationToken);
        var currentCycles = await cycleRepository.ListByIssueAsync(issue.Id, cancellationToken);
        var currentModules = await moduleRepository.ListByIssueAsync(issue.Id, cancellationToken);

        var labelsToAdd = command.LabelIds.Except(currentLabels.Select(x => x.Id)).ToArray();
        var labelsToRemove = currentLabels.Select(x => x.Id).Except(command.LabelIds).ToArray();
        var cyclesToAdd = command.CycleIds.Except(currentCycles.Select(x => x.Id)).ToArray();
        var cyclesToRemove = currentCycles.Select(x => x.Id).Except(command.CycleIds).ToArray();
        var modulesToAdd = command.ModuleIds.Except(currentModules.Select(x => x.Id)).ToArray();
        var modulesToRemove = currentModules.Select(x => x.Id).Except(command.ModuleIds).ToArray();
        var linksChanged = command.Details is not null || labelsToAdd.Length + labelsToRemove.Length
            + cyclesToAdd.Length + cyclesToRemove.Length
            + modulesToAdd.Length + modulesToRemove.Length > 0;

        await using var transaction = linksChanged
            ? await unitOfWork.BeginTransactionAsync(cancellationToken)
            : null;

        issue.Rename(dto.Name);
        issue.UpdateDescription(
            dto.DescriptionJson,
            dto.DescriptionHtml,
            dto.DescriptionStripped);
        issue.SetPriority(dto.Priority);
        issue.SetDates(dto.StartDate, dto.TargetDate);
        workflow.Apply(issue, state);
        issue.SetParent(dto.ParentId);
        issue.SetType(dto.TypeId);
        issue.SetEstimatePoint(dto.EstimatePointId);
        issue.SetPoint(dto.Point);
        issue.SetSortOrder(dto.SortOrder);
        if (dto.PublishDraft)
            issue.SetDraft(false);

        await repository.UpdateAsync(issue, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var labelId in labelsToRemove)
            await sender.Send(new RemoveIssueLabelCommand(issue.Id, labelId), cancellationToken);
        foreach (var labelId in labelsToAdd)
            if (!await sender.Send(new AddIssueLabelCommand(issue.Id, labelId), cancellationToken))
                throw new InvalidOperationException("Cannot add the label to the work item.");

        foreach (var id in cyclesToRemove)
            await sender.Send(new RemoveIssueFromCycleCommand(id, issue.Id), cancellationToken);
        foreach (var id in cyclesToAdd)
            if (!await sender.Send(new AddIssueToCycleCommand(id, issue.Id), cancellationToken))
                throw new KeyNotFoundException("The selected cycle no longer exists.");

        foreach (var id in modulesToRemove)
            await sender.Send(new RemoveIssueFromModuleCommand(id, issue.Id), cancellationToken);
        foreach (var id in modulesToAdd)
            if (!await sender.Send(new AddIssueToModuleCommand(id, issue.Id), cancellationToken))
                throw new KeyNotFoundException("The selected module no longer exists.");

        if (command.Details is { } details)
            await details.ApplyAsync(issue.Id, repository, sender, cancellationToken);

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task EnsureParentIsNotDescendantAsync(
        Guid issueId,
        Guid? parentId,
        CancellationToken cancellationToken)
    {
        var visited = new HashSet<Guid>();
        Guid? cursor = parentId;
        while (cursor is { } current)
        {
            if (current == issueId)
                throw new InvalidOperationException(
                    "An issue cannot be its own parent or a descendant of itself.");
            if (!visited.Add(current))
                break;

            var parent = await repository.GetByIdAsync(current, cancellationToken);
            cursor = parent?.ParentId;
        }
    }
}
