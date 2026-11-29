namespace LogHub.Infrastructure;

public sealed class SystemConsoleOutput : IConsoleOutput
{
    public void WriteLine(string text) => Console.WriteLine(text);
}
