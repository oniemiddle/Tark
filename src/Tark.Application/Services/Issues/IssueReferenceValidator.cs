using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.Services.Issues;

public sealed class IssueReferenceValidator(
    IIssueRepository issues,
    IIssueTypeRepository types,
    IEstimatePointRepository points,
    IEstimateRepository estimates)
{
    public async Task ValidateAsync(Guid projectId, Guid? parentId, Guid? typeId,
        Guid? estimatePointId, CancellationToken token)
    {
        if (parentId.HasValue && (await issues.GetByIdAsync(parentId.Value, token))?.ProjectId != projectId)
            throw new ArgumentException("Parent issue must belong to the project.", nameof(parentId));
        if (typeId.HasValue && (await types.GetByIdAsync(typeId.Value, token))?.ProjectId != projectId)
            throw new ArgumentException("Issue type must belong to the project.", nameof(typeId));
        if (estimatePointId.HasValue)
        {
            var point = await points.GetByIdAsync(estimatePointId.Value, token);
            if (point is null || (await estimates.GetByIdAsync(point.EstimateId, token))?.ProjectId != projectId)
                throw new ArgumentException("Estimate point must belong to the project.", nameof(estimatePointId));
        }
    }
}
