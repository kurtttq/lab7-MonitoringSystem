namespace MonitoringSystem;

public class FileHandler : EventHandlerBase
{
    private readonly string _logFilePath;
    private static readonly object _lockObject = new object();

    public FileHandler(IFormatStrategy strategy, string logFilePath = "monitoring_log.txt")
        : base(strategy)
    {
        _logFilePath = logFilePath;
    }

    protected override void SendMessage(string message)
    {
        try
        {
            lock (_lockObject)
            {
                File.AppendAllText(_logFilePath, message + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[FileHandler]: ERROR writing to file - {ex.Message}");
        }
    }

    protected override void LogResult()
    {
        Console.WriteLine($"[FileHandler]: Message written to {_logFilePath} at {DateTime.Now:HH:mm:ss}");
    }

    protected override void PostProcess(MetricEventArgs e)
    {
        if (e.Data.Value > e.Data.Threshold * 1.5)
        {
            Console.WriteLine($"[FileHandler]: CRITICAL! Value is 50% above threshold!");
        }
    }

    protected override string GetHandlerName() => "FileHandler";
}