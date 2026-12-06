using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Risks;

internal static class RiskLinkValidator
{
    public static async Task ValidateAsync(
        Guid projectId,
        Guid? issueId,
        Guid? moduleId,
        Guid? cycleId,
        IIssueRepository issueRepository,
        IModuleRepository moduleRepository,
        ICycleRepository cycleRepository,
        CancellationToken cancellationToken)
    {
        if (issueId.HasValue)
        {
            var issue = await issueRepository.GetByIdAsync(
                issueId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Linked issue was not found.");

            if (issue.ProjectId != projectId)
                throw new InvalidOperationException(
                    "Linked issue does not belong to this project.");
        }

        if (moduleId.HasValue)
        {
            var module = await moduleRepository.GetByIdAsync(
                moduleId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Linked module was not found.");

            if (module.ProjectId != projectId)
                throw new InvalidOperationException(
                    "Linked module does not belong to this project.");
        }

        if (cycleId.HasValue)
        {
            var cycle = await cycleRepository.GetByIdAsync(
                cycleId.Value,
                cancellationToken)
                ?? throw new InvalidOperationException(
                    "Linked cycle was not found.");

            if (cycle.ProjectId != projectId)
                throw new InvalidOperationException(
                    "Linked cycle does not belong to this project.");
        }
    }
}
