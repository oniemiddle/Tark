using Mediator;

using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Interfaces;

namespace Tark.Services;

public sealed class UseCaseDispatcher(IServiceScopeFactory scopes) : IUseCaseDispatcher
{
    public async ValueTask<T> SendAsync<T>(IRequest<T> request, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        await using var scope = scopes.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ISender>().Send(request, token);
    }
}
