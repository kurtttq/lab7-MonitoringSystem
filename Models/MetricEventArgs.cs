namespace MonitoringSystem;

public class MetricEventArgs : EventArgs
{
    public string EventType { get; }
    public MetricData Data { get; }

    public MetricEventArgs(string eventType, MetricData data)
    {
        EventType = eventType;
        Data = data;
    }

    public override string ToString()
    {
        return $"[{EventType}] {Data} at {Data.Timestamp:HH:mm:ss}";
    }
}