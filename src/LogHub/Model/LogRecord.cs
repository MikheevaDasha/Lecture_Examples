namespace LogHub.Model;

/// <summary>Разобранная запись лога.</summary>
public sealed record LogRecord(DateTime Timestamp, Severity Severity, string Message);
