using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Modules;

public sealed record GetModulesQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<ModuleDto>>;

public sealed class GetModulesHandler(
    IModuleRepository repository,
    ModuleMapper mapper)
    : IRequestHandler<GetModulesQuery, IReadOnlyList<ModuleDto>>
{
    public async ValueTask<IReadOnlyList<ModuleDto>> Handle(
        GetModulesQuery query,
        CancellationToken cancellationToken)
    {
        var modules = await repository.ListByProjectAsync(
            query.ProjectId,
            cancellationToken);

        return modules.Select(mapper.ToDto).ToArray();
    }
}
