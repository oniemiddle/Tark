using System.Diagnostics;
using System.Reflection;

using Serilog;
using Serilog.Core;
using Serilog.Debugging;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

using Tark.Infrastructure.Data;

using AvaloniaLevel = Avalonia.Logging.LogEventLevel;

namespace Tark.Diagnostics;

/// <summary>Owns the logger shared by the entry point, Avalonia and the host.</summary>
public static class AppLog
{
    private const string Template = "[{Timestamp:HH:mm:ss} {Level:u3}] [{SourceContext}{AvaloniaSource}] {Message:lj}{NewLine}{Exception}";
    private const string FileTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] [{SourceContext}{AvaloniaSource}] {Message:lj}{NewLine}{Exception}";
    private static readonly AnsiConsoleTheme LevelTheme = new(new Dictionary<ConsoleThemeStyle, string>
    {
        [ConsoleThemeStyle.LevelVerbose] = "\e[37m",
        [ConsoleThemeStyle.LevelDebug] = "\e[37m",
        [ConsoleThemeStyle.LevelInformation] = "\e[32m",
        [ConsoleThemeStyle.LevelWarning] = "\e[93m",
        [ConsoleThemeStyle.LevelError] = "\e[31m",
        [ConsoleThemeStyle.LevelFatal] = "\e[97;41m"
    });

    private static readonly Lock Gate = new();
    private static bool s_initialized;

    internal static ILogger Logger => Log.Logger;
    internal static string? LogDirectory { get; private set; }
    internal static AvaloniaSerilogSink? AvaloniaSink { get; private set; }

    public static void Initialize()
    {
        lock (Gate)
        {
            if (s_initialized)
                return;

            GlobalExceptionHandlers.AttachProcess();
            s_initialized = true;
            try
            {
                SelfLog.Enable(Console.Error);
                Log.Logger = CreateLogger();
                AvaloniaSink = new AvaloniaSerilogSink(Logger, ReadLevel("TARK_LOG_AVALONIA", AvaloniaLevel.Warning));
                Logger.ForContext("SourceContext", "Tark.Bootstrap").Information(
                    "Tark {Version} starting at {ContentRoot}, logs {LogDirectory}",
                    Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "unknown",
                    AppContext.BaseDirectory, LogDirectory ?? "(file logging unavailable)");
            }
            catch (Exception error)
            {
                Debug.WriteLine($"[AppLog] Initialization failed: {error}");
            }
        }
    }

    public static void Shutdown()
    {
        lock (Gate)
        {
            if (!s_initialized)
                return;

            s_initialized = false;
            GlobalExceptionHandlers.DetachProcess();
            if (AvaloniaSink is not null && ReferenceEquals(Avalonia.Logging.Logger.Sink, AvaloniaSink))
                Avalonia.Logging.Logger.Sink = null;
            AvaloniaSink = null;
            LogDirectory = null;
            try { Log.CloseAndFlush(); }
            catch (Exception error) { Debug.WriteLine($"[AppLog] Flush failed: {error}"); }
            finally { SelfLog.Disable(); }
        }
    }

    private static Logger CreateLogger()
    {
        var configuration = new LoggerConfiguration()
            .MinimumLevel.Is(ReadLevel("TARK_LOG_LEVEL", LogEventLevel.Information))
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Information)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console(outputTemplate: Template, theme: LevelTheme, applyThemeToRedirectedOutput: true);

        var retention = int.TryParse(Environment.GetEnvironmentVariable("TARK_LOG_RETAIN_DAYS"), out var count)
            && count > 0 ? count : 7;
        foreach (var path in LogDirectories())
        {
            try
            {
                var directory = Directory.CreateDirectory(path).FullName;
                configuration.WriteTo.File(Path.Combine(directory, "tark-.log"),
                    outputTemplate: FileTemplate,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: retention,
                    fileSizeLimitBytes: 128 * 1024 * 1024,
                    rollOnFileSizeLimit: true,
                    shared: true);
                LogDirectory = directory;
                break;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException
                or ArgumentException or NotSupportedException)
            {
                Debug.WriteLine($"[AppLog] Cannot use '{path}': {error.Message}");
            }
        }

        return configuration.CreateLogger();
    }

    private static IEnumerable<string> LogDirectories()
    {
        if (Environment.GetEnvironmentVariable("TARK_LOG_DIR")?.Trim() is { Length: > 0 } configured)
            yield return configured;
        if (!string.IsNullOrWhiteSpace(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)))
            yield return ApplicationPaths.Default.LogsDirectory;
        yield return Path.Combine(AppContext.BaseDirectory, "logs");
    }

    private static T ReadLevel<T>(string name, T fallback) where T : struct, Enum =>
        Enum.TryParse<T>(Environment.GetEnvironmentVariable(name), ignoreCase: true, out var level)
            && Enum.IsDefined(level) ? level : fallback;
}
