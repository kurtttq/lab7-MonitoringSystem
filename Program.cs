

namespace MonitoringSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=".Repeat(60));
        Console.WriteLine("MONITORING SYSTEM DEMO");
        Console.WriteLine("=".Repeat(60));
        Console.WriteLine();

        var monitor = new EventMonitor();

        IFormatStrategy textStrategy = new TextFormatStrategy();
        IFormatStrategy jsonStrategy = new JsonFormatStrategy();
        IFormatStrategy htmlStrategy = new HtmlFormatStrategy();

        var consoleHandler = new ConsoleHandler(textStrategy);
        var fileHandler = new FileHandler(jsonStrategy, "monitoring_log.txt");
        var emailHandler = new EmailHandler(htmlStrategy, "admin@example.com");

        monitor.OnMetricExceeded += consoleHandler.ProcessEvent;
        monitor.OnMetricExceeded += fileHandler.ProcessEvent;
        monitor.OnMetricExceeded += emailHandler.ProcessEvent;

        Console.WriteLine("=== SYSTEM INITIALIZED ===");
        Console.WriteLine("Subscribers registered:");
        Console.WriteLine("  - ConsoleHandler (Text format)");
        Console.WriteLine("  - FileHandler (JSON format)");
        Console.WriteLine("  - EmailHandler (HTML format)");
        Console.WriteLine();

        Console.WriteLine("=== STARTING MONITORING ===\n");

        Console.WriteLine("--- Test 1: CPU Check (threshold: 80.0) ---");
        monitor.CheckMetric("CPU_Usage", 85.5, 80.0);
        Console.WriteLine();

        Console.WriteLine("--- Test 2: Memory Check (threshold: 70.0) ---");
        monitor.CheckMetric("Memory_Usage", 65.3, 70.0);
        Console.WriteLine();

        Console.WriteLine("--- Test 3: Network Check (threshold: 100.0) ---");
        monitor.CheckMetric("Network_Traffic_MB", 120.7, 100.0);
        Console.WriteLine();

        Console.WriteLine("=== DEMONSTRATING STRATEGY CHANGE ===");
        Console.WriteLine("Changing ConsoleHandler strategy from Text to JSON...");
        consoleHandler.SetStrategy(jsonStrategy);

        Console.WriteLine("\n--- Test 4: CPU Check after strategy change ---");
        monitor.CheckMetric("CPU_Usage", 92.0, 80.0);
        Console.WriteLine();

        Console.WriteLine("=== DEMONSTRATING EXTENSIBILITY ===");
        Console.WriteLine("Adding new SMS Handler (simulated)...");

        var smsHandler = new EmailHandler(textStrategy, "+7-999-123-4567");
        monitor.OnMetricExceeded += smsHandler.ProcessEvent;

        Console.WriteLine("\n--- Test 5: Memory Check with new subscriber ---");
        monitor.CheckMetric("Memory_Usage", 95.0, 70.0);
        Console.WriteLine();

        Console.WriteLine("=== UNSUBSCRIBING EMAIL HANDLER ===");
        monitor.OnMetricExceeded -= emailHandler.ProcessEvent;
        Console.WriteLine("EmailHandler unsubscribed\n");

        Console.WriteLine("--- Test 6: Final check without email handler ---");
        monitor.CheckMetric("CPU_Usage", 88.0, 80.0);
        Console.WriteLine();

        Console.WriteLine("=".Repeat(60));
        Console.WriteLine("LOG FILE CONTENTS (monitoring_log.txt):");
        Console.WriteLine("=".Repeat(60));

        if (File.Exists("monitoring_log.txt"))
        {
            string logContent = File.ReadAllText("monitoring_log.txt");
            Console.WriteLine(logContent);
        }
        else
        {
            Console.WriteLine("Log file not found.");
        }

        Console.WriteLine("\n" + "=".Repeat(60));
        Console.WriteLine("DEMO COMPLETED");
        Console.WriteLine("=".Repeat(60));
    }
}

public static class StringExtensions
{
    public static string Repeat(this string str, int count)
    {
        return new string(str[0], count);
    }
}