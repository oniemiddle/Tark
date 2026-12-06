using Avalonia.Threading;

using Tark.Application.DTOs;
using Tark.ViewModels;
using Tark.Views;

namespace Tark;

public sealed class SetupWindowService
{
    // TODO: 该服务目前只能使用一次（窗口和 TCS 在构造时创建）；如需重新执行 Setup，
    // 应在每次 ShowAsync 时新建窗口和 TCS，并以主窗口为 owner 使用 ShowDialog。
    private readonly SetupWindow _window;
    private readonly TaskCompletionSource<SetupDto?> _completionSource =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private CancellationTokenRegistration _cancellationRegistration;

    public SetupWindowService(SetupViewModel viewModel)
    {
        _window = new SetupWindow
        {
            DataContext = viewModel
        };

        _window.Closed += OnWindowClosed;

        viewModel.OnCompleted += OnCompleted;
    }

    public Task<SetupDto?> ShowAsync(
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<SetupDto?>(cancellationToken);
        }

        _cancellationRegistration = cancellationToken.Register(() => Dispatcher.UIThread.Post(Close));

        _window.Show();

        return _completionSource.Task;
    }

    public void Close()
    {
        if (_window.IsVisible)
            _window.Close();
    }

    private void OnCompleted(object? sender, SetupDto result)
    {
        _completionSource.TrySetResult(result);
        Close();
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        _completionSource.TrySetResult(null);
        _cancellationRegistration.Dispose();
    }
}
