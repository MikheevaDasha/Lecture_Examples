using LogHub.Model;
using LogHub.Sinks;

namespace LogHub.Tests.Helpers;

public sealed record WrittenItem(LogRecord Record, string Text);

/// <summary>Приёмник-заглушка: запоминает всё, что в него записали.</summary>
public sealed class FakeSink : ILogSink
{
    public List<WrittenItem> Items { get; } = new();

    public bool Disposed { get; private set; }

    public void Write(LogRecord record, string text) => Items.Add(new WrittenItem(record, text));

    public void Dispose() => Disposed = true;
}
