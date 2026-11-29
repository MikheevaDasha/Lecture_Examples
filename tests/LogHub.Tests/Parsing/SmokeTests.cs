using LogHub.Processing;

namespace LogHub.Tests.Parsing;

public class SmokeTests
{
    [Fact]
    public void TestProject_IsConnectedToLogHub()
    {
        Assert.Equal("LogHub", typeof(LogProcessor).Assembly.GetName().Name);
    }
}
