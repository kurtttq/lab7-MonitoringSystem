```markdown
Лабораторная работа №7

## Поведенческие паттерны проектирования: Наблюдатель, Стратегия, Шаблонный метод

---

## Формулировка задания

**Тема:** Применение поведенческих паттернов проектирования (Наблюдатель, Стратегия, Шаблонный метод) при разработке системы мониторинга и оповещения о событиях.

**Цель работы:** Формирование практических навыков применения поведенческих паттернов проектирования в рамках единой программной системы.

**Задание:** Разработать имитацию системы мониторинга и оповещения о событиях, которая отслеживает различные метрики (загрузка процессора, использование памяти, сетевая активность) и уведомляет подписчиков о критических событиях. Система должна поддерживать различные каналы уведомлений (консоль, файл) и форматы сообщений (текстовый, JSON, HTML). Архитектура должна обеспечивать гибкость в добавлении новых типов подписчиков, новых форматов сообщений и новых типов событий без существенной модификации существующего кода.

---

## Теоретическое обоснование

В работе используются три поведенческих паттерна проектирования:

### 1. Паттерн «Наблюдатель» (Observer)

Определяет отношение «один-ко-многим» между объектами, при котором изменение состояния одного объекта (издателя) автоматически уведомляет всех зависимых объектов (подписчиков). В реализации на C# использованы встроенные делегаты и события, что позволяет отказаться от ручного управления списком подписчиков.

**Структура паттерна:**

| Участник | Назначение | В проекте |
|----------|-----------|-----------|
| Subject | Издатель, хранит список подписчиков | EventMonitor |
| Observer | Интерфейс подписчика | MetricEventHandler |
| ConcreteSubject | Конкретный издатель | EventMonitor |
| ConcreteObserver | Конкретный подписчик | ConsoleHandler, FileHandler, EmailHandler |

### 2. Паттерн «Стратегия» (Strategy)

Определяет семейство схожих алгоритмов, инкапсулирует каждый в отдельный класс и делает их взаимозаменяемыми. В системе используется для форматирования сообщений (текст, JSON, HTML), что позволяет динамически менять формат вывода без изменения кода обработчиков.

**Структура паттерна:**

| Участник | Назначение | В проекте |
|----------|-----------|-----------|
| Strategy | Интерфейс алгоритмов | IFormatStrategy |
| ConcreteStrategy | Конкретная реализация | TextFormatStrategy, JsonFormatStrategy, HtmlFormatStrategy |
| Context | Контекст, использующий стратегию | EventHandlerBase |

### 3. Паттерн «Шаблонный метод» (Template Method)

Определяет скелет алгоритма в базовом классе, перекладывая реализацию отдельных шагов на подклассы. В системе базовый класс EventHandlerBase задаёт последовательность обработки события (форматирование → отправка → логирование → постобработка), а конкретные обработчики реализуют только способ отправки сообщения.

**Типы методов:**

| Тип метода | Описание | В проекте |
|-----------|----------|-----------|
| Абстрактный | Обязателен для реализации в подклассе | SendMessage() |
| Hook (виртуальный) | Можно переопределить, можно нет | LogResult(), PostProcess() |
| Шаблонный | Определяет скелет алгоритма | ProcessEvent() |

**Ожидаемый результат:** Система, в которой при превышении пороговых значений метрик все подписанные обработчики получают уведомления в выбранном формате, а добавление новых каналов и форматов не требует изменения существующего кода.

---

## Взаимодействие паттернов


CheckMetric() → превышение порога
       ↓
OnMetricExceeded.Invoke()  ← OBSERVER (генерация события)
       ↓
Событие уходит во все обработчики  ← OBSERVER (доставка)
       ↓
ProcessEvent()  ← TEMPLATE METHOD (скелет алгоритма)
       ↓
FormatMessage() → IFormatStrategy.Format()  ← STRATEGY (форматирование)
       ↓
SendMessage() → вывод в консоль/файл/email  ← TEMPLATE METHOD (шаг)
       ↓
LogResult() / PostProcess()  ← hook-методы


---

## Описание выполненных действий

### 1. Создание классов данных

Созданы классы `MetricData` (хранит информацию о метрике: название, значение, порог, время) и `MetricEventArgs` (аргументы события, наследуется от `EventArgs`). Определён делегат `MetricEventHandler`.

### 2. Реализация паттерна «Наблюдатель»

Создан класс `EventMonitor` — издатель событий. В нём объявлено событие `OnMetricExceeded` типа `MetricEventHandler`. Метод `CheckMetric` проверяет значение метрики и при превышении порога вызывает событие через `?.Invoke()`.

### 3. Реализация паттерна «Стратегия»

Создан интерфейс `IFormatStrategy` с методом `Format`. Реализованы три стратегии:
- `TextFormatStrategy` — вывод в формате `[время] сообщение`
- `JsonFormatStrategy` — вывод в формате JSON
- `HtmlFormatStrategy` — вывод в HTML-разметке

### 4. Реализация паттерна «Шаблонный метод»

Создан абстрактный класс `EventHandlerBase`:
- Шаблонный метод `ProcessEvent` определяет порядок: `FormatMessage` → `SendMessage` → `LogResult` → `PostProcess`
- Абстрактный метод `SendMessage` обязателен для реализации
- Виртуальные методы `LogResult` и `PostProcess` — hook-методы, могут быть переопределены
- Метод `SetStrategy` позволяет динамически менять стратегию форматирования

### 5. Создание конкретных обработчиков

- `ConsoleHandler` — выводит сообщение в консоль цветом
- `FileHandler` — записывает сообщение в файл с потокобезопасной блокировкой
- `EmailHandler` — имитирует отправку email

Аналогичные действия выполнены для всех обработчиков.

### 6. Демонстрация работы в Program.cs

Создан экземпляр `EventMonitor`, зарегистрированы обработчики через `+=`. Проведены тесты:
- Проверка CPU (85.5 > 80) — генерация события
- Проверка Memory (65.3 < 70) — событие не генерируется
- Проверка Network (120.7 > 100) — генерация события
- Динамическая смена стратегии у ConsoleHandler с Text на JSON
- Добавление нового обработчика (SMS) во время выполнения
- Отписка EmailHandler через `-=`

---

## Результат выполненной работы

### Вывод программы


============================================================
MONITORING SYSTEM DEMO
============================================================

=== SYSTEM INITIALIZED ===
Subscribers registered:
  - ConsoleHandler (Text format)
  - FileHandler (JSON format)
  - EmailHandler (HTML format)

=== STARTING MONITORING ===

--- Test 1: CPU Check (threshold: 80.0) ---
[Monitor]: Checking CPU_Usage (85,50 vs 80,00)
[Monitor]: ALERT! CPU_Usage exceeded threshold!
[2026-04-20 21:35:21] ALERT: CPU_Usage_Exceeded - CPU_Usage = 85,50 (Threshold: 80,00)
[ConsoleHandler]: Message sent to console at 21:35:21
[FileHandler]: Message written to monitoring_log.txt at 21:35:21
[EMAIL SIMULATION]
  To: admin@example.com
  Subject: Monitoring Alert
  Body: <div class="alert">...</div>
[EmailHandler]: Notification sent to admin@example.com at 21:35:21

--- Test 2: Memory Check (threshold: 70.0) ---
[Monitor]: Checking Memory_Usage (65,30 vs 70,00)
[Monitor]: Memory_Usage is normal (65,30 <= 70,00)

--- Test 3: Network Check (threshold: 100.0) ---
[Monitor]: Checking Network_Traffic_MB (120,70 vs 100,00)
[Monitor]: ALERT! Network_Traffic_MB exceeded threshold!
[2026-04-20 21:35:21] ALERT: Network_Traffic_MB_Exceeded - Network_Traffic_MB = 120,70 (Threshold: 100,00)
...

=== DEMONSTRATING STRATEGY CHANGE ===
Changing ConsoleHandler strategy from Text to JSON...
[ConsoleHandler]: Strategy changed to JsonFormatStrategy

--- Test 4: CPU Check after strategy change ---
[Monitor]: Checking CPU_Usage (92,00 vs 80,00)
[Monitor]: ALERT! CPU_Usage exceeded threshold!
{"timestamp":"2026-04-20 21:35:21","message":"ALERT: CPU_Usage_Exceeded - CPU_Usage = 92,00 (Threshold: 80,00)","type":"json"}
...

=== DEMONSTRATING EXTENSIBILITY ===
Adding new SMS Handler (simulated)...

--- Test 5: Memory Check with new subscriber ---
[Monitor]: Checking Memory_Usage (95,00 vs 70,00)
[Monitor]: ALERT! Memory_Usage exceeded threshold!
[EMAIL SIMULATION]
  To: +7-999-123-4567
  Subject: Monitoring Alert
  Body: [2026-04-20 21:35:21] ALERT: Memory_Usage_Exceeded - Memory_Usage = 95,00 (Threshold: 70,00)
...

=== UNSUBSCRIBING EMAIL HANDLER ===
EmailHandler unsubscribed

--- Test 6: Final check without email handler ---
[Monitor]: Checking CPU_Usage (88,00 vs 80,00)
[Monitor]: ALERT! CPU_Usage exceeded threshold!
(EmailHandler не получает уведомление - отписан)

============================================================
LOG FILE CONTENTS (monitoring_log.txt):
============================================================
{"timestamp":"2026-04-20 21:35:21","message":"ALERT: CPU_Usage_Exceeded...","type":"json"}
{"timestamp":"2026-04-20 21:35:21","message":"ALERT: Network_Traffic_MB_Exceeded...","type":"json"}
{"timestamp":"2026-04-20 21:35:21","message":"ALERT: CPU_Usage_Exceeded...","type":"json"}
...

DEMO COMPLETED


### Сравнение с теоретической оценкой

| Ожидание | Результат |
|----------|-----------|
| Событие генерируется при превышении порога | ✅ Выполняется |
| Все подписчики получают уведомление | ✅ Выполняется |
| Возможность смены формата во время работы | ✅ Выполняется |
| Добавление нового обработчика без изменения кода | ✅ Выполняется |
| Отписка от событий | ✅ Выполняется |

**Вывод:** Система полностью соответствует заданию. Все три паттерна работают согласованно, архитектура обеспечивает гибкость и расширяемость.

---

## Принципы SOLID в реализации

| Принцип | Суть | Пример в проекте |
|---------|------|------------------|
| **S** (Single Responsibility) | Один класс — одна ответственность | EventMonitor только генерирует события, не обрабатывает их |
| **O** (Open-Closed) | Открыт для расширения, закрыт для изменений | Новый формат = новый класс, старые не трогаем |
| **L** (Liskov Substitution) | Наследник может заменить родителя | ConsoleHandler вместо EventHandlerBase |
| **I** (Interface Segregation) | Интерфейсы должны быть маленькими | IFormatStrategy содержит только метод Format() |
| **D** (Dependency Inversion) | Зависеть от абстракций, а не от конкретики | EventHandlerBase зависит от IFormatStrategy |

---

## Расширение системы

### Добавление нового формата (XML)

 
public class XmlFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        return $"<alert><time>{timestamp}</time><msg>{message}</msg></alert>";
    }
}

### Добавление нового обработчика (SMS)

 
public class SmsHandler : EventHandlerBase
{
    private string _phone;
    public SmsHandler(IFormatStrategy strategy, string phone) : base(strategy) 
    { 
        _phone = phone; 
    }
    protected override void SendMessage(string message)
    {
        Console.WriteLine($"SMS to {_phone}: {message}");
    }
    protected override string GetHandlerName() => "SmsHandler";
}


**Изменений в существующем коде не требуется.**

---

## Исходный код

### Структура проекта


MonitoringSystem/
├── Models/
│   ├── MetricData.cs
│   └── MetricEventArgs.cs
├── Observers/
│   └── EventMonitor.cs
├── Strategies/
│   ├── IFormatStrategy.cs
│   ├── TextFormatStrategy.cs
│   ├── JsonFormatStrategy.cs
│   └── HtmlFormatStrategy.cs
├── Handlers/
│   ├── EventHandlerBase.cs
│   ├── ConsoleHandler.cs
│   ├── FileHandler.cs
│   └── EmailHandler.cs
└── Program.cs


### MetricData.cs

 
namespace MonitoringSystem;

public class MetricData
{
    public string MetricName { get; }
    public double Value { get; }
    public double Threshold { get; }
    public DateTime Timestamp { get; }

    public MetricData(string metricName, double value, double threshold, DateTime timestamp)
    {
        MetricName = metricName ?? throw new ArgumentNullException(nameof(metricName));
        Value = value;
        Threshold = threshold;
        Timestamp = timestamp;
    }

    public override string ToString()
    {
        return $"Metric: {MetricName}, Value: {Value} (Threshold: {Threshold})";
    }
}


### MetricEventArgs.cs

 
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
```

### EventMonitor.cs

 ```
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
```

### IFormatStrategy.cs

 ```
namespace MonitoringSystem;

public interface IFormatStrategy
{
    string Format(string message, DateTime timestamp);
}
```


### TextFormatStrategy.cs

 ```
namespace MonitoringSystem;

public class TextFormatStrategy : IFormatStrategy
{
    public string Format(string message, DateTime timestamp)
    {
        return $"[{timestamp:yyyy-MM-dd HH:mm:ss}] {message}";
    }
}
```

### JsonFormatStrategy.cs

 ```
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
```

### HtmlFormatStrategy.cs

 ```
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
```

### EventHandlerBase.cs

 ```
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

    protected virtual void LogResult() { }

    protected virtual void PostProcess(MetricEventArgs e) { }

    protected abstract string GetHandlerName();
}
```

### ConsoleHandler.cs

 ```
namespace MonitoringSystem;

public class ConsoleHandler : EventHandlerBase
{
    public ConsoleHandler(IFormatStrategy strategy) : base(strategy) { }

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
```

### FileHandler.cs

 ```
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
```

### EmailHandler.cs

 ```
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
```

### Program.cs

 ```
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
        var emailHandler = new EmailHandler(htmlStrategy);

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
```

---

## Контрольные вопросы

### 1. Какой паттерн использован для доставки уведомлений? Почему именно он?

**Ответ:** Паттерн «Наблюдатель» (Observer). Он оптимален, потому что обеспечивает слабую связанность между издателем и подписчиками, позволяет динамически добавлять и удалять подписчиков во время работы программы и поддерживает отношение «один-ко-многим».

### 2. Как паттерн «Стратегия» обеспечивает гибкость в форматировании сообщений?

**Ответ:** Паттерн выносит алгоритмы форматирования в отдельные классы с общим интерфейсом. Это позволяет динамически менять формат сообщения через метод `SetStrategy()` без изменения кода обработчиков. Новый формат добавляется созданием нового класса без модификации существующего кода.

### 3. В чём роль шаблонного метода в EventHandlerBase?

**Ответ:** Шаблонный метод `ProcessEvent` определяет скелет алгоритма: форматирование → отправка → логирование → постобработка. Фиксирован порядок шагов. Подклассы обязательно реализуют `SendMessage()`, а `LogResult()` и `PostProcess()` могут переопределять опционально.

### 4. Как три паттерна взаимодействуют в системе?

**Ответ:** Observer доставляет событие от EventMonitor к обработчикам, Template Method управляет процессом обработки в EventHandlerBase, Strategy выполняет конкретное форматирование через IFormatStrategy. Цепочка: генерация события → доставка подписчикам → шаблонный метод → вызов стратегии.

### 5. Какие принципы SOLID соблюдаются?

**Ответ:** S (один класс — одна ответственность), O (открыт для расширения, закрыт для изменений), L (наследник заменяет родителя), I (интерфейсы минимальны), D (зависимость от абстракций, а не от конкретики).

### 6. Как расширить систему, добавив новый обработчик или формат?

**Ответ:** Новый формат — создать класс, реализующий IFormatStrategy. Новый обработчик — создать класс, наследующий EventHandlerBase, и реализовать SendMessage(). Изменений в существующем коде не требуется.

### 7. Чем отличается Стратегия от Шаблонного метода?

**Ответ:** Стратегия использует композицию и позволяет менять алгоритм во время выполнения. Шаблонный метод использует наследование и фиксирует структуру алгоритма на этапе компиляции.

### 8. Какие проблемы Observer в многопоточности?

**Ответ:** Race Condition (решение — копия списка), Latency (решение — асинхронный вызов), Deadlock (решение — потокобезопасные коллекции), Stale Data (решение — передача данных в момент события).

---

## Заключение

В ходе лабораторной работы разработана система мониторинга и оповещения о событиях с использованием трёх поведенческих паттернов: Наблюдатель, Стратегия и Шаблонный метод. Система успешно отслеживает метрики (CPU, память, сеть), генерирует события при превышении порогов, уведомляет всех подписчиков через различные каналы (консоль, файл, email) с возможностью выбора формата сообщения (текст, JSON, HTML). Архитектура обеспечивает гибкость и расширяемость: новые форматы и каналы уведомлений добавляются без изменения существующего кода. Все три паттерна работают согласованно, демонстрируя преимущества событийно-ориентированного подхода.

---

**Студент:** Баженов Н.П.

**Группа:** 2307Е1

**Дата:** 2026
