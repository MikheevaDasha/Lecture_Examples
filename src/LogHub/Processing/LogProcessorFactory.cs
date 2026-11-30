using LogHub.Config;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Sinks;

namespace LogHub.Processing;

public interface ILogProcessorFactory
{
    LogProcessor Create(LogHubConfig config, ILogSink sink);
}

public sealed class LogProcessorFactory : ILogProcessorFactory
{
    private readonly ILogParser _parser;
    private readonly ILogFormatter _formatter;

    public LogProcessorFactory(ILogParser parser, ILogFormatter formatter)
    {
        _parser = parser;
        _formatter = formatter;
    }

    public LogProcessor Create(LogHubConfig config, ILogSink sink)
    {
        // Фильтр зависит от конфигурации (MinSeverity), поэтому создаем его здесь
        var filters = new ILogFilter[] { new MinSeverityFilter(config.MinSeverity) };
        
        return new LogProcessor(_parser, filters, _formatter, sink);
    }
}