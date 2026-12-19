using Avalonia.Threading;

using Microsoft.Extensions.Logging;

using Tark.Application.DTOs;
using Tark.Application.UseCases.Workspaces;
using Tark.ViewModels;
using Tark.Views;

namespace Tark;

public interface ISetupPrompt
{
    Task<bool> ShowAsync(Func<SetupDto, CancellationToken, Task> submit, CancellationToken cancellationToken);
}

public sealed class SetupWindowService(ILogger<SetupWindowService> logger) : ISetupPrompt
{
    public async Task<bool> ShowAsync(Func<SetupDto, CancellationToken, Task> submit,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var model = new SetupViewModel();
        var window = new SetupWindow { DataContext = model };
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var form = window.StepForm;
        form.StepValidating += (_, args) => args.Cancel = model.HasErrors;
        form.CompleteAsync = async token =>
        {
            model.SaveFailed = false;
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, cancellationToken);
            await submit(model.GetSetup(), linked.Token);
        };
        form.CompleteFailed += (_, args) =>
        {
            if (args.Exception is DuplicateWorkspaceSlugException duplicate)
                model.ReportDuplicate(duplicate.Slug);
            else if (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(args.Exception, "Failed to save workspace setup.");
                model.SaveFailed = true;
            }
        };
        form.Completed += (_, _) => window.Close();
        window.Closed += (_, _) => completion.TrySetResult(form.IsComplete);
        using var registration = cancellationToken.Register(() =>
            Dispatcher.UIThread.Post(() =>
            {
                if (window.IsVisible)
                    window.Close();
            }));
        window.Show();
        var submitted = await completion.Task;
        cancellationToken.ThrowIfCancellationRequested();
        return submitted;
    }
}
