using Mediator;
using Tark.Application.Interfaces;
using Tark.Application.UseCases.Setup;

namespace Tark.Application.Tests;

public class DispatchTests
{
    private sealed class FailingDispatcher(Exception error) : IUseCaseDispatcher
    {
        public ValueTask<T> SendAsync<T>(IRequest<T> request, CancellationToken token = default)
            => ValueTask.FromException<T>(error);
    }

    [Fact]
    public async Task BusinessFailureReturnsCode()
    {
        var dispatcher = new FailingDispatcher(new BusinessException("workspace.duplicate_slug"));
        var result = await dispatcher.TrySendAsync(new IsSetupCompletedQuery());
        Assert.False(result.IsSuccess);
        Assert.Equal("workspace.duplicate_slug", result.ErrorCode);
    }

    [Fact]
    public async Task CancellationAndInfrastructureFailuresPropagate()
    {
        var request = new IsSetupCompletedQuery();
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            new FailingDispatcher(new OperationCanceledException()).TrySendAsync(request).AsTask());
        await Assert.ThrowsAsync<IOException>(() =>
            new FailingDispatcher(new IOException()).TrySendAsync(request).AsTask());
    }
}
