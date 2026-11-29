namespace LogHub.Model;

/// <summary>Итог обработки: сколько записей записано и сколько пропущено.</summary>
public sealed record ProcessingResult(int Written, int Skipped);
