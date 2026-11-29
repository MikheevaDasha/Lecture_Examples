using System.Text;
using LogHub.Infrastructure;

namespace LogHub.Tests.Helpers;

/// <summary>Файловая система в памяти: тесты ротации не трогают диск.</summary>
public sealed class InMemoryFileStore : ILogFileStore
{
    private readonly Dictionary<string, string> _files = new();

    public long Length(string path) =>
        _files.TryGetValue(path, out var content) ? Encoding.UTF8.GetByteCount(content) : 0;

    public bool Exists(string path) => _files.ContainsKey(path);

    public void Append(string path, string text) =>
        _files[path] = (_files.TryGetValue(path, out var content) ? content : string.Empty) + text;

    public void Delete(string path) => _files.Remove(path);

    public void Move(string from, string to)
    {
        _files[to] = _files[from];
        _files.Remove(from);
    }

    public string Read(string path) => _files[path];
}
