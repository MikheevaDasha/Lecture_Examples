using System.Globalization;
using LogHub.Model;

namespace LogHub.Formatting;

public sealed class PlainFormatter : ILogFormatter
{
    public string Name => "plain";

    public string Format(LogRecord record)
    {
        var time = record.Timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        return $"[{time}] {record.Severity.ToString().ToUpperInvariant()} {record.Message}";
    }
}
