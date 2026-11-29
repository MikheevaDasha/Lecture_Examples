using LogHub.Config;

namespace LogHub.Sinks;

/// <summary>Выбор приёмника по имени из конфигурации. Заменяет исходный switch по типу приёмника.</summary>
public sealed class SinkRegistry
{
    private readonly Dictionary<string, ILogSinkFactory> _byName;

    public SinkRegistry(IEnumerable<ILogSinkFactory> factories)
    {
        _byName = factories.ToDictionary(f => f.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<string> Names => _byName.Keys;

    public ILogSink Create(LogHubConfig config)
    {
        if (_byName.TryGetValue(config.Sink, out var factory))
        {
            return factory.Create(config);
        }

        throw new ConfigurationException(
            $"Неизвестный приёмник «{config.Sink}». Доступные: {string.Join(", ", _byName.Keys.Order(StringComparer.Ordinal))}.");
    }
}
