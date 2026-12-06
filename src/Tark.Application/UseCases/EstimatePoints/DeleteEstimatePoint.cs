using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.EstimatePoints;

public sealed record DeleteEstimatePointCommand(Guid EstimatePointId)
    : IRequest<bool>;

public sealed class DeleteEstimatePointHandler(
    IEstimatePointRepository repository,
    IIssueRepository issueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEstimatePointCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteEstimatePointCommand command,
        CancellationToken cancellationToken)
    {
        var point = await repository.GetByIdAsync(
            command.EstimatePointId,
            cancellationToken);
        if (point is null)
            return false;

        var issues = await issueRepository.ListAsync(
            issue => issue.EstimatePointId == point.Id,
            cancellationToken);
        foreach (var issue in issues)
        {
            issue.SetEstimatePoint(null);
            await issueRepository.UpdateAsync(issue, cancellationToken);
        }

        await repository.DeleteAsync(point, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
