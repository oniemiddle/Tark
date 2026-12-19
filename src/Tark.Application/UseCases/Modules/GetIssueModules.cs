using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Modules;

public sealed record GetIssueModulesQuery(Guid IssueId)
    : IRequest<IReadOnlyList<ModuleDto>>;

public sealed class GetIssueModulesHandler(
    IModuleRepository repository,
    ModuleMapper mapper)
    : IRequestHandler<GetIssueModulesQuery, IReadOnlyList<ModuleDto>>
{
    public async ValueTask<IReadOnlyList<ModuleDto>> Handle(
        GetIssueModulesQuery query,
        CancellationToken cancellationToken)
    {
        var modules = await repository.ListByIssueAsync(
            query.IssueId,
            cancellationToken);

        return modules.Select(mapper.ToDto).ToArray();
    }
}
