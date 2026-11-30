using LogHub.Config;
using LogHub.Processing;
using LogHub.Sinks;
using LogHub.Model;

namespace LogHub;

public class LogHubApp
{
    private readonly IConfigService _configService;
    private readonly SinkRegistry _sinks;
    private readonly ILogProcessorFactory _processorFactory;

    public LogHubApp(IConfigService configService, SinkRegistry sinks, ILogProcessorFactory processorFactory)
    {
        _configService = configService;
        _sinks = sinks;
        _processorFactory = processorFactory;
    }

    public ProcessingResult Run(IEnumerable<string> configLines, IEnumerable<string> logLines)
    {
        // Загружаем конфигурацию
        foreach (var line in configLines)
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2) _configService.SetValue(parts[0].Trim(), parts[1].Trim());
        }

        var config = LogHubConfig.Parse(configLines);
        
        using var sink = _sinks.Create(config);
        var processor = _processorFactory.Create(config, sink);

        return processor.Process(logLines);
    }
}