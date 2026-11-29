using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using LogHub.Model;

namespace LogHub.Parsing;

/// <summary>Формат варианта 1: «[2026-11-26 10:00:04] INFO сообщение».</summary>
public sealed partial class PlainTextLogParser : ILogParser
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss";

    [GeneratedRegex(@"^\[(?<ts>[^\]]+)\]\s+(?<level>[A-Za-z]+)\s+(?<msg>\S.*)$")]
    private static partial Regex LinePattern();

    public bool TryParse(string line, [NotNullWhen(true)] out LogRecord? record)
    {
        record = null;

        var match = LinePattern().Match(line.Trim());
        if (!match.Success)
        {
            return false;
        }

        if (!DateTime.TryParseExact(
                match.Groups["ts"].Value,
                TimestampFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp))
        {
            return false;
        }

        if (!TryParseSeverity(match.Groups["level"].Value, out var severity))
        {
            return false;
        }

        record = new LogRecord(timestamp, severity, match.Groups["msg"].Value);
        return true;
    }

    // WARN принят как синоним WARNING (допущение: в варианте не оговорено).
    private static bool TryParseSeverity(string text, out Severity severity)
    {
        switch (text.ToUpperInvariant())
        {
            case "DEBUG":
                severity = Severity.Debug;
                return true;
            case "INFO":
                severity = Severity.Info;
                return true;
            case "WARN":
            case "WARNING":
                severity = Severity.Warning;
                return true;
            case "ERROR":
                severity = Severity.Error;
                return true;
            case "CRITICAL":
                severity = Severity.Critical;
                return true;
            default:
                severity = Severity.Debug;
                return false;
        }
    }
}
