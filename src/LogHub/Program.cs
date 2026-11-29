// Композиционный корень: единственное место, где собираются зависимости,
// и единственное место (вместе с обёртками Disk*/System*), где трогаются диск и консоль.
using System.Text;
using LogHub.Config;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Model;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;

Console.OutputEncoding = Encoding.UTF8;

if (args.Length == 0)
{
    Console.Error.WriteLine("Использование: LogHub <файл-лога> [файл-конфигурации]");
    return 1;
}

var logPath = args[0];
var configPath = args.Length > 1 ? args[1] : "loghub.config";

try
{
    var configLines = File.Exists(configPath) ? File.ReadAllLines(configPath) : Array.Empty<string>();
    var config = LogHubConfig.Parse(configLines);

    var sinks = new SinkRegistry(PluginCatalog.Discover<ILogSinkFactory>());
    var formatters = new FormatterRegistry(PluginCatalog.Discover<ILogFormatter>());

    ProcessingResult result;
    using (var sink = sinks.Create(config))
    {
        var processor = new LogProcessor(
            new PlainTextLogParser(),
            new ILogFilter[] { new MinSeverityFilter(config.MinSeverity) },
            formatters.Get(config.Format),
            sink);

        result = processor.Process(File.ReadLines(logPath));
    }

    Console.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
    return 0;
}
catch (ConfigurationException ex)
{
    Console.Error.WriteLine($"Ошибка конфигурации: {ex.Message}");
    return 2;
}
catch (IOException ex)
{
    Console.Error.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
    return 3;
}
