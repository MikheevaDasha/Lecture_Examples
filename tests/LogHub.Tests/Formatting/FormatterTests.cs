using System.Text.Json;
using LogHub.Config;
using LogHub.Formatting;
using LogHub.Model;
using LogHub.Processing;

namespace LogHub.Tests.Formatting;

public class FormatterTests
{
    private static readonly LogRecord Sample =
        new(new DateTime(2026, 11, 26, 10, 0, 4), Severity.Warning, "Диск заполнен");

    [Fact]
    public void PlainFormatter_UsesVariantOneLayout()
    {
        Assert.Equal("[2026-11-26 10:00:04] WARNING Диск заполнен", new PlainFormatter().Format(Sample));
    }

    [Fact]
    public void MessageOnlyFormatter_ReturnsMessage()
    {
        Assert.Equal("Диск заполнен", new MessageOnlyFormatter().Format(Sample));
    }

    [Fact]
    public void JsonFormatter_ProducesValidJsonWithAllFields()
    {
        using var document = JsonDocument.Parse(new JsonFormatter().Format(Sample));
        var root = document.RootElement;

        Assert.Equal("2026-11-26T10:00:04", root.GetProperty("time").GetString());
        Assert.Equal("WARNING", root.GetProperty("level").GetString());
        Assert.Equal("Диск заполнен", root.GetProperty("message").GetString());
    }

    [Fact]
    public void Registry_FindsFormatterByNameIgnoringCase()
    {
        var registry = new FormatterRegistry(PluginCatalog.Discover<ILogFormatter>());

        Assert.IsType<JsonFormatter>(registry.Get("JSON"));
    }

    [Fact]
    public void Registry_UnknownName_ThrowsAndListsAvailableNames()
    {
        var registry = new FormatterRegistry(PluginCatalog.Discover<ILogFormatter>());

        var ex = Assert.Throws<ConfigurationException>(() => registry.Get("xml"));

        Assert.Contains("json", ex.Message);
        Assert.Contains("plain", ex.Message);
    }
}
