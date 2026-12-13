using System.Collections.Concurrent;

using Avalonia.Logging;

using Serilog;
using Serilog.Parsing;

using AvaloniaLogLevel = Avalonia.Logging.LogEventLevel;
using SerilogLogLevel = Serilog.Events.LogEventLevel;

namespace Tark.Diagnostics;

internal sealed class AvaloniaSerilogSink(ILogger logger, AvaloniaLogLevel minimumLevel) : ILogSink
{
    private static readonly MessageTemplateParser Parser = new();
    private readonly ConcurrentDictionary<string, ILogger> _areas = new(StringComparer.Ordinal);

    public bool IsEnabled(AvaloniaLogLevel level, string area) =>
        level >= minimumLevel && GetAreaLogger(area).IsEnabled(ToSerilogLevel(level));

    public void Log(AvaloniaLogLevel level, string area, object? source, string messageTemplate) =>
        Log(level, area, source, messageTemplate, []);

    public void Log(AvaloniaLogLevel level, string area, object? source, string messageTemplate,
        params object?[] propertyValues)
    {
        if (!IsEnabled(level, area))
            return;

        var exception = Array.Find(propertyValues, static value => value is Exception) as Exception;
        // A trailing exception can be separate from the template's named arguments.
        if (exception is not null && ReferenceEquals(propertyValues[^1], exception) &&
            Parser.Parse(messageTemplate).Tokens.Count(static token => token is PropertyToken) == propertyValues.Length - 1)
            propertyValues = propertyValues[..^1];

        GetAreaLogger(area)
            .ForContext("AvaloniaSource", source?.GetType().Name ?? "unknown")
            .Write(ToSerilogLevel(level), exception, messageTemplate, propertyValues);
    }

    private ILogger GetAreaLogger(string area) =>
        _areas.GetOrAdd(area ?? string.Empty, static (name, parent) =>
            parent.ForContext("SourceContext", name.Length == 0 ? "Avalonia" : $"Avalonia.{name}"), logger);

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
