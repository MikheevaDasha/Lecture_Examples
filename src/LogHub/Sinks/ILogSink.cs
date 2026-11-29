using LogHub.Model;

namespace LogHub.Sinks;

/// <summary>
/// Приёмник записей. Один метод Write: исходный «универсальный» интерфейс из восьми методов
/// заставлял консоль изображать транзакции, а БД — ротацию (LSP/ISP).
/// </summary>
public interface ILogSink : IDisposable
{
    void Write(LogRecord record, string text);
}
