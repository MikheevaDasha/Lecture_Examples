using System.Diagnostics.CodeAnalysis;
using LogHub.Model;
using LogHub.Parsing;

namespace LogHub.Tests.Helpers;

/// <summary>
/// Парсер-заглушка: строка вида «уровень:текст», где уровень — число 0–4.
/// Доказывает, что LogProcessor работает с интерфейсом и не знает о формате варианта.
/// </summary>
public sealed class StubParser : ILogParser
{
    public bool TryParse(string line, [NotNullWhen(true)] out LogRecord? record)
    {
        record = null;
        var parts = line.Split(':', 2);
        if (parts.Length != 2 || !int.TryParse(parts[0], out var level) || level < 0 || level > 4)
        {
            return false;
        }

        record = new LogRecord(new DateTime(2026, 1, 1), (Severity)level, parts[1]);
        return true;
    }
}
