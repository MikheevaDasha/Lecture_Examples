using System.Text;

namespace LogHub.Infrastructure;

/// <summary>Единственное место, где приёмники трогают диск.</summary>
public sealed class DiskLogFileStore : ILogFileStore
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    public long Length(string path) => File.Exists(path) ? new FileInfo(path).Length : 0;

    public bool Exists(string path) => File.Exists(path);

    public void Append(string path, string text)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.AppendAllText(path, text, Utf8);
    }

    public void Delete(string path) => File.Delete(path);

    public void Move(string from, string to) => File.Move(from, to, overwrite: true);
}
