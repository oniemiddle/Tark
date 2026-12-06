using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Estimates;

public sealed record CreateEstimateCommand(EstimateCreateDto Estimate)
    : IRequest<EstimateDto>;

public sealed class CreateEstimateHandler(
    IEstimateRepository repository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    EstimateMapper mapper)
    : IRequestHandler<CreateEstimateCommand, EstimateDto>
{
    public async ValueTask<EstimateDto> Handle(
        CreateEstimateCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Estimate;

        if (await projectRepository.GetByIdAsync(
                dto.ProjectId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Project was not found.");
        }

        var estimate = mapper.ToEntity(dto);
        await repository.AddAsync(estimate, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Estimate creation failed.");

        return mapper.ToDto(estimate);
    }
}
