using System.Globalization;

using Serilog.Events;
using Serilog.Formatting;
using Serilog.Parsing;

namespace Tark.Diagnostics;

/// <summary>
/// Renders log events the way Microsoft.Extensions.Logging's default console
/// formatter does:
///
/// <code>
/// info: Category[0]
///       Message
/// System.Exception: ...
/// </code>
///
/// The file sink adds a timestamp after the indentation (MEL's
/// <c>TimestampFormat</c> option); the console stays as close to MEL's defaults
/// as possible.
/// </summary>
public sealed class MelLogEventFormatter(
    bool includeTimestamp,
    bool useColors = false) : ITextFormatter
{
    private const string Indent = "      ";
    private const string ResetColor = "\x1b[0m";

    public void Format(LogEvent logEvent, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(logEvent);
        ArgumentNullException.ThrowIfNull(output);

        if (useColors)
        {
            output.Write(GetLevelColor(logEvent.Level));
        }

        output.Write(GetLevelText(logEvent.Level));

        if (useColors)
        {
            output.Write(ResetColor);
        }

        output.Write(": ");
        output.Write(GetSourceContext(logEvent));
        output.Write("[0]");
        output.WriteLine();

        output.Write(Indent);

        if (includeTimestamp)
        {
            output.Write(logEvent.Timestamp.ToString(
                "yyyy-MM-dd HH:mm:ss.fff zzz",
                CultureInfo.InvariantCulture));
            output.Write(' ');
        }

        output.Write(RenderMessage(logEvent));
        output.WriteLine();

        if (logEvent.Exception is { } exception)
        {
            output.WriteLine(exception.ToString());
        }
    }

    /// <summary>
    /// Renders the message the way MEL's formatter does: string values appear
    /// verbatim, without Serilog's default surrounding quotes.
    /// </summary>
    private static string RenderMessage(LogEvent logEvent)
    {
        var writer = new StringWriter(CultureInfo.InvariantCulture);

        foreach (var token in logEvent.MessageTemplate.Tokens)
        {
            switch (token)
            {
                case TextToken text:
                    writer.Write(text.Text);
                    break;

                case PropertyToken property
                    when logEvent.Properties.TryGetValue(
                        property.PropertyName,
                        out var value):
                    RenderValue(writer, value, property.Format);
                    break;

                case PropertyToken property:
                    writer.Write('{');
                    writer.Write(property.PropertyName);
                    writer.Write('}');
                    break;
            }
        }

        writer.Flush();

        return writer.ToString();
    }

    /// <summary>
    /// MEL renders string values verbatim; Serilog would quote them. Structures
    /// and sequences are rendered recursively so nested strings stay unquoted too.
    /// </summary>
    private static void RenderValue(
        TextWriter output,
        LogEventPropertyValue value,
        string? format)
    {
        switch (value)
        {
            case ScalarValue { Value: string text }:
                output.Write(text);
                return;

            case SequenceValue sequence:
                output.Write('[');

                var elementDelimiter = string.Empty;

                foreach (var element in sequence.Elements)
                {
                    output.Write(elementDelimiter);
                    RenderValue(output, element, null);
                    elementDelimiter = ", ";
                }

                output.Write(']');
                return;

            case StructureValue structure:
                output.Write('{');

                var propertyDelimiter = string.Empty;

                foreach (var property in structure.Properties)
                {
                    output.Write(propertyDelimiter);
                    output.Write(property.Name);
                    output.Write(": ");
                    RenderValue(output, property.Value, null);
                    propertyDelimiter = ", ";
                }

                output.Write('}');
                return;

            default:
                value.Render(output, format, CultureInfo.InvariantCulture);
                return;
        }
    }

    /// <summary>
    /// ANSI equivalents of MEL's console colors (Gray, DarkGreen, Yellow,
    /// DarkRed, White-on-DarkRed).
    /// </summary>
    private static string GetLevelColor(LogEventLevel level) => level switch
    {
        LogEventLevel.Verbose => "\x1b[37m",
        LogEventLevel.Debug => "\x1b[37m",
        LogEventLevel.Information => "\x1b[32m",
        LogEventLevel.Warning => "\x1b[93m",
        LogEventLevel.Error => "\x1b[31m",
        LogEventLevel.Fatal => "\x1b[97;41m",
        _ => string.Empty
    };

    private static string GetLevelText(LogEventLevel level) => level switch
    {
        LogEventLevel.Verbose => "trce",
        LogEventLevel.Debug => "dbug",
        LogEventLevel.Information => "info",
        LogEventLevel.Warning => "warn",
        LogEventLevel.Error => "fail",
        LogEventLevel.Fatal => "crit",
        _ => "info"
    };

    private static string GetSourceContext(LogEvent logEvent)
    {
        if (logEvent.Properties.TryGetValue("SourceContext", out var value) &&
            value is ScalarValue { Value: string sourceContext } &&
            !string.IsNullOrWhiteSpace(sourceContext))
        {
            return sourceContext;
        }

        return "Tark";
    }
}
