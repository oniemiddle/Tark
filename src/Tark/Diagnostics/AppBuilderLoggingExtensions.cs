using Avalonia;

namespace Tark.Diagnostics;

public static class AppBuilderLoggingExtensions
{
    /// <summary>
    /// Routes Avalonia's internal logging into the application's Serilog pipeline.
    /// Replaces <c>LogToTrace</c>, whose output is invisible in a WinExe.
    /// </summary>
    public static AppBuilder UseTarkAvaloniaLogging(this AppBuilder builder)
    {
        AppLog.EnsureInitialized();

        if (AppLog.AvaloniaSink is { } sink)
        {
            Avalonia.Logging.Logger.Sink = sink;
        }

        return builder;
    }
}
