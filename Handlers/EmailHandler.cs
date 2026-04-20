namespace MonitoringSystem;

public class EmailHandler : EventHandlerBase
{
    private readonly string _recipient;

    public EmailHandler(IFormatStrategy strategy, string recipient = "admin@monitoring.com")
        : base(strategy)
    {
        _recipient = recipient;
    }

    protected override void SendMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[EMAIL SIMULATION]");
        Console.WriteLine($"  To: {_recipient}");
        Console.WriteLine($"  Subject: Monitoring Alert");
        Console.WriteLine($"  Body: {message}");
        Console.ResetColor();
    }

    protected override void LogResult()
    {
        Console.WriteLine($"[EmailHandler]: Notification sent to {_recipient} at {DateTime.Now:HH:mm:ss}");
    }

    protected override string GetHandlerName() => "EmailHandler";
}