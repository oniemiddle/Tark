using Mediator;
using Tark.Application.Interfaces;

namespace Tark.Application;

public sealed class BusinessException(string code) : InvalidOperationException(code)
{
    public string Code { get; } = code;
}

public sealed record Result<T>(T? Value, string? ErrorCode)
{
    public bool IsSuccess => ErrorCode is null;
}

public static class DispatchExtensions
{
    public static async ValueTask<Result<T>> TrySendAsync<T>(
        this IUseCaseDispatcher dispatcher, IRequest<T> request, CancellationToken token = default)
    {
        try
        {
            return new(await dispatcher.SendAsync(request, token), null);
        }
        catch (BusinessException error)
        {
            return new(default, error.Code);
        }
    }
}
