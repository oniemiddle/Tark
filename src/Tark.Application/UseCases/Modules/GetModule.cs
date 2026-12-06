using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Modules;

public sealed record GetModuleQuery(Guid ModuleId)
    : IRequest<ModuleDto?>;

public sealed class GetModuleHandler(
    IModuleRepository repository,
    ModuleMapper mapper)
    : IRequestHandler<GetModuleQuery, ModuleDto?>
{
    public async ValueTask<ModuleDto?> Handle(
        GetModuleQuery query,
        CancellationToken cancellationToken)
    {
        var module = await repository.GetByIdAsync(
            query.ModuleId,
            cancellationToken);

        return module is null ? null : mapper.ToDto(module);
    }
}
