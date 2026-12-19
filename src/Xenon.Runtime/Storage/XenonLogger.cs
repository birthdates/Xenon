namespace Xenon.Runtime.Storage;

public sealed class XenonLogger
{
    private readonly string _logsDirectory;
    private readonly object _lock = new();

    public XenonLogger(string logsDirectory)
    {
        _logsDirectory = logsDirectory;
        Directory.CreateDirectory(_logsDirectory);
    }

    public void Info(string source, string message) => Write("INFO", source, message, isError: false);
    public void Warn(string source, string message) => Write("WARN", source, message, isError: false);
    public void Error(string source, string message) => Write("ERROR", source, message, isError: true);

    private void Write(string level, string source, string message, bool isError)
    {
        var now = DateTime.Now;
        var line = $"[{now:HH:mm:ss}] [{level}] [{source}] {message}";

        if (isError)
            Console.Error.WriteLine(line);
        else
            Console.WriteLine(line);

        var file = Path.Combine(_logsDirectory, $"xenon-{now:yyyy-MM-dd}.log");
        lock (_lock)
        {
            File.AppendAllText(file, line + Environment.NewLine);
        }
    }
}
