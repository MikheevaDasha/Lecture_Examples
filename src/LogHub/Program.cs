using System.Text;
using Microsoft.Extensions.DependencyInjection;
using LogHub;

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

    using var provider = new ServiceCollection()
        .AddLogHub()
        .BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

    var app = provider.GetRequiredService<LogHubApp>();
    var result = app.Run(configLines, File.ReadLines(logPath));

    Console.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
    return 2;
}