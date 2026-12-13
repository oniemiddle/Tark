using System.Collections.Concurrent;
using System.Text;

using Avalonia.Logging;

using Serilog;

using AvaloniaLogLevel = Avalonia.Logging.LogEventLevel;
using SerilogLogLevel = Serilog.Events.LogEventLevel;

namespace Tark.Diagnostics;

/// <summary>
/// Routes Avalonia's internal logging (bindings, property access, layout, ...) into
/// the application's Serilog pipeline, so binding errors end up in the same log file
/// as everything else.
/// </summary>
public sealed class AvaloniaSerilogSink(
    ILogger logger,
    AvaloniaLogLevel minimumLevel) : ILogSink
{
    private readonly ILogger _logger = logger;
    private readonly AvaloniaLogLevel _minimumLevel = minimumLevel;

    private readonly ConcurrentDictionary<string, ILogger> _areaLoggers =
        new(StringComparer.Ordinal);

    public bool IsEnabled(AvaloniaLogLevel level, string area)
    {
        try
        {
            return level >= _minimumLevel &&
                GetAreaLogger(area).IsEnabled(ToSerilogLevel(level));
        }
        catch
        {
            return false;
        }
    }

    public void Log(
        AvaloniaLogLevel level,
        string area,
        object? source,
        string messageTemplate)
    {
        Log(level, area, source, messageTemplate, []);
    }

    public void Log(
        AvaloniaLogLevel level,
        string area,
        object? source,
        string messageTemplate,
        params object?[] propertyValues)
    {
        try
        {
            var message = Format(messageTemplate, propertyValues);
            var exception = propertyValues
                .OfType<Exception>()
                .FirstOrDefault();

            GetAreaLogger(area).Write(
                ToSerilogLevel(level),
                exception,
                "{AvaloniaMessage} ({AvaloniaSource})",
                message,
                source?.GetType().Name ?? "unknown");
        }
        catch
        {
            // Never let diagnostics break the UI.
        }
    }

    private ILogger GetAreaLogger(string area) =>
        _areaLoggers.GetOrAdd(
            area ?? string.Empty,
            static (name, logger) => logger.ForContext(
                "SourceContext",
                string.IsNullOrEmpty(name) ? "Avalonia" : $"Avalonia.{name}"),
            _logger);

    private static string Format(
        string messageTemplate,
        object?[] propertyValues)
    {
        if (propertyValues.Length == 0)
        {
            return messageTemplate;
        }

        // Avalonia uses named placeholders ("... binding {Property} ..."), not
        // composite numeric ones, so substitute them in order ourselves.
        var result = new StringBuilder(messageTemplate.Length + 32);
        var valueIndex = 0;

        for (var i = 0; i < messageTemplate.Length; i++)
        {
            if (messageTemplate[i] == '{' &&
                valueIndex < propertyValues.Length)
            {
                var closing = messageTemplate.IndexOf('}', i + 1);

                if (closing > i + 1)
                {
                    result.Append(
                        propertyValues[valueIndex]?.ToString() ??
                        "null");

                    valueIndex++;
                    i = closing;

                    continue;
                }
            }

            result.Append(messageTemplate[i]);
        }

        return result.ToString();
    }

    private static SerilogLogLevel ToSerilogLevel(AvaloniaLogLevel level) =>
        level switch
        {
            AvaloniaLogLevel.Verbose => SerilogLogLevel.Verbose,
            AvaloniaLogLevel.Debug => SerilogLogLevel.Debug,
            AvaloniaLogLevel.Information => SerilogLogLevel.Information,
            AvaloniaLogLevel.Warning => SerilogLogLevel.Warning,
            AvaloniaLogLevel.Error => SerilogLogLevel.Error,
            AvaloniaLogLevel.Fatal => SerilogLogLevel.Fatal,
            _ => SerilogLogLevel.Information
        };
}
