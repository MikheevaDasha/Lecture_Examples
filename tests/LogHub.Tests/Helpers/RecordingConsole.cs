using LogHub.Infrastructure;

namespace LogHub.Tests.Helpers;

/// <summary>Записывающая заглушка консоли.</summary>
public sealed class RecordingConsole : IConsoleOutput
{
    public List<string> Lines { get; } = new();

    public void WriteLine(string text) => Lines.Add(text);
}
