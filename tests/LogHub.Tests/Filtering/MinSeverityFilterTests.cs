using LogHub.Filtering;
using LogHub.Model;

namespace LogHub.Tests.Filtering;

public class MinSeverityFilterTests
{
    [Theory]
    [InlineData(Severity.Info, Severity.Debug, false)]
    [InlineData(Severity.Info, Severity.Info, true)]
    [InlineData(Severity.Info, Severity.Critical, true)]
    [InlineData(Severity.Error, Severity.Warning, false)]
    [InlineData(Severity.Error, Severity.Error, true)]
    [InlineData(Severity.Debug, Severity.Debug, true)]
    public void Accepts_ComparesSeverityWithMinimum(Severity min, Severity actual, bool expected)
    {
        var filter = new MinSeverityFilter(min);
        var record = new LogRecord(new DateTime(2026, 1, 1), actual, "x");

        Assert.Equal(expected, filter.Accepts(record));
    }
}
