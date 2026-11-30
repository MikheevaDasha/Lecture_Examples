using System.Collections.Concurrent;
namespace LogHub.Config;

public sealed class ClassicConfigService : IConfigService
{
    private static readonly object Padlock = new();
    private static volatile ClassicConfigService? _instance;
    private readonly ConcurrentDictionary<string, string> _values = new();

    private ClassicConfigService() { }

    public static ClassicConfigService Instance()
    {
        if (_instance is null)
        {
            lock (Padlock)
            {
                _instance ??= new ClassicConfigService();
            }
        }
        return _instance;
    }

    public string? GetValue(string key) => _values.TryGetValue(key, out var v) ? v : null;
    public void SetValue(string key, string value) => _values[key] = value;
}