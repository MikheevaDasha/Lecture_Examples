using LogHub.Config;
using LogHub.Model;

namespace LogHub.Tests.Config;

public class LogHubConfigTests
{
    [Fact]
    public void Parse_EmptyInput_GivesDefaults()
    {
        var config = LogHubConfig.Parse(Array.Empty<string>());

        Assert.Equal("console", config.Sink);
        Assert.Equal("plain", config.Format);
        Assert.Equal(Severity.Debug, config.MinSeverity);
        Assert.Equal(3, config.MaxBackups);
    }

    [Fact]
    public void Parse_ReadsAllKeys()
    {
        var config = LogHubConfig.Parse(new[]
        {
            "sink=file",
            "format=json",
            "minSeverity=Warning",
            "path=out/app.log",
            "maxFileBytes=2048",
            "maxBackups=5"
        });

        Assert.Equal("file", config.Sink);
        Assert.Equal("json", config.Format);
        Assert.Equal(Severity.Warning, config.MinSeverity);
        Assert.Equal("out/app.log", config.OutputPath);
        Assert.Equal(2048, config.MaxFileBytes);
        Assert.Equal(5, config.MaxBackups);
    }

    [Fact]
    public void Parse_IgnoresCommentsAndBlankLines_AndKeysAreCaseInsensitive()
    {
        var config = LogHubConfig.Parse(new[] { "# комментарий", "", "   ", "SINK = file" });

        Assert.Equal("file", config.Sink);
    }

    [Theory]
    [InlineData("sink")]
    [InlineData("=console")]
    [InlineData("sink=")]
    [InlineData("colour=red")]
    [InlineData("minSeverity=Fatal")]
    [InlineData("minSeverity=7")]
    [InlineData("maxFileBytes=0")]
    [InlineData("maxFileBytes=abc")]
    [InlineData("maxBackups=-1")]
    public void Parse_InvalidLine_ThrowsConfigurationException(string line)
    {
        Assert.Throws<ConfigurationException>(() => LogHubConfig.Parse(new[] { line }));
    }
}
