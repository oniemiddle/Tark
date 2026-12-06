using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Cycles;

public sealed record CreateCycleCommand(CycleCreateDto Cycle)
    : IRequest<CycleDto>;

public sealed class CreateCycleHandler(
    ICycleRepository repository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    CycleMapper mapper)
    : IRequestHandler<CreateCycleCommand, CycleDto>
{
    public async ValueTask<CycleDto> Handle(
        CreateCycleCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Cycle;

        if (await projectRepository.GetByIdAsync(
                dto.ProjectId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Project was not found.");
        }

        var cycle = mapper.ToEntity(dto);
        await repository.AddAsync(cycle, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Cycle creation failed.");

        return mapper.ToDto(cycle);
    }
}
