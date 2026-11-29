using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Model;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;
using LogHub.Tests.Helpers;

namespace LogHub.Tests.Processing;

public class LogProcessorTests
{
    private static readonly string[] MixedLines =
    {
        "[2026-11-26 10:00:00] DEBUG отладка",
        "[2026-11-26 10:00:01] INFO информация",
        "[2026-11-26 10:00:02] WARNING предупреждение",
        "[2026-11-26 10:00:03] ERROR ошибка",
        "[2026-11-26 10:00:04] CRITICAL авария",
        "",
        "это не запись лога",
        "[2026-13-45 10:00:00] INFO невозможная дата"
    };

    private static LogProcessor Create(FakeSink sink, params ILogFilter[] filters) =>
        new(new PlainTextLogParser(), filters, new PlainFormatter(), sink);

    [Fact]
    public void Process_NoFilters_WritesAllValidAndSkipsBadLines()
    {
        var sink = new FakeSink();

        var result = Create(sink).Process(MixedLines);

        Assert.Equal(5, result.Written);
        Assert.Equal(3, result.Skipped);
        Assert.Equal(5, sink.Items.Count);
    }

    [Fact]
    public void Process_MinSeverityFilter_FilteredRecordsCountAsSkipped()
    {
        var sink = new FakeSink();

        var result = Create(sink, new MinSeverityFilter(Severity.Warning)).Process(MixedLines);

        Assert.Equal(3, result.Written);
        Assert.Equal(5, result.Skipped);
    }

    [Fact]
    public void Process_RecordMustPassAllFilters()
    {
        var sink = new FakeSink();
        var processor = Create(
            sink,
            new MinSeverityFilter(Severity.Info),
            new MinSeverityFilter(Severity.Error));

        var result = processor.Process(MixedLines);

        Assert.Equal(2, result.Written);
    }

    [Fact]
    public void Process_PassesFormattedTextToSink()
    {
        var sink = new FakeSink();

        Create(sink).Process(new[] { "[2026-11-26 10:00:01] INFO информация" });

        var item = Assert.Single(sink.Items);
        Assert.Equal("[2026-11-26 10:00:01] INFO информация", item.Text);
        Assert.Equal(Severity.Info, item.Record.Severity);
    }

    [Fact]
    public void Process_PreservesOrderOfRecords()
    {
        var sink = new FakeSink();

        Create(sink).Process(MixedLines);

        var messages = sink.Items.Select(i => i.Record.Message).ToArray();
        Assert.Equal(new[] { "отладка", "информация", "предупреждение", "ошибка", "авария" }, messages);
    }

    [Fact]
    public void Process_EmptyInput_ReturnsZeroCounters()
    {
        var sink = new FakeSink();

        var result = Create(sink).Process(Array.Empty<string>());

        Assert.Equal(0, result.Written);
        Assert.Equal(0, result.Skipped);
        Assert.Empty(sink.Items);
    }

    [Fact]
    public void Process_WorksWithAnyParserImplementation()
    {
        var sink = new FakeSink();
        var processor = new LogProcessor(new StubParser(), Array.Empty<ILogFilter>(), new MessageOnlyFormatter(), sink);

        var result = processor.Process(new[] { "3:сбой", "мусор", "9:неверный уровень" });

        Assert.Equal(1, result.Written);
        Assert.Equal(2, result.Skipped);
        Assert.Equal("сбой", Assert.Single(sink.Items).Text);
    }

    [Fact]
    public void Process_WorksWithAnyFormatterImplementation()
    {
        var sink = new FakeSink();
        var processor = new LogProcessor(new PlainTextLogParser(), Array.Empty<ILogFilter>(), new JsonFormatter(), sink);

        processor.Process(new[] { "[2026-11-26 10:00:01] INFO информация" });

        Assert.StartsWith("{", Assert.Single(sink.Items).Text);
    }

    [Fact]
    public void Process_WithRotatingFileSink_RoutesRecordsToFileAndRotates()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, "out.log", maxBytes: 100, maxBackups: 2);
        var processor = new LogProcessor(
            new PlainTextLogParser(),
            new ILogFilter[] { new MinSeverityFilter(Severity.Info) },
            new PlainFormatter(),
            sink);

        var result = processor.Process(MixedLines);

        Assert.Equal(4, result.Written);
        Assert.True(store.Exists("out.log"));
        Assert.True(store.Exists("out.log.1"));
    }

    [Fact]
    public void Process_WithConsoleSink_RoutesRecordsToConsole()
    {
        var console = new RecordingConsole();
        using var sink = new ConsoleSink(console);
        var processor = new LogProcessor(new PlainTextLogParser(), Array.Empty<ILogFilter>(), new MessageOnlyFormatter(), sink);

        processor.Process(MixedLines);

        Assert.Equal(5, console.Lines.Count);
        Assert.Equal("отладка", console.Lines[0]);
    }
}
