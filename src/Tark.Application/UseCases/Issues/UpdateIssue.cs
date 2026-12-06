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
    IStateRepository stateRepository,
    IIssueTypeRepository issueTypeRepository,
    IEstimatePointRepository estimatePointRepository,
    IEstimateRepository estimateRepository,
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

        if (dto.StateId.HasValue)
        {
            var state = await stateRepository.GetByIdAsync(
                dto.StateId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "State was not found.");

            if (state.ProjectId != issue.ProjectId)
                throw new InvalidOperationException(
                    "State does not belong to this project.");
        }

        if (dto.TypeId.HasValue)
        {
            var type = await issueTypeRepository.GetByIdAsync(
                dto.TypeId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Issue type was not found.");

            if (type.ProjectId != issue.ProjectId)
                throw new InvalidOperationException(
                    "Issue type does not belong to this project.");
        }

        if (dto.EstimatePointId.HasValue)
        {
            var point = await estimatePointRepository.GetByIdAsync(
                dto.EstimatePointId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Estimate point was not found.");

            var estimate = await estimateRepository.GetByIdAsync(
                point.EstimateId,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Estimate was not found.");

            if (estimate.ProjectId != issue.ProjectId)
                throw new InvalidOperationException(
                    "Estimate does not belong to this project.");
        }

        issue.Rename(dto.Name);
        issue.UpdateDescription(
            dto.DescriptionJson,
            dto.DescriptionHtml,
            dto.DescriptionStripped);
        issue.SetPriority(dto.Priority);
        issue.SetDates(dto.StartDate, dto.TargetDate);
        issue.SetState(dto.StateId);
        issue.SetType(dto.TypeId);
        issue.SetEstimatePoint(dto.EstimatePointId);
        issue.SetPoint(dto.Point);
        issue.SetSortOrder(dto.SortOrder);

        await repository.UpdateAsync(issue, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
