namespace UniversityEventsConsole.Logging;

public class FileLogger
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "events-log.txt");
    private readonly object _lock = new();

    public void Log(string operation, string result)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | {result}";
        lock (_lock)
        {
            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
    }
}
