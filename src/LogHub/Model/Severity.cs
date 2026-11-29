namespace LogHub.Model;

/// <summary>Уровень важности записи. Порядок значений задаёт порядок сравнения.</summary>
public enum Severity
{
    Debug = 0,
    Info = 1,
    Warning = 2,
    Error = 3,
    Critical = 4
}
