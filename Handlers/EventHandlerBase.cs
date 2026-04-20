namespace MonitoringSystem;

public abstract class EventHandlerBase
{
    protected IFormatStrategy _formatStrategy;

    protected EventHandlerBase(IFormatStrategy strategy)
    {
        _formatStrategy = strategy;
    }

    public void SetStrategy(IFormatStrategy strategy)
    {
        _formatStrategy = strategy;
        Console.WriteLine($"[{GetHandlerName()}]: Strategy changed to {strategy.GetType().Name}");
    }

    public void ProcessEvent(MetricEventArgs e)
    {
        var formattedMessage = FormatMessage(e.EventType, e.Data);
        SendMessage(formattedMessage);
        LogResult();
        PostProcess(e);
    }

    protected virtual string FormatMessage(string eventType, MetricData data)
    {
        string message = $"ALERT: {eventType} - {data.MetricName} = {data.Value:F2} (Threshold: {data.Threshold:F2})";
        return _formatStrategy.Format(message, data.Timestamp);
    }

    protected abstract void SendMessage(string message);

    protected virtual void LogResult()
    {
    }

    protected virtual void PostProcess(MetricEventArgs e)
    {
    }

    protected abstract string GetHandlerName();
}