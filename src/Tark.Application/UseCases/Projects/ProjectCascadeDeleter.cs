using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Projects;

namespace Tark.Application.UseCases.Projects;

/// <summary>
/// Soft-deletes a project and all project-scoped rows. Does not save; the
/// calling handler owns the unit of work.
/// </summary>
public sealed class ProjectCascadeDeleter(
    IProjectRepository projectRepository,
    IIssueRepository issueRepository,
    IssueCascadeDeleter issueCascadeDeleter,
    ICycleRepository cycleRepository,
    IRepository<CycleIssue> cycleIssueRepository,
    IModuleRepository moduleRepository,
    IRepository<ModuleIssue> moduleIssueRepository,
    IRepository<ModuleLink> moduleLinkRepository,
    IRiskRepository riskRepository,
    IStateRepository stateRepository,
    IIssueTypeRepository issueTypeRepository,
    IEstimateRepository estimateRepository,
    IEstimatePointRepository estimatePointRepository,
    ILabelRepository labelRepository,
    IRepository<ProjectIdentifier> identifierRepository)
{
    public async Task DeleteAsync(
        Project project,
        CancellationToken cancellationToken)
    {
        // Load the project's risks once; they are deleted wholesale at the
        // end, so neither issues nor cycles/modules need to unlink them, and
        // the per-issue cascade must not re-query them.
        var risks = await riskRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);

        var issues = await issueRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        foreach (var issue in issues)
        {
            await issueCascadeDeleter.DeleteAsync(
                issue,
                [],
                cancellationToken);
        }

        var cycles = await cycleRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        if (cycles.Count > 0)
        {
            var cycleIds = cycles.Select(cycle => cycle.Id).ToArray();
            var cycleLinks = await cycleIssueRepository.ListAsync(
                link => cycleIds.Contains(link.CycleId),
                cancellationToken);
            foreach (var link in cycleLinks)
            {
                await cycleIssueRepository.DeleteAsync(
                    link, cancellationToken);
            }

            foreach (var cycle in cycles)
            {
                await cycleRepository.DeleteAsync(
                    cycle, cancellationToken);
            }
        }

        var modules = await moduleRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        if (modules.Count > 0)
        {
            var moduleIds = modules.Select(module => module.Id).ToArray();

            var issueLinks = await moduleIssueRepository.ListAsync(
                link => moduleIds.Contains(link.ModuleId),
                cancellationToken);
            foreach (var link in issueLinks)
            {
                await moduleIssueRepository.DeleteAsync(
                    link, cancellationToken);
            }

            var moduleLinks = await moduleLinkRepository.ListAsync(
                link => moduleIds.Contains(link.ModuleId),
                cancellationToken);
            foreach (var link in moduleLinks)
            {
                await moduleLinkRepository.DeleteAsync(
                    link, cancellationToken);
            }

            foreach (var module in modules)
            {
                await moduleRepository.DeleteAsync(
                    module, cancellationToken);
            }
        }

        foreach (var risk in risks)
            await riskRepository.DeleteAsync(risk, cancellationToken);

        var states = await stateRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        foreach (var state in states)
            await stateRepository.DeleteAsync(state, cancellationToken);

        var types = await issueTypeRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        foreach (var type in types)
            await issueTypeRepository.DeleteAsync(type, cancellationToken);

        var estimates = await estimateRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        foreach (var estimate in estimates)
        {
            var points = await estimatePointRepository
                .ListByEstimateAsync(estimate.Id, cancellationToken);
            foreach (var point in points)
            {
                await estimatePointRepository.DeleteAsync(
                    point, cancellationToken);
            }

            await estimateRepository.DeleteAsync(
                estimate, cancellationToken);
        }

        var labels = await labelRepository.ListByProjectAsync(
            project.Id,
            cancellationToken);
        foreach (var label in labels)
            await labelRepository.DeleteAsync(label, cancellationToken);

        var identifiers = await identifierRepository.ListAsync(
            identifier => identifier.ProjectId == project.Id,
            cancellationToken);
        foreach (var identifier in identifiers)
        {
            await identifierRepository.DeleteAsync(
                identifier, cancellationToken);
        }

        await projectRepository.DeleteAsync(project, cancellationToken);
    }
}
