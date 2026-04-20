namespace MonitoringSystem;

public class ConsoleHandler : EventHandlerBase
{
    public ConsoleHandler(IFormatStrategy strategy) : base(strategy)
    {
    }

    protected override void SendMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    protected override void LogResult()
    {
        Console.WriteLine($"[ConsoleHandler]: Message sent to console at {DateTime.Now:HH:mm:ss}");
    }

    protected override string GetHandlerName() => "ConsoleHandler";
}