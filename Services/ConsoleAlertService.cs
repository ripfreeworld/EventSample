using EventSample.Abstractions;

namespace EventSample.Services;

// ============================================================================
// CONSOLE ALERT SERVICE - Concrete Implementation
// ============================================================================
//
// DEMONSTRATES: Dependency Inversion Principle
// ---------------------------------------------
// - Concrete implementation of IAlertService
// - Can be easily swapped for email, SMS, or push notifications
// - Enables easy testing via mock implementations
//
// FUTURE IMPLEMENTATIONS:
// -----------------------
// - EmailAlertService: Send email notifications
// - SmsAlertService: Send SMS messages
// - PushNotificationService: Mobile push notifications
// - SlackAlertService: Post to Slack channels
// - CompositeAlertService: Send to multiple channels
//
// ============================================================================

/// <summary>
/// A simple alert service that outputs to the console.
/// This is a default implementation for demonstration purposes.
/// </summary>
public class ConsoleAlertService : IAlertService
{
    /// <summary>
    /// Gets or sets the name/identifier for this alert service.
    /// </summary>
    public string ServiceName { get; set; } = "Console";

    /// <inheritdoc />
    public void SendAlert(string message, AlertSeverity severity)
    {
        var previousColor = Console.ForegroundColor;
        
        Console.ForegroundColor = severity switch
        {
            AlertSeverity.Critical => ConsoleColor.Red,
            AlertSeverity.Warning => ConsoleColor.Yellow,
            _ => ConsoleColor.Cyan
        };

        Console.WriteLine($"    [{ServiceName}] ALERT ({severity}): {message}");
        
        Console.ForegroundColor = previousColor;
    }
}

/// <summary>
/// A composite alert service that sends alerts to multiple services.
/// Demonstrates the Composite pattern.
/// </summary>
public class CompositeAlertService : IAlertService
{
    private readonly List<IAlertService> _services = [];

    /// <summary>
    /// Adds an alert service to the composite.
    /// </summary>
    public void AddService(IAlertService service)
    {
        _services.Add(service);
    }

    /// <summary>
    /// Removes an alert service from the composite.
    /// </summary>
    public bool RemoveService(IAlertService service)
    {
        return _services.Remove(service);
    }

    /// <inheritdoc />
    public void SendAlert(string message, AlertSeverity severity)
    {
        foreach (var service in _services)
        {
            try
            {
                service.SendAlert(message, severity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"    [CompositeAlert] Failed to send via {service.GetType().Name}: {ex.Message}");
            }
        }
    }
}
