namespace EventSample.Abstractions;

/// <summary>
/// Defines the contract for an alert notification service.
/// </summary>
/// <remarks>
/// <para>
/// <b>Design Principle:</b> Dependency Inversion Principle (DIP)
/// </para>
/// <para>
/// High-level modules (subscribers) should not depend on low-level modules 
/// (concrete notification implementations). Both should depend on abstractions.
/// </para>
/// </remarks>
public interface IAlertService
{
    /// <summary>
    /// Sends an alert notification.
    /// </summary>
    /// <param name="message">The alert message to send.</param>
    /// <param name="severity">The severity level of the alert.</param>
    void SendAlert(string message, AlertSeverity severity);
}

/// <summary>
/// Defines the severity levels for alerts.
/// </summary>
public enum AlertSeverity
{
    /// <summary>Informational message.</summary>
    Info,
    
    /// <summary>Warning that requires attention.</summary>
    Warning,
    
    /// <summary>Critical alert requiring immediate action.</summary>
    Critical
}
