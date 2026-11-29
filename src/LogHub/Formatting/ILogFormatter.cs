using LogHub.Model;

namespace LogHub.Formatting;

/// <summary>Превращает запись в текст. Name — имя, по которому форматтер выбирается в конфигурации.</summary>
public interface ILogFormatter
{
    string Name { get; }

    string Format(LogRecord record);
}
