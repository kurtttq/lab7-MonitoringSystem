namespace MonitoringSystem;

public interface IFormatStrategy
{
    string Format(string message, DateTime timestamp);
}