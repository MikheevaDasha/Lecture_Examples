using LogHub.Model;
using LogHub.Sinks;
using LogHub.Tests.Helpers;

namespace LogHub.Tests.Sinks;

public class ConsoleSinkTests
{
    private static LogRecord Record(string message) => new(new DateTime(2026, 1, 1), Severity.Info, message);

    [Fact]
    public void Write_SendsFormattedTextToConsole()
    {
        var console = new RecordingConsole();
        using var sink = new ConsoleSink(console);

        sink.Write(Record("исходное"), "готовый текст");

        Assert.Equal("готовый текст", Assert.Single(console.Lines));
    }

    [Fact]
    public void Write_KeepsOrderOfRecords()
    {
        var console = new RecordingConsole();
        using var sink = new ConsoleSink(console);

        sink.Write(Record("a"), "первая");
        sink.Write(Record("b"), "вторая");

        Assert.Equal(new[] { "первая", "вторая" }, console.Lines);
    }
}
