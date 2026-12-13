using System.Diagnostics;
using System.Reflection;

using Serilog;
using Serilog.Events;

namespace Tark.Diagnostics;

/// <summary>
/// Owns the single Serilog pipeline of the application. Created once from
/// <c>Program.Main</c>, before Avalonia starts, and shared by the host's logging
/// infrastructure so that every component writes to the same sinks.
/// </summary>
public static class AppLog
{
    private static readonly Lock Gate = new();
    private static int s_initialized;
    private static int s_shutdown;

    /// <summary>
    /// The application-wide Serilog logger. Valid before the DI host exists.
    /// </summary>
    public static ILogger Logger { get; private set; } = new LoggerConfiguration().CreateLogger();

    /// <summary>
    /// The directory receiving the rolling log files, or <see langword="null"/>
    /// when file logging could not be initialized.
    /// </summary>
    public static string? LogDirectory { get; private set; }

    /// <summary>
    /// Bridges Avalonia's internal logging to Serilog.
    /// </summary>
    public static AvaloniaSerilogSink? AvaloniaSink { get; private set; }

    /// <summary>
    /// Creates the Serilog pipeline. Safe to call more than once.
    /// </summary>
    public static void Initialize()
    {
        lock (Gate)
        {
            if (s_initialized != 0)
            {
                return;
            }

            s_initialized = 1;

            try
            {
                Configure();
                GlobalExceptionHandlers.RegisterProcessHandlers();

                Logger
                    .ForContext("SourceContext", "Tark.Bootstrap")
                    .Information(
                        "Tark {Version} starting; content root {ContentRoot}; logs {LogDirectory}",
                        GetVersion(),
                        AppContext.BaseDirectory,
                        LogDirectory ?? "(file logging unavailable)");
            }
            catch (Exception ex)
            {
                // Logging must never prevent the application from starting.
                Debug.WriteLine($"[AppLog] Initialization failed: {ex}");
            }
        }
    }

    /// <summary>
    /// Creates the pipeline on demand (design mode, tests, early error paths).
    /// </summary>
    public static void EnsureInitialized() => Initialize();

    /// <summary>
    /// Logs a fatal failure through the shared logger.
    /// </summary>
    public static void Fatal(Exception exception, string message)
    {
        try
        {
            Logger
                .ForContext(
                    "SourceContext",
                    "Tark.Diagnostics.FatalErrorReporter")
                .Fatal(exception, "{Message}", message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[AppLog] Failed to write fatal log: {ex}");
        }
    }

    /// <summary>
    /// Flushes and closes the sinks. Safe to call more than once.
    /// </summary>
    public static void Shutdown()
    {
        if (Interlocked.Exchange(ref s_shutdown, 1) != 0)
        {
            return;
        }

        try
        {
            Log.CloseAndFlush();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[AppLog] Failed to shut down logging: {ex}");
        }
    }

    private static void Configure()
    {
        Serilog.Debugging.SelfLog.Enable(Console.Error);

        var minimumLevel = ParseLevel(
            ReadEnvironmentVariable("TARK_LOG_LEVEL"),
            LogEventLevel.Information);

        var configuration = new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override(
                "Microsoft.EntityFrameworkCore.Database.Command",
                LogEventLevel.Information)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console(
                formatter: new MelLogEventFormatter(
                    includeTimestamp: false,
                    useColors: true));

        var logDirectory = ResolveLogDirectory();

        if (logDirectory is not null)
        {
            LogDirectory = logDirectory;

            configuration = configuration.WriteTo.File(
                new MelLogEventFormatter(includeTimestamp: true),
                Path.Combine(logDirectory, "tark-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: ParsePositiveInt(
                    ReadEnvironmentVariable("TARK_LOG_RETAIN_DAYS"),
                    7),
                fileSizeLimitBytes: 128 * 1024 * 1024,
                rollOnFileSizeLimit: true,
                shared: true);
        }

        Logger = configuration.CreateLogger();
        Log.Logger = Logger;

        AvaloniaSink = new AvaloniaSerilogSink(
            Logger,
            ParseAvaloniaLevel(
                ReadEnvironmentVariable("TARK_LOG_AVALONIA"),
                Avalonia.Logging.LogEventLevel.Warning));
    }

    private static string? ResolveLogDirectory()
    {
        var candidates = new List<string>();

        var configured = ReadEnvironmentVariable("TARK_LOG_DIR");

        if (!string.IsNullOrWhiteSpace(configured))
        {
            candidates.Add(configured);
        }

        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        if (!string.IsNullOrWhiteSpace(localAppData))
        {
            candidates.Add(Tark.Infrastructure.Data.ApplicationPaths.Default.LogsDirectory);
        }

        candidates.Add(Path.Combine(AppContext.BaseDirectory, "logs"));

        foreach (var candidate in candidates)
        {
            try
            {
                Directory.CreateDirectory(candidate);
                return Path.GetFullPath(candidate);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[AppLog] Cannot use log directory '{candidate}': {ex.Message}");
            }
        }

        return null;
    }

    private static LogEventLevel ParseLevel(
        string? value,
        LogEventLevel fallback)
    {
        if (Enum.TryParse<LogEventLevel>(
                value,
                ignoreCase: true,
                out var level))
        {
            return level;
        }

        if (!string.IsNullOrWhiteSpace(value))
        {
            Debug.WriteLine(
                $"[AppLog] Ignoring invalid log level '{value}'.");
        }

        return fallback;
    }

    private static Avalonia.Logging.LogEventLevel ParseAvaloniaLevel(
        string? value,
        Avalonia.Logging.LogEventLevel fallback)
    {
        if (Enum.TryParse<Avalonia.Logging.LogEventLevel>(
                value,
                ignoreCase: true,
                out var level))
        {
            return level;
        }

        if (!string.IsNullOrWhiteSpace(value))
        {
            Debug.WriteLine(
                $"[AppLog] Ignoring invalid Avalonia log level '{value}'.");
        }

        return fallback;
    }

    private static int ParsePositiveInt(string? value, int fallback)
    {
        return int.TryParse(value, out var parsed) && parsed > 0
            ? parsed
            : fallback;
    }

    private static string? ReadEnvironmentVariable(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string GetVersion()
    {
        var assembly = Assembly.GetEntryAssembly();

        return assembly?.GetName().Version?.ToString(3) ?? "unknown";
    }
}
