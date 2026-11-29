using LogHub.Config;
using LogHub.Model;

namespace LogHub.Sinks;

/// <summary>
/// Демонстрация OCP: приёмник добавлен новым файлом, ни один существующий файл не менялся.
/// Токен и чат берутся из переменных окружения TELEGRAM_BOT_TOKEN и TELEGRAM_CHAT_ID.
/// В юнит-тестах не проверяется: требует сети.
/// </summary>
public sealed class TelegramSink : ILogSink
{
    private readonly HttpClient _http = new();
    private readonly string _token;
    private readonly string _chatId;

    public TelegramSink(string token, string chatId)
    {
        _token = token;
        _chatId = chatId;
    }

    public void Write(LogRecord record, string text)
    {
        var url = $"https://api.telegram.org/bot{_token}/sendMessage";
        using var content = new FormUrlEncodedContent(new Dictionary<string, string?>
        {
            ["chat_id"] = _chatId,
            ["text"] = text
        });

        using var response = _http.PostAsync(url, content).GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
    }

    public void Dispose() => _http.Dispose();
}

public sealed class TelegramSinkFactory : ILogSinkFactory
{
    public string Name => "telegram";

    public ILogSink Create(LogHubConfig config)
    {
        var token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
        var chat = Environment.GetEnvironmentVariable("TELEGRAM_CHAT_ID");
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chat))
        {
            throw new ConfigurationException("Для приёмника telegram задайте TELEGRAM_BOT_TOKEN и TELEGRAM_CHAT_ID.");
        }

        return new TelegramSink(token, chat);
    }
}
