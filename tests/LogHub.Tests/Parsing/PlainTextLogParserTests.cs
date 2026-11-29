using LogHub.Model;
using LogHub.Parsing;

namespace LogHub.Tests.Parsing;

public class PlainTextLogParserTests
{
    private readonly PlainTextLogParser _parser = new();

    private LogRecord ParseOk(string line)
    {
        var ok = _parser.TryParse(line, out var record);
        Assert.True(ok, $"Строка должна разбираться: «{line}»");
        return record!;
    }

    [Theory]
    [InlineData("DEBUG", Severity.Debug)]
    [InlineData("INFO", Severity.Info)]
    [InlineData("WARNING", Severity.Warning)]
    [InlineData("WARN", Severity.Warning)]
    [InlineData("ERROR", Severity.Error)]
    [InlineData("CRITICAL", Severity.Critical)]
    [InlineData("error", Severity.Error)]
    [InlineData("Info", Severity.Info)]
    public void TryParse_RecognizesSeverity(string level, Severity expected)
    {
        var record = ParseOk($"[2026-11-26 10:00:04] {level} Сообщение");

        Assert.Equal(expected, record.Severity);
    }

    [Fact]
    public void TryParse_ParsesTimestampAndKeepsMessageWithSpaces()
    {
        var record = ParseOk("[2026-11-26 10:00:04] INFO Диск заполнен на 91% #1");

        Assert.Equal(new DateTime(2026, 11, 26, 10, 0, 4), record.Timestamp);
        Assert.Equal("Диск заполнен на 91% #1", record.Message);
    }

    [Fact]
    public void TryParse_IgnoresTrailingCarriageReturn()
    {
        var record = ParseOk("[2026-11-26 10:00:04] INFO текст\r");

        Assert.Equal("текст", record.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("запись без скобок INFO сообщение")]
    [InlineData("[2026-13-45 10:00:00] INFO невозможная дата")]
    [InlineData("[26.11.2026 10:00:00] INFO чужой формат даты")]
    [InlineData("[2026-11-26 10:00:00] FATAL неизвестный уровень")]
    [InlineData("[2026-11-26 10:00:00] INFO")]
    [InlineData("    at LogHub.Processing.LogProcessor.Process() in LogProcessor.cs:line 14")]
    public void TryParse_RejectsBadLines(string line)
    {
        var ok = _parser.TryParse(line, out var record);

        Assert.False(ok);
        Assert.Null(record);
    }
}
