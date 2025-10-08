using System.Text;

namespace CleanPlanet.Domain.Logging;

public class FileLogWriter : ILogWriter
{
    private readonly string _file;
    public FileLogWriter(string filePath) => _file = filePath;

    public async Task WriteAsync(string user, string action, string details)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{user}\t{action}\t{details}";
        await File.AppendAllTextAsync(_file, line + Environment.NewLine, Encoding.UTF8);
    }
}
