using Mediator;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Cycles;
using Tark.Application.UseCases.IssueTypes;
using Tark.Application.UseCases.Labels;
using Tark.Application.UseCases.Modules;

namespace Tark.Application.UseCases.Issues;

public sealed record IssueOptions(
    IReadOnlyList<IssueTypeDto> Types,
    IReadOnlyList<LabelDto> Labels,
    IReadOnlyList<CycleDto> Cycles,
    IReadOnlyList<ModuleDto> Modules);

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
        return new([.. types.Where(t => t.IsActive)], [.. shared, .. labels], cycles, modules);
    }
}
