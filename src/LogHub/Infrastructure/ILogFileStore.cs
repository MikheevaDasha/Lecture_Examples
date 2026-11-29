namespace LogHub.Infrastructure;

/// <summary>
/// Пять операций с файлами, нужных ротации. Две реализации: дисковая и тестовая (в памяти).
/// </summary>
public interface ILogFileStore
{
    /// <summary>Размер файла в байтах; 0, если файла нет.</summary>
    long Length(string path);

    bool Exists(string path);

    void Append(string path, string text);

    void Delete(string path);

    void Move(string from, string to);
}
