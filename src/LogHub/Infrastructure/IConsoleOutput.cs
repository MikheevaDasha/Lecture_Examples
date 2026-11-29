namespace LogHub.Infrastructure;

/// <summary>Вывод в консоль. Интерфейс нужен, чтобы тесты подставляли записывающую заглушку.</summary>
public interface IConsoleOutput
{
    void WriteLine(string text);
}
