using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Tark.Diagnostics;
using Tark.ViewModels;
using Tark.Views;

namespace Tark.Bootstrap;

internal sealed class DesktopLifetime(IClassicDesktopStyleApplicationLifetime desktop)
{
    private readonly CancellationTokenSource _shutdown = new();
    private IHost? _host;
    private bool _waitingForSave;

    public async Task StartAsync()
    {
        var token = _shutdown.Token;
        try
        {
            // Setup closes before the main window is created.
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            desktop.Exit += OnExit;
            GlobalExceptionHandlers.AttachDispatcher();

            _host = ApplicationBootstrapper.Build(desktop.Args);
            var services = _host.Services;
            var model = await services.GetRequiredService<ApplicationStartup>().RunAsync(token);
            token.ThrowIfCancellationRequested();
            if (model is null)
            {
                Dispatcher.UIThread.Post(() => desktop.Shutdown());
                return;
            }

            var window = services.GetRequiredService<MainWindow>();
            window.DataContext = model;
            window.Closing += OnMainWindowClosing;
            desktop.MainWindow = window;
            window.Show();
            desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;
            AppLog.Logger.ForContext<DesktopLifetime>().Information("Main window shown.");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (!FatalErrorReporter.Show(error, "Application startup failed."))
                Dispatcher.UIThread.Post(() => desktop.Shutdown(1));
        }
    }

    private async void OnMainWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        if (e.Cancel || e.CloseReason == WindowCloseReason.OSShutdown ||
            sender is not MainWindow { DataContext: MainViewModel model } window)
            return;

        if (_waitingForSave)
        {
            e.Cancel = true;
            return;
        }

        var workspace = model.Workspace;
        if (workspace.PendingSave.IsCompleted)
            return;

        e.Cancel = true;
        _waitingForSave = true;
        var token = _shutdown.Token;
        try
        {
            // A later selection can extend the queue while the first write is pending.
            while (workspace.PendingSave is { IsCompleted: false } pending)
                await pending.WaitAsync(token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error)
        {
            AppLog.Logger.Warning(error, "Failed to finish saving the workspace selection before closing.");
        }
        finally
        {
            _waitingForSave = false;
        }

        if (!token.IsCancellationRequested)
            Dispatcher.UIThread.Post(() =>
            {
                if (window.IsVisible)
                    window.Close();
            });
    }

    private void OnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        desktop.Exit -= OnExit;
        if (desktop.MainWindow is MainWindow window)
            window.Closing -= OnMainWindowClosing;
        GlobalExceptionHandlers.DetachDispatcher();

        try
        {
            _shutdown.Cancel();
        }
        finally
        {
            _shutdown.Dispose();
            try { _host?.Dispose(); }
            catch (Exception error) { AppLog.Logger.Error(error, "Failed to dispose application host."); }
        }
    }
}
