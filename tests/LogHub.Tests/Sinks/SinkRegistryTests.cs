using LogHub.Config;
using LogHub.Sinks;
using LogHub.Tests.Helpers;
using LogHub.Processing;

namespace LogHub.Tests.Sinks;

public class SinkRegistryTests
{
    /// <summary>Фабрика, которой нет в основной сборке: так выглядит «новый приёмник».</summary>
    private sealed class FakeSinkFactory : ILogSinkFactory
    {
        public string Name => "fake";

        public ILogSink Create(LogHubConfig config) => new FakeSink();
    }

    [Fact]
    public void PluginCatalog_FindsAllBuiltInSinkFactories()
    {
        var names = PluginCatalog.Discover<ILogSinkFactory>().Select(f => f.Name).Order().ToArray();

        Assert.Equal(new[] { "console", "file", "telegram" }, names);
    }

    [Fact]
    public void Create_SelectsFactoryByNameFromConfig()
    {
        var registry = new SinkRegistry(PluginCatalog.Discover<ILogSinkFactory>());

        using var sink = registry.Create(new LogHubConfig { Sink = "console" });

        Assert.IsType<ConsoleSink>(sink);
    }

    [Fact]
    public void Create_NameIsCaseInsensitive()
    {
        var registry = new SinkRegistry(PluginCatalog.Discover<ILogSinkFactory>());

        using var sink = registry.Create(new LogHubConfig { Sink = "CONSOLE" });

        Assert.IsType<ConsoleSink>(sink);
    }

    [Fact]
    public void Create_UnknownSink_ThrowsAndListsAvailableNames()
    {
        var registry = new SinkRegistry(PluginCatalog.Discover<ILogSinkFactory>());

        var ex = Assert.Throws<ConfigurationException>(() => registry.Create(new LogHubConfig { Sink = "ftp" }));

        Assert.Contains("console", ex.Message);
        Assert.Contains("file", ex.Message);
    }

    [Fact]
    public void NewSink_IsAddedWithoutChangingExistingCode()
    {
        var factories = PluginCatalog.Discover<ILogSinkFactory>().Append(new FakeSinkFactory());
        var registry = new SinkRegistry(factories);

        using var sink = registry.Create(new LogHubConfig { Sink = "fake" });

        Assert.IsType<FakeSink>(sink);
    }
}
