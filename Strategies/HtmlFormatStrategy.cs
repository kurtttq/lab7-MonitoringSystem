namespace MonitoringSystem;

public class HtmlFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        return $"""
                <div class="alert">
                    <span class="timestamp">[{timestamp:yyyy-MM-dd HH:mm:ss}]</span>
                    <span class="message">{System.Security.SecurityElement.Escape(message)}</span>
                </div>
                """;
    }
}