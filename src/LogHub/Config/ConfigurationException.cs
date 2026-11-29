namespace LogHub.Config;

/// <summary>Ошибка в конфигурации или в имени компонента, заданном конфигурацией.</summary>
public sealed class ConfigurationException : Exception
{
    public ConfigurationException(string message) : base(message)
    {
    }
}
