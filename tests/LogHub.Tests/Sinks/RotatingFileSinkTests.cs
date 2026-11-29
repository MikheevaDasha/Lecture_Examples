using LogHub.Model;
using LogHub.Sinks;
using LogHub.Tests.Helpers;

namespace LogHub.Tests.Sinks;

public class RotatingFileSinkTests
{
    private const string Path = "app.log";

    private static readonly LogRecord Any = new(new DateTime(2026, 1, 1), Severity.Info, "x");

    [Fact]
    public void Write_UnderLimit_AppendsWithoutRotation()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, Path, maxBytes: 100, maxBackups: 3);

        sink.Write(Any, "первая");
        sink.Write(Any, "вторая");

        Assert.Equal("первая\nвторая\n", store.Read(Path));
        Assert.False(store.Exists("app.log.1"));
    }

    [Fact]
    public void Write_OverLimit_MovesCurrentFileToFirstBackup()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, Path, maxBytes: 25, maxBackups: 3);

        sink.Write(Any, "1234567890"); // 11 байт
        sink.Write(Any, "abcdefghij"); // 22 байта
        sink.Write(Any, "KLMNOPQRST"); // 33 > 25 → ротация

        Assert.Equal("KLMNOPQRST\n", store.Read(Path));
        Assert.Equal("1234567890\nabcdefghij\n", store.Read("app.log.1"));
    }

    [Fact]
    public void Write_KeepsOnlyConfiguredNumberOfBackups_OldestIsDropped()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, Path, maxBytes: 7, maxBackups: 2);

        for (var i = 1; i <= 5; i++)
        {
            sink.Write(Any, $"line-{i}"); // 7 байт вместе с переводом строки
        }

        Assert.Equal("line-5\n", store.Read(Path));
        Assert.Equal("line-4\n", store.Read("app.log.1"));
        Assert.Equal("line-3\n", store.Read("app.log.2"));
        Assert.False(store.Exists("app.log.3"));
    }

    [Fact]
    public void Write_CountsBytesNotCharacters()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, Path, maxBytes: 20, maxBackups: 3);

        sink.Write(Any, "ёёёёёё"); // 6 символов = 12 байт + перевод строки = 13
        sink.Write(Any, "ёёёёёё"); // 26 байт > 20, хотя символов всего 14

        Assert.True(store.Exists("app.log.1"));
    }

    [Fact]
    public void Write_RecordLargerThanLimit_GoesToEmptyFileWithoutRotation()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, Path, maxBytes: 5, maxBackups: 3);

        sink.Write(Any, "очень длинная запись");

        Assert.True(store.Exists(Path));
        Assert.False(store.Exists("app.log.1"));
    }

    [Fact]
    public void Write_AfterOversizedRecord_NextWriteRotatesOnce()
    {
        var store = new InMemoryFileStore();
        using var sink = new RotatingFileSink(store, Path, maxBytes: 5, maxBackups: 3);

        sink.Write(Any, "очень длинная запись");
        sink.Write(Any, "ещё");

        Assert.Equal("очень длинная запись\n", store.Read("app.log.1"));
        Assert.Equal("ещё\n", store.Read(Path));
        Assert.False(store.Exists("app.log.2"));
    }

    [Theory]
    [InlineData(0L, 1)]
    [InlineData(-5L, 1)]
    [InlineData(100L, 0)]
    [InlineData(100L, -1)]
    public void Constructor_InvalidLimits_Throw(long maxBytes, int maxBackups)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RotatingFileSink(new InMemoryFileStore(), Path, maxBytes, maxBackups));
    }

    [Fact]
    public void Constructor_EmptyPath_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => new RotatingFileSink(new InMemoryFileStore(), " ", 100, 3));
    }
}
