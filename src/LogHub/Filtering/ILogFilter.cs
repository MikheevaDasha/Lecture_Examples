using LogHub.Model;

namespace LogHub.Filtering;

/// <summary>Решает, пропускать ли запись дальше. Фильтры комбинируются: запись должна пройти все.</summary>
public interface ILogFilter
{
    bool Accepts(LogRecord record);
}
