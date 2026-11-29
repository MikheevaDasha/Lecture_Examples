using LogHub.Config;

namespace LogHub.Formatting;

/// <summary>Выбор форматтера по имени из конфигурации.</summary>
public sealed class FormatterRegistry
{
    private readonly Dictionary<string, ILogFormatter> _byName;

    public FormatterRegistry(IEnumerable<ILogFormatter> formatters)
    {
        _byName = formatters.ToDictionary(f => f.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<string> Names => _byName.Keys;

    public ILogFormatter Get(string name)
    {
        if (_byName.TryGetValue(name, out var formatter))
        {
            return formatter;
        }

        throw new ConfigurationException(
            $"Неизвестный формат «{name}». Доступные: {string.Join(", ", _byName.Keys.Order(StringComparer.Ordinal))}.");
    }
}
