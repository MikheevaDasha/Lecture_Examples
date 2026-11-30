using System.Collections.Concurrent;

namespace LogHub.Config;

public class ConfigService : IConfigService
{
    private readonly ConcurrentDictionary<string, string> _values = new();

    public string? GetValue(string key) => _values.TryGetValue(key, out var v) ? v : null;
    public void SetValue(string key, string value) => _values[key] = value;
}