using System.Text;
using LogHub.Config;
using LogHub.Infrastructure;
using LogHub.Model;

namespace LogHub.Sinks;

/// <summary>
/// Запись в файл с ротацией по размеру (особое требование варианта 1).
/// Копии: path.1 … path.N, самая старая удаляется. Размер считается в байтах UTF-8.
/// </summary>
public sealed class RotatingFileSink : ILogSink
{
    private const string LineEnd = "\n";

    private readonly ILogFileStore _store;
    private readonly string _path;
    private readonly long _maxBytes;
    private readonly int _maxBackups;

    public RotatingFileSink(ILogFileStore store, string path, long maxBytes, int maxBackups)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к файлу не задан.", nameof(path));
        }

        if (maxBytes < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxBytes), "Лимит размера должен быть положительным.");
        }

        if (maxBackups < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxBackups), "Нужна хотя бы одна копия.");
        }

        _store = store;
        _path = path;
        _maxBytes = maxBytes;
        _maxBackups = maxBackups;
    }

    public void Write(LogRecord record, string text)
    {
        var line = text + LineEnd;
        var size = _store.Length(_path);

        // size > 0: запись больше лимита не вызывает ротацию пустого файла
        if (size > 0 && size + Encoding.UTF8.GetByteCount(line) > _maxBytes)
        {
            Rotate();
        }

        _store.Append(_path, line);
    }

    public void Dispose()
    {
    }

    private void Rotate()
    {
        var oldest = Backup(_maxBackups);
        if (_store.Exists(oldest))
        {
            _store.Delete(oldest);
        }

        for (var i = _maxBackups - 1; i >= 1; i--)
        {
            if (_store.Exists(Backup(i)))
            {
                _store.Move(Backup(i), Backup(i + 1));
            }
        }

        _store.Move(_path, Backup(1));
    }

    private string Backup(int index) => $"{_path}.{index}";
}

public sealed class FileSinkFactory : ILogSinkFactory
{
    public string Name => "file";

    public ILogSink Create(LogHubConfig config) =>
        new RotatingFileSink(new DiskLogFileStore(), config.OutputPath, config.MaxFileBytes, config.MaxBackups);
}
