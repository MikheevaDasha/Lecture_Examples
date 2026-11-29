using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Model;
using LogHub.Parsing;
using LogHub.Sinks;

namespace LogHub.Processing;

/// <summary>
/// Оркестрация: разбор → фильтрация → форматирование → запись.
/// Сам ничего не парсит, не фильтрует и не форматирует — только связывает слои и считает итог.
/// </summary>
public sealed class LogProcessor
{
    private readonly ILogParser _parser;
    private readonly ILogFilter[] _filters;
    private readonly ILogFormatter _formatter;
    private readonly ILogSink _sink;

    public LogProcessor(ILogParser parser, IEnumerable<ILogFilter> filters, ILogFormatter formatter, ILogSink sink)
    {
        _parser = parser;
        _filters = filters.ToArray();
        _formatter = formatter;
        _sink = sink;
    }

    public ProcessingResult Process(IEnumerable<string> lines)
    {
        var written = 0;
        var skipped = 0;

        foreach (var line in lines)
        {
            if (!_parser.TryParse(line, out var record) || !Accepts(record))
            {
                skipped++;
                continue;
            }

            _sink.Write(record, _formatter.Format(record));
            written++;
        }

        return new ProcessingResult(written, skipped);
    }

    // Пустой набор фильтров пропускает всё.
    private bool Accepts(LogRecord record)
    {
        foreach (var filter in _filters)
        {
            if (!filter.Accepts(record))
            {
                return false;
            }
        }

        return true;
    }
}
