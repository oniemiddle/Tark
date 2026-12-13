using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Serilog;

namespace Tark.Diagnostics;

public static class LoggingHostExtensions
{
    /// <summary>
    /// Makes the host's <see cref="ILogger{T}"/> infrastructure write into the
    /// application-wide Serilog pipeline. Providers are cleared so console/file
    /// output is not duplicated, and the minimum level is opened up because
    /// Serilog owns filtering; otherwise MEL would drop Debug/Trace first.
    /// </summary>
    public static IHostApplicationBuilder AddTarkLogging(
        this IHostApplicationBuilder builder)
    {
        AppLog.EnsureInitialized();

        builder.Logging.ClearProviders();
        builder.Logging.SetMinimumLevel(LogLevel.Trace);
        builder.Logging.AddSerilog(AppLog.Logger, dispose: false);

        return builder;
    }
}
