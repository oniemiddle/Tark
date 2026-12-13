using System.Diagnostics;
using System.Runtime.InteropServices;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

using Tark.Views;

namespace Tark.Diagnostics;

/// <summary>
/// Reports errors that prevent the application from continuing: writes a Critical
/// entry and shows a small window with the message and the log directory.
/// </summary>
public static class FatalErrorReporter
{
    private static int s_shown;

    /// <summary>
    /// Logs the failure and shows the error window. Returns <see langword="true"/>
    /// when the user can see the error (window or native message box shown).
    /// </summary>
    public static bool Show(Exception exception, string summary)
    {
        AppLog.Fatal(exception, summary);

        if (Volatile.Read(ref s_shown) != 0)
        {
            return true;
        }

        try
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                return ShowCore(exception, summary);
            }

            Dispatcher.UIThread.Post(() => ShowCore(exception, summary));

            // The handler that called us cannot know whether the UI is reachable;
            // leave the exception fate to the framework.
            return false;
        }
        catch (Exception ex)
        {
            return ShowFallback(exception, summary, ex);
        }
    }

    private static bool ShowCore(Exception exception, string summary)
    {
        if (Interlocked.Exchange(ref s_shown, 1) != 0)
        {
            return true;
        }

        try
        {
            if (Avalonia.Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime lifetime)
            {
                return ShowFallback(exception, summary);
            }

            lifetime.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var window = new FatalErrorWindow();
            window.Configure(summary, exception, AppLog.LogDirectory);

            if (lifetime.MainWindow is null || !lifetime.MainWindow.IsVisible)
            {
                lifetime.MainWindow = window;
            }

            window.Closed += (_, _) => lifetime.Shutdown(1);
            window.Show();

            return true;
        }
        catch (Exception ex)
        {
            return ShowFallback(exception, summary, ex);
        }
    }

    private static bool ShowFallback(
        Exception exception,
        string summary,
        Exception? reportingFailure = null)
    {
        var message = summary + Environment.NewLine + Environment.NewLine +
            exception.GetBaseException().Message;

        if (AppLog.LogDirectory is { } logDirectory)
        {
            message += Environment.NewLine + Environment.NewLine +
                "Logs: " + logDirectory;
        }

        if (reportingFailure is not null)
        {
            message += Environment.NewLine + Environment.NewLine +
                "The error window could not be shown: " +
                reportingFailure.Message;
        }

        Debug.WriteLine(message);

        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        try
        {
            MessageBoxW(IntPtr.Zero, message, "Tark", 0x00000010);
            return true;
        }
        catch
        {
            return false;
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = false)]
    private static extern int MessageBoxW(
        IntPtr hWnd,
        string text,
        string caption,
        uint type);
}
