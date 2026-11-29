using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using LogHub.Model;

namespace LogHub.Formatting;

public sealed class JsonFormatter : ILogFormatter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string Name => "json";

    public string Format(LogRecord record)
    {
        var payload = new
        {
            time = record.Timestamp.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            level = record.Severity.ToString().ToUpperInvariant(),
            message = record.Message
        };

        return JsonSerializer.Serialize(payload, Options);
    }
}
