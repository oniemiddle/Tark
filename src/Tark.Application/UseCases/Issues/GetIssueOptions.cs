using Mediator;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.EstimatePoints;
using Tark.Application.UseCases.Estimates;
using Tark.Application.UseCases.IssueTypes;
using Tark.Application.UseCases.Labels;
using Tark.Application.UseCases.Modules;

namespace Tark.Application.UseCases.Issues;

public sealed record IssueOptions(
    IReadOnlyList<IssueTypeDto> Types,
    IReadOnlyList<LabelDto> Labels,
    IReadOnlyList<CycleDto> Cycles,
    IReadOnlyList<ModuleDto> Modules,
    IReadOnlyList<EstimateChoice> Estimates)
{
    public static IssueOptions Empty { get; } = new([], [], [], [], []);
}

public sealed record EstimateChoice(Guid Id, string Label);

public sealed record GetIssueOptionsQuery(Guid WorkspaceId, Guid ProjectId) : IRequest<IssueOptions>;

public sealed class GetIssueOptionsHandler(ISender sender) : IRequestHandler<GetIssueOptionsQuery, IssueOptions>
{
    public async ValueTask<IssueOptions> Handle(GetIssueOptionsQuery query, CancellationToken token)
    {
        var project = query.ProjectId;
        var types = await sender.Send(new GetIssueTypesQuery(project), token);
        var shared = await sender.Send(new GetLabelsQuery(query.WorkspaceId), token);
        var labels = await sender.Send(new GetLabelsQuery(query.WorkspaceId, project), token);
        var cycles = await sender.Send(new GetCyclesQuery(project), token);
        var modules = await sender.Send(new GetModulesQuery(project), token);
        var estimates = await sender.Send(new GetEstimatesQuery(project), token);
        var choices = new List<EstimateChoice>();
        foreach (var estimate in estimates)
        {
            var points = await sender.Send(new GetEstimatePointsQuery(estimate.Id), token);
            foreach (var point in points.OrderBy(p => p.Key))
            {
                var label = $"{estimate.Name} · {point.Value}";
                choices.Add(new(point.Id, string.IsNullOrWhiteSpace(point.Description)
                    ? label : $"{label} ({point.Description})"));
            }
        }
        return new([.. types.Where(t => t.IsActive)], [.. shared, .. labels], cycles, modules, choices);
    }
}
