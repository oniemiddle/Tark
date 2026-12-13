using Avalonia.Threading;

namespace Tark.Diagnostics;

/// <summary>
/// Last-chance handlers for exceptions that escape application code.
/// </summary>
public static class GlobalExceptionHandlers
{
    private static int s_processHandlersRegistered;
    private static int s_dispatcherHandlersRegistered;

    internal static void RegisterProcessHandlers()
    {
        if (Interlocked.Exchange(ref s_processHandlersRegistered, 1) != 0)
        {
            return;
        }

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            try
            {
                AppLog.Logger.Fatal(
                    e.ExceptionObject as Exception,
                    "Unhandled exception (terminating: {IsTerminating})",
                    e.IsTerminating);
            }
            catch
            {
                // Nothing sensible left to do.
            }

            AppLog.Shutdown();
        };

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            try
            {
                AppLog.Logger.Error(
                    e.Exception,
                    "Unobserved task exception");
            }
            catch
            {
                // Never let diagnostics break the process.
            }

            // The failure is logged; keep it from escalating on finalization.
            e.SetObserved();
        };

        AppDomain.CurrentDomain.ProcessExit += (_, _) => AppLog.Shutdown();
    }

    /// <summary>
    /// Must be called after Avalonia's UI thread exists.
    /// </summary>
    public static void RegisterDispatcherHandlers()
    {
        if (Interlocked.Exchange(ref s_dispatcherHandlersRegistered, 1) != 0)
        {
            return;
        }

        Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            var shown = FatalErrorReporter.Show(
                e.Exception,
                "Unhandled UI thread exception");

            // Only keep the application alive when the user can actually see the
            // failure; otherwise let it crash with the exception logged.
            e.Handled = shown;
        };
    }
}
