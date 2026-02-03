# Event Sample - C# Observer Pattern Demo

A comprehensive demonstration of the **Observer pattern** using C# events, delegates, and modern architecture patterns following SOLID principles.

## 📁 Project Structure

```
EventSample/
├── Abstractions/           # Interfaces and contracts
│   ├── ITemperaturePublisher.cs    # Publisher/Subject interface
│   ├── ITemperatureSubscriber.cs   # Subscriber/Observer interface
│   └── IAlertService.cs            # Alert notification service interface
│
├── Events/                 # Event argument classes
│   ├── SensorEventArgs.cs          # Base class for sensor events
│   └── TemperatureChangedEventArgs.cs  # Temperature-specific event data
│
├── Publishers/             # Event publishers (Subjects)
│   ├── TemperaturePublisherBase.cs # Abstract base for publishers
│   └── Thermostat.cs               # Concrete thermostat implementation
│
├── Subscribers/            # Event subscribers (Observers)
│   ├── TemperatureSubscriberBase.cs # Abstract base for subscribers
│   ├── Heater.cs                   # Heater that turns on when cold
│   ├── Cooler.cs                   # AC that turns on when hot
│   ├── Logger.cs                   # Temperature change logger
│   └── AlertSystem.cs              # Alert notifications with DI
│
├── Services/               # Service implementations
│   └── ConsoleAlertService.cs      # Console-based alert service
│
├── Demo/                   # Demonstration code
│   └── EventDemo.cs                # Interactive demo scenarios
│
└── Program.cs              # Application entry point
```

## 🏗️ Architecture

```
┌───────────────────────────────────────────────────────────────────────┐
│                         ABSTRACTIONS LAYER                            │
│  ┌─────────────────────┐  ┌──────────────────────┐  ┌──────────────┐  │
│  │ITemperaturePublisher│  │ITemperatureSubscriber│  │ IAlertService│  │
│  └─────────────────────┘  └──────────────────────┘  └──────────────┘  │
└───────────────────────────────────────────────────────────────────────┘
                  ▲                      ▲                    ▲
                  │                      │                    │
┌─────────────────┼──────────────────────┼────────────────────┼─────────┐
│                 │    IMPLEMENTATION    │                    │         │
│  ┌──────────────┴──────┐  ┌────────────┴─────────────┐  ┌───┴──────┐  │
│  │ TemperaturePublisher│  │TemperatureSubscriberBase │  │Console   │  │
│  │       Base          │  │                          │  │Alert Svc │  │
│  └─────────────────────┘  └──────────────────────────┘  └──────────┘  │
│            ▲                          ▲                               │
│            │                          │                               │
│  ┌─────────┴────────┐     ┌───────────┼───────────────────┐           │
│  │    Thermostat    │     │           │           │       │           │
│  └──────────────────┘     ▼           ▼           ▼       ▼           │
│                        Heater      Logger      Cooler  AlertSystem    │
└───────────────────────────────────────────────────────────────────────┘
```

## 🎯 Design Patterns Used

### Observer Pattern
The core pattern - publishers notify subscribers of state changes without tight coupling.

### Template Method Pattern
Base classes (`TemperaturePublisherBase`, `TemperatureSubscriberBase`) define algorithm skeletons with customizable steps.

### Composite Pattern
`CompositeAlertService` aggregates multiple alert services.

## 📐 SOLID Principles

| Principle | Implementation |
|-----------|----------------|
| **S**ingle Responsibility | Each class has one reason to change |
| **O**pen/Closed | Add new subscribers without modifying existing code |
| **L**iskov Substitution | All derived classes are interchangeable with their base |
| **I**nterface Segregation | Small, focused interfaces (ITemperaturePublisher, ITemperatureSubscriber) |
| **D**ependency Inversion | High-level modules depend on abstractions, not concretions |

## 🚀 Extension Points

### Adding a New Subscriber

```csharp
public class MyNewDevice : TemperatureSubscriberBase
{
    public MyNewDevice(string name) : base(name) { }

    protected override void HandleTemperatureChange(
        ITemperaturePublisher? publisher, 
        TemperatureChangedEventArgs e)
    {
        // Your custom logic here
        Console.WriteLine($"Temperature is now {e.NewTemperature}°C");
    }
}
```

### Adding a New Publisher

```csharp
public class WeatherStation : TemperaturePublisherBase
{
    public WeatherStation(string name) : base(name) { }

    public void ReadExternalSensor(double reading)
    {
        Temperature = reading;  // Triggers event automatically
    }
}
```

### Adding a New Alert Service

```csharp
public class EmailAlertService : IAlertService
{
    public void SendAlert(string message, AlertSeverity severity)
    {
        // Send email notification
    }
}
```

## 🏃 Running the Demo

```bash
dotnet run
```

The demo showcases:
1. Basic publisher-subscriber interaction
2. Multiple subscribers with different behaviors
3. Dependency injection with alert services
4. IDisposable pattern for automatic cleanup

## 📚 Key C# Concepts Demonstrated

- **Events & Delegates**: Type-safe event handling
- **Generic Event Handlers**: `EventHandler<T>` pattern
- **Null-Conditional Operator**: Thread-safe event invocation (`?.Invoke`)
- **Pattern Matching**: `is` and `switch` expressions
- **Records & Immutability**: Immutable event args
- **IDisposable**: Proper resource cleanup
- **Abstract Classes**: Template method implementation
- **Interfaces**: Contract-based programming

## 📝 License

MIT License - Feel free to use for learning and projects.
