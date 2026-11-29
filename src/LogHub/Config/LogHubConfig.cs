using System.Globalization;
using LogHub.Model;

namespace LogHub.Config;

/// <summary>Настройки LogHub. Читается из строк вида «ключ=значение».</summary>
public sealed class LogHubConfig
{
    public string Sink { get; init; } = "console";

    public string Format { get; init; } = "plain";

    public Severity MinSeverity { get; init; } = Severity.Debug;

    public string OutputPath { get; init; } = "loghub.out.log";

    public long MaxFileBytes { get; init; } = 1_048_576;

    public int MaxBackups { get; init; } = 3;

    public static LogHubConfig Parse(IEnumerable<string> lines)
    {
        var sink = "console";
        var format = "plain";
        var minSeverity = Severity.Debug;
        var path = "loghub.out.log";
        long maxBytes = 1_048_576;
        var maxBackups = 3;

        var number = 0;
        foreach (var raw in lines)
        {
            number++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var eq = line.IndexOf('=');
            if (eq <= 0)
            {
                throw new ConfigurationException($"Строка {number}: ожидается «ключ=значение», получено «{line}».");
            }

            var key = line[..eq].Trim().ToLowerInvariant();
            var value = line[(eq + 1)..].Trim();
            if (value.Length == 0)
            {
                throw new ConfigurationException($"Строка {number}: у ключа «{key}» пустое значение.");
            }

            switch (key)
            {
                case "sink":
                    sink = value;
                    break;
                case "format":
                    format = value;
                    break;
                case "minseverity":
                    minSeverity = ParseSeverity(value, number);
                    break;
                case "path":
                    path = value;
                    break;
                case "maxfilebytes":
                    maxBytes = ParsePositive(value, key, number);
                    break;
                case "maxbackups":
                    maxBackups = (int)Math.Min(ParsePositive(value, key, number), int.MaxValue);
                    break;
                default:
                    throw new ConfigurationException($"Строка {number}: неизвестный ключ «{key}».");
            }
        }

        return new LogHubConfig
        {
            Sink = sink,
            Format = format,
            MinSeverity = minSeverity,
            OutputPath = path,
            MaxFileBytes = maxBytes,
            MaxBackups = maxBackups
        };
    }

    private static Severity ParseSeverity(string value, int number)
    {
        if (Enum.TryParse<Severity>(value, ignoreCase: true, out var severity) && Enum.IsDefined(severity))
        {
            return severity;
        }

        throw new ConfigurationException(
            $"Строка {number}: неизвестный уровень «{value}». Допустимо: {string.Join(", ", Enum.GetNames<Severity>())}.");
    }

    private static long ParsePositive(string value, string key, int number)
    {
        if (long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result > 0)
        {
            return result;
        }

        throw new ConfigurationException($"Строка {number}: «{key}» должно быть положительным целым числом, получено «{value}».");
    }
}
