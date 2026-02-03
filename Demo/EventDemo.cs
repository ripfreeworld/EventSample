using EventSample.Abstractions;
using EventSample.Publishers;
using EventSample.Services;
using EventSample.Subscribers;

namespace EventSample.Demo;

// ============================================================================
// DEMONSTRATION CLASS
// ============================================================================
//
// ARCHITECTURE OVERVIEW
// ---------------------
//
//  ┌───────────────────────────────────────────────────────────────────────┐
//  │                         ABSTRACTIONS LAYER                            │
//  │  ┌─────────────────────┐  ┌──────────────────────┐  ┌──────────────┐  │
//  │  │ ITemperaturePublisher│  │ ITemperatureSubscriber│  │ IAlertService│  │
//  │  └─────────────────────┘  └──────────────────────┘  └──────────────┘  │
//  └───────────────────────────────────────────────────────────────────────┘
//                    ▲                      ▲                    ▲
//                    │                      │                    │
//  ┌─────────────────┼──────────────────────┼────────────────────┼─────────┐
//  │                 │    IMPLEMENTATION    │                    │         │
//  │  ┌──────────────┴──────┐  ┌────────────┴─────────────┐  ┌───┴──────┐  │
//  │  │ TemperaturePublisher │  │TemperatureSubscriberBase │  │Console   │  │
//  │  │       Base           │  │                          │  │Alert Svc │  │
//  │  └──────────────────────┘  └──────────────────────────┘  └──────────┘  │
//  │            ▲                          ▲                                │
//  │            │                          │                                │
//  │  ┌─────────┴────────┐     ┌───────────┼───────────────────┐            │
//  │  │    Thermostat    │     │           │           │       │            │
//  │  └──────────────────┘     ▼           ▼           ▼       ▼            │
//  │                        Heater      Logger      Cooler  AlertSystem     │
//  └───────────────────────────────────────────────────────────────────────┘
//
// BENEFITS OF THIS ARCHITECTURE:
// ------------------------------
// 1. Loose Coupling: Publishers and subscribers know only abstractions
// 2. Open/Closed: Add new subscribers without modifying existing code
// 3. Single Responsibility: Each class has one reason to change
// 4. Testability: Easy to mock interfaces for unit testing
// 5. Extensibility: Simple to add new features and behaviors
//
// ============================================================================

/// <summary>
/// Demonstrates the event-driven architecture with various scenarios.
/// </summary>
public static class EventDemo
{
    /// <summary>
    /// Runs the complete demonstration.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║            C# EVENT-DRIVEN ARCHITECTURE DEMO                 ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

        DemoBasicUsage();
        Console.WriteLine();
        
        DemoMultipleSubscribers();
        Console.WriteLine();
        
        DemoAlertSystem();
        Console.WriteLine();
        
        DemoDisposablePattern();
    }

    /// <summary>
    /// Demonstrates basic publisher-subscriber interaction.
    /// </summary>
    private static void DemoBasicUsage()
    {
        Console.WriteLine("┌──────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│  DEMO 1: Basic Publisher-Subscriber Interaction              │");
        Console.WriteLine("└──────────────────────────────────────────────────────────────┘\n");

        // Create publisher
        var thermostat = new Thermostat("Living Room", initialTemperature: 22.0);
        Console.WriteLine($"Created: {thermostat.Name} (ID: {thermostat.Id})");

        // Create subscriber
        var heater = new Heater("Main Heater", turnOnThreshold: 20.0);
        Console.WriteLine($"Created: {heater.Name} (ID: {heater.Id})");

        // Subscribe
        Console.WriteLine("\n>> Subscribing heater to thermostat...");
        heater.Subscribe(thermostat);

        // Trigger events
        Console.WriteLine("\n>> Changing temperatures...");
        thermostat.Temperature = 18.0;  // Below threshold → heater ON
        thermostat.Temperature = 22.0;  // Above threshold → heater OFF
        thermostat.Temperature = 19.0;  // Below threshold → heater ON

        // Unsubscribe
        Console.WriteLine("\n>> Unsubscribing...");
        heater.Unsubscribe(thermostat);
        
        Console.WriteLine("\n>> Changing temperature (no subscribers)...");
        thermostat.Temperature = 15.0;  // No output - unsubscribed
        Console.WriteLine("   (No output - heater is unsubscribed)");
    }

    /// <summary>
    /// Demonstrates multiple subscribers with different behaviors.
    /// </summary>
    private static void DemoMultipleSubscribers()
    {
        Console.WriteLine("┌──────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│  DEMO 2: Multiple Subscribers (Heater, Cooler, Logger)       │");
        Console.WriteLine("└──────────────────────────────────────────────────────────────┘\n");

        var thermostat = new Thermostat("Office", initialTemperature: 22.0);
        
        // Create diverse subscribers
        var heater = new Heater("Office Heater", turnOnThreshold: 18.0);
        var cooler = new Cooler("Office AC", turnOnThreshold: 26.0);
        var logger = new Logger("TEMP");

        // Subscribe all
        Console.WriteLine(">> Subscribing all devices...\n");
        heater.Subscribe(thermostat);
        cooler.Subscribe(thermostat);
        logger.Subscribe(thermostat);

        // Simulate temperature changes through the day
        Console.WriteLine("\n>> Morning: Temperature rising...");
        thermostat.Temperature = 24.0;

        Console.WriteLine("\n>> Midday: Getting hot...");
        thermostat.Temperature = 28.0;

        Console.WriteLine("\n>> Afternoon: Very hot...");
        thermostat.Temperature = 32.0;

        Console.WriteLine("\n>> Evening: Cooling down...");
        thermostat.Temperature = 20.0;

        Console.WriteLine("\n>> Night: Cold...");
        thermostat.Temperature = 16.0;

        // Cleanup
        heater.Unsubscribe(thermostat);
        cooler.Unsubscribe(thermostat);
        logger.Unsubscribe(thermostat);
    }

    /// <summary>
    /// Demonstrates the alert system with dependency injection.
    /// </summary>
    private static void DemoAlertSystem()
    {
        Console.WriteLine("┌──────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│  DEMO 3: Alert System with Dependency Injection              │");
        Console.WriteLine("└──────────────────────────────────────────────────────────────┘\n");

        var thermostat = new Thermostat("Server Room", initialTemperature: 22.0);
        
        // Create alert service (could be injected via DI container)
        var alertService = new ConsoleAlertService { ServiceName = "Ops Center" };
        
        // Create alert system with injected service
        var alertSystem = new AlertSystem(
            name: "Server Monitor",
            warningThreshold: 28.0,
            criticalThreshold: 35.0,
            alertService: alertService)
        {
            AlertCooldown = TimeSpan.Zero  // Disable cooldown for demo
        };

        Console.WriteLine($"Alert thresholds: Warning={alertSystem.WarningThreshold}°C, Critical={alertSystem.CriticalThreshold}°C\n");

        alertSystem.Subscribe(thermostat);

        Console.WriteLine("\n>> Normal operation...");
        thermostat.Temperature = 25.0;  // No alert

        Console.WriteLine("\n>> Temperature rising - Warning threshold...");
        thermostat.Temperature = 30.0;  // Warning alert

        Console.WriteLine("\n>> Temperature critical!");
        thermostat.Temperature = 38.0;  // Critical alert

        Console.WriteLine("\n>> Temperature returning to normal...");
        thermostat.Temperature = 24.0;  // No alert

        alertSystem.Unsubscribe(thermostat);
    }

    /// <summary>
    /// Demonstrates the IDisposable pattern for automatic cleanup.
    /// </summary>
    private static void DemoDisposablePattern()
    {
        Console.WriteLine("┌──────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│  DEMO 4: IDisposable Pattern (Automatic Cleanup)             │");
        Console.WriteLine("└──────────────────────────────────────────────────────────────┘\n");

        var thermostat = new Thermostat("Warehouse", initialTemperature: 20.0);

        // Using 'using' statement for automatic disposal
        Console.WriteLine(">> Creating scoped subscribers with 'using' statement...");
        
        using (var scopedHeater = new Heater("Temp Heater", 18.0))
        {
            scopedHeater.Subscribe(thermostat);
            
            Console.WriteLine("\n>> Inside scope - temperature changes are handled:");
            thermostat.Temperature = 15.0;
            thermostat.Temperature = 22.0;
            
            Console.WriteLine("\n>> Exiting scope (Dispose called automatically)...");
        }
        
        Console.WriteLine("\n>> After scope - subscriber was automatically unsubscribed:");
        thermostat.Temperature = 10.0;
        Console.WriteLine("   (No output - heater was disposed and unsubscribed)");
    }
}
