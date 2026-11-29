using LogHub.Model;

namespace LogHub.Filtering;

/// <summary>Пропускает записи не ниже заданного уровня.</summary>
public sealed class MinSeverityFilter : ILogFilter
{
    private readonly Severity _min;

    public MinSeverityFilter(Severity min)
    {
        _min = min;
    }

    public bool Accepts(LogRecord record) => record.Severity >= _min;
}
