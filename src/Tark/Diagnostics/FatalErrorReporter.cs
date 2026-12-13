using System.Diagnostics;

using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

using Tark.Views;

namespace Tark.Diagnostics;

public static class FatalErrorReporter
{
    private static FatalErrorWindow? s_window;
    private static int s_reporting;

    public static Func<string, bool>? NativeFallback { get; set; }

    public static bool Show(Exception exception, string summary, bool useWindow = true)
    {
        AppLog.Logger.ForContext(typeof(FatalErrorReporter)).Fatal(exception, "{Summary}", summary);
        if (Interlocked.Exchange(ref s_reporting, 1) != 0)
            return false;

        try
        {
            if (useWindow && Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                && Dispatcher.UIThread.CheckAccess())
            {
                if (s_window is { IsVisible: true })
                    return true;

                try
                {
                    var window = new FatalErrorWindow();
                    window.Configure(summary, exception, AppLog.LogDirectory);
                    window.Closed += (_, _) =>
                    {
                        s_window = null;
                        desktop.Shutdown(1);
                    };
                    window.Show();
                    if (window.IsVisible)
                    {
                        s_window = window;
                        desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                        if (desktop.MainWindow is not { IsVisible: true })
                            desktop.MainWindow = window;
                        return true;
                    }
                }
                catch (Exception error)
                {
                    AppLog.Logger.Error(error, "Cannot display the fatal error window.");
                }

                if (!ShowNative(summary, exception))
                    return false;

                Dispatcher.UIThread.Post(() => desktop.Shutdown(1));
                return true;
            }

            return ShowNative(summary, exception);
        }
        catch (Exception error)
        {
            Debug.WriteLine($"[FatalErrorReporter] {error}");
            return false;
        }
        finally
        {
            Volatile.Write(ref s_reporting, 0);
        }
    }

    private static bool ShowNative(string summary, Exception exception)
    {
        var message = $"{summary}{Environment.NewLine}{Environment.NewLine}{exception.GetBaseException().Message}";
        if (AppLog.LogDirectory is { } directory)
            message += $"{Environment.NewLine}{Environment.NewLine}Logs: {directory}";
        Debug.WriteLine(message);
        return NativeFallback?.Invoke(message) == true;
    }
}
