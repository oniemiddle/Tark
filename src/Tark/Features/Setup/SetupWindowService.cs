using Avalonia.Threading;

using Tark.Localization;

using Tark.Application.DTOs;
using Tark.ViewModels;
using Tark.Views;

namespace Tark;

public interface ISetupPrompt
{
    Task<SetupDto?> ShowAsync(CancellationToken cancellationToken, string? errorCode = null);
}

public sealed class SetupWindowService : ISetupPrompt
{
    public async Task<SetupDto?> ShowAsync(CancellationToken cancellationToken, string? errorCode = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var strings = LanguageManager.Instance;
        var model = new SetupViewModel
        {
            Error = errorCode switch
            {
                null => null,
                "workspace.name_required" => strings.Setup_Required,
                "workspace.duplicate_slug" => strings.Setup_Duplicate,
                _ => strings.Setup_Failed
            }
        };
        var window = new SetupWindow { DataContext = model };
        var completion = new TaskCompletionSource<SetupDto?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        model.OnCompleted += (_, result) =>
        {
            completion.TrySetResult(result);
            window.Close();
        };
        window.Closed += (_, _) => completion.TrySetResult(null);
        using var registration = cancellationToken.Register(() =>
            Dispatcher.UIThread.Post(() =>
            {
                if (window.IsVisible)
                    window.Close();
            }));
        window.Show();
        var result = await completion.Task;
        cancellationToken.ThrowIfCancellationRequested();
        return result;
    }
}
