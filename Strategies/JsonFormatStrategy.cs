using System.Text.Json;

namespace MonitoringSystem;

public class JsonFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        var jsonObject = new
        {
            timestamp = timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
            message = message,
            type = "json"
        };

        return JsonSerializer.Serialize(jsonObject);
    }
}