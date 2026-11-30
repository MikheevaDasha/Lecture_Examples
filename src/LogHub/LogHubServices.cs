using Microsoft.Extensions.DependencyInjection;
using LogHub.Config;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;

namespace LogHub;

public static class LogHubServices
{
    public static IServiceCollection AddLogHub(this IServiceCollection services)
    {
        // Singleton: настройки одни на запуск. Используем обычный ConfigService!
        services.AddSingleton<IConfigService, ConfigService>();

        // Фабрики приёмников и форматтеры (находим через ваш старый PluginCatalog)
        var sinkFactories = PluginCatalog.Discover<ILogSinkFactory>();
        var formatters = PluginCatalog.Discover<ILogFormatter>();
        
        foreach (var factory in sinkFactories) services.AddSingleton(factory);
        foreach (var formatter in formatters) services.AddSingleton(formatter);
        
        services.AddSingleton<SinkRegistry>();
        services.AddSingleton<FormatterRegistry>();

        // Transient: лёгкие объекты без состояния
        services.AddTransient<ILogParser, PlainTextLogParser>();
        // УБРАЛИ регистрацию ILogFilter, так как она создается внутри фабрики
        services.AddTransient<ILogProcessorFactory, LogProcessorFactory>();
        services.AddTransient<LogHubApp>();

        return services;
    }
}