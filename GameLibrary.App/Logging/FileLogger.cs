namespace GameLibrary.App.Logging;

/// <summary>Appends timestamped entries to a text file.</summary>
public class FileLogger : ILogger
{
    private readonly string _path;

    public FileLogger(string path) => _path = path;

    public void Log(string message)
    {
        try
        {
            File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging failure should never stop the program.
            Console.Error.WriteLine($"Warning: could not write to the log ({ex.Message}).");
        }
    }
}
