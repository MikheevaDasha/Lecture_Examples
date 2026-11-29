using LogHub.Config;

namespace LogHub.Sinks;

/// <summary>
/// Фабрика приёмника. Новый приёмник = новый файл с классом и его фабрикой:
/// PluginCatalog найдёт фабрику сам, существующий код не правится (OCP).
/// У реализаций должен быть публичный конструктор без параметров.
/// </summary>
public interface ILogSinkFactory
{
    string Name { get; }

    ILogSink Create(LogHubConfig config);
}
