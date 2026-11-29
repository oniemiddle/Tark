using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks
{
    public sealed record CreateRiskCommand(RiskCreateDto Risk) : IRequest<RiskDto>;

    public sealed class CreateRiskHandler(IRiskRepository repository, IUnitOfWork unitOfWork, RiskMapper mapper)
        : IRequestHandler<CreateRiskCommand, RiskDto>
    {
        public async ValueTask<RiskDto> Handle(CreateRiskCommand command, CancellationToken cancellationToken)
        {
            var risk = mapper.ToEntity(command.Risk);
            await repository.AddAsync(risk);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException("Risk creation failed.");

            return mapper.ToDto(risk);
        }
    }
}
