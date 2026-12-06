using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.EstimatePoints;

public sealed record CreateEstimatePointCommand(
    EstimatePointCreateDto EstimatePoint) : IRequest<EstimatePointDto>;

public sealed class CreateEstimatePointHandler(
    IEstimatePointRepository repository,
    IEstimateRepository estimateRepository,
    IUnitOfWork unitOfWork,
    EstimatePointMapper mapper)
    : IRequestHandler<CreateEstimatePointCommand, EstimatePointDto>
{
    public async ValueTask<EstimatePointDto> Handle(
        CreateEstimatePointCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.EstimatePoint;

        if (await estimateRepository.GetByIdAsync(
                dto.EstimateId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Estimate was not found.");
        }

        var point = mapper.ToEntity(dto);
        await repository.AddAsync(point, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Estimate point creation failed.");

        return mapper.ToDto(point);
    }
}
