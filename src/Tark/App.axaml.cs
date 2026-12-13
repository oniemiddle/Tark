using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tark.Bootstrap;
using Tark.Diagnostics;
using Tark.Views;

namespace Tark;

public partial class App : Avalonia.Application
{
    private IHost? _host;
    private readonly CancellationTokenSource _shutdown = new();

    public override void Initialize()
    {
        AppLog.EnsureInitialized();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            desktop.Exit += (_, _) =>
            {
                _shutdown.Cancel();
                try { _host?.Dispose(); }
                catch (Exception ex) { AppLog.Logger.Error(ex, "Failed to dispose application host."); }
                finally { _shutdown.Dispose(); AppLog.Shutdown(); }
            };
            _ = StartDesktopAsync(desktop, _shutdown.Token);
        }
        else if (!Design.IsDesignMode)
        {
            throw new PlatformNotSupportedException("No adapter for this application lifetime.");
        }
        base.OnFrameworkInitializationCompleted();
    }

    private async Task StartDesktopAsync(IClassicDesktopStyleApplicationLifetime desktop,
        CancellationToken token)
    {
        try
        {
            GlobalExceptionHandlers.RegisterDispatcherHandlers();
            _host = ApplicationBootstrapper.Build(desktop.Args);
            var startup = _host.Services.GetRequiredService<ApplicationStartup>();
            var model = await startup.RunAsync(DatabaseImportPrompt.ShowAsync, token);
            if (model is null)
            {
                Dispatcher.UIThread.Post(() => desktop.Shutdown());
                return;
            }
            var window = _host.Services.GetRequiredService<MainWindow>();
            window.DataContext = model;
            desktop.MainWindow = window;
            window.Show();
            desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;
            AppLog.Logger.Information("Main window shown.");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex)
        {
            if (!FatalErrorReporter.Show(ex, "Application startup failed."))
                Dispatcher.UIThread.Post(() => desktop.Shutdown(1));
        }
    }
}
