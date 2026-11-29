using System.Diagnostics.CodeAnalysis;
using LogHub.Model;

namespace LogHub.Parsing;

/// <summary>Разбирает строку источника в запись. Некорректная строка — штатный случай: возвращается false.</summary>
public interface ILogParser
{
    bool TryParse(string line, [NotNullWhen(true)] out LogRecord? record);
}
