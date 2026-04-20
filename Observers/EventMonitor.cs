namespace MonitoringSystem;

public delegate void MetricEventHandler(MetricEventArgs e);

public class EventMonitor
{
    public event MetricEventHandler? OnMetricExceeded;

    public void CheckMetric(string metricName, double value, double threshold)
    {
        Console.WriteLine($"[Monitor]: Checking {metricName} ({value:F2} vs {threshold:F2})");

        if (value > threshold)
        {
            var eventData = new MetricData(metricName, value, threshold, DateTime.Now);
            string eventType = $"{metricName}_Exceeded";

            Console.WriteLine($"[Monitor]: ALERT! {metricName} exceeded threshold!");

            OnMetricExceeded?.Invoke(new MetricEventArgs(eventType, eventData));
        }
        else
        {
            Console.WriteLine($"[Monitor]: {metricName} is normal ({value:F2} <= {threshold:F2})");
        }
    }
}