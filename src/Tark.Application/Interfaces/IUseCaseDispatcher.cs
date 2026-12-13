using Mediator;

namespace Tark.Application.Interfaces;

public interface IUseCaseDispatcher
{
    ValueTask<T> SendAsync<T>(IRequest<T> request, CancellationToken token = default);
}
