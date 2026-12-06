using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Estimates;

public sealed record DeleteEstimateCommand(Guid EstimateId)
    : IRequest<bool>;

public sealed class DeleteEstimateHandler(
    IEstimateRepository repository,
    IEstimatePointRepository pointRepository,
    IProjectRepository projectRepository,
    IIssueRepository issueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEstimateCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteEstimateCommand command,
        CancellationToken cancellationToken)
    {
        var estimate = await repository.GetByIdAsync(
            command.EstimateId,
            cancellationToken);
        if (estimate is null)
            return false;

        var points = await pointRepository.ListByEstimateAsync(
            estimate.Id,
            cancellationToken);
        var pointIds = points.Select(point => point.Id).ToHashSet();

        var issues = await issueRepository.ListAsync(
            issue => issue.EstimatePointId.HasValue,
            cancellationToken);
        foreach (var issue in issues.Where(issue =>
            issue.EstimatePointId.HasValue &&
            pointIds.Contains(issue.EstimatePointId.Value)))
        {
            issue.SetEstimatePoint(null);
            await issueRepository.UpdateAsync(issue, cancellationToken);
        }

        foreach (var point in points)
            await pointRepository.DeleteAsync(point, cancellationToken);

        var project = await projectRepository.GetByIdAsync(
            estimate.ProjectId,
            cancellationToken);
        if (project?.EstimateId == estimate.Id)
            project.SetEstimate(null);

        await repository.DeleteAsync(estimate, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
