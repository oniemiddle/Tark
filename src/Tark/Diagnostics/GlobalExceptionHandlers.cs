using Avalonia.Threading;

namespace Tark.Diagnostics;

internal static class GlobalExceptionHandlers
{
    internal static void AttachProcess()
    {
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    internal static void DetachProcess()
    {
        AppDomain.CurrentDomain.UnhandledException -= OnUnhandledException;
        AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
    }

    internal static void AttachDispatcher() =>
        Dispatcher.UIThread.UnhandledException += OnDispatcherException;

    internal static void DetachDispatcher() =>
        Dispatcher.UIThread.UnhandledException -= OnDispatcherException;

    private static void OnDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        if (FatalErrorReporter.Show(e.Exception, "Unhandled UI thread exception"))
            e.Handled = true;
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        AppLog.Logger.Fatal(e.ExceptionObject as Exception, "Unhandled exception (terminating: {IsTerminating})",
            e.IsTerminating);
        if (e.IsTerminating)
            AppLog.Shutdown();
    }

    private static void OnProcessExit(object? sender, EventArgs e) => AppLog.Shutdown();

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        AppLog.Logger.Error(e.Exception, "Unobserved task exception");
        e.SetObserved();
    }
}
