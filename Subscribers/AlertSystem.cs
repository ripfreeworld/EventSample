using EventSample.Abstractions;
using EventSample.Events;

namespace EventSample.Subscribers;

// ============================================================================
// ALERT SYSTEM - Advanced Subscriber Example
// ============================================================================
//
// DEMONSTRATES: Dependency Injection & Complex Behavior
// ------------------------------------------------------
// - Uses IAlertService abstraction for notifications
// - Shows multi-threshold logic (warning + critical)
// - Demonstrates how to integrate with external services
//
// SOLID PRINCIPLES:
// -----------------
// - Dependency Inversion: Depends on IAlertService, not concrete implementation
// - Single Responsibility: Only handles alert logic, delegates notifications
// - Open/Closed: Can use different alert services without modification
//
// ============================================================================

/// <summary>
/// Monitors temperature and sends alerts when thresholds are exceeded.
/// Demonstrates dependency injection and complex subscriber behavior.
/// </summary>
public class AlertSystem : TemperatureSubscriberBase
{
    // ========================================
    // DEPENDENCIES & CONFIGURATION
    // ========================================

    private readonly IAlertService? _alertService;
    
    /// <summary>
    /// Gets or sets the temperature threshold for warnings.
    /// </summary>
    public double WarningThreshold { get; set; }

    /// <summary>
    /// Gets or sets the temperature threshold for critical alerts.
    /// </summary>
    public double CriticalThreshold { get; set; }

    /// <summary>
    /// Gets or sets the minimum interval between alerts (to prevent spam).
    /// </summary>
    public TimeSpan AlertCooldown { get; set; } = TimeSpan.FromMinutes(1);

    private DateTime _lastAlertTime = DateTime.MinValue;
    private AlertSeverity _lastAlertSeverity = AlertSeverity.Info;

    // ========================================
    // CONSTRUCTOR
    // ========================================

    /// <summary>
    /// Creates a new AlertSystem with specified thresholds.
    /// </summary>
    /// <param name="name">Display name for the alert system.</param>
    /// <param name="warningThreshold">Temperature for warning alerts.</param>
    /// <param name="criticalThreshold">Temperature for critical alerts.</param>
    /// <param name="alertService">Optional alert service for sending notifications.</param>
    public AlertSystem(
        string name = "Alert System",
        double warningThreshold = 30.0,
        double criticalThreshold = 40.0,
        IAlertService? alertService = null)
        : base(name)
    {
        WarningThreshold = warningThreshold;
        CriticalThreshold = criticalThreshold;
        _alertService = alertService;
    }

    // ========================================
    // TEMPERATURE HANDLING (Core Logic)
    // ========================================

    /// <inheritdoc />
    protected override void HandleTemperatureChange(
        ITemperaturePublisher? publisher, 
        TemperatureChangedEventArgs e)
    {
        var severity = DetermineSeverity(e.NewTemperature);
        
        if (ShouldSendAlert(severity))
        {
            SendAlert(e, severity);
        }
    }

    // ========================================
    // ALERT LOGIC
    // ========================================

    /// <summary>
    /// Determines the alert severity based on current temperature.
    /// </summary>
    protected virtual AlertSeverity DetermineSeverity(double temperature)
    {
        if (temperature >= CriticalThreshold)
            return AlertSeverity.Critical;
        
        if (temperature >= WarningThreshold)
            return AlertSeverity.Warning;
        
        return AlertSeverity.Info;
    }

    /// <summary>
    /// Determines if an alert should be sent based on cooldown and severity change.
    /// </summary>
    protected virtual bool ShouldSendAlert(AlertSeverity severity)
    {
        // Always send critical alerts
        if (severity == AlertSeverity.Critical)
            return true;

        // Skip info-level (no alert needed)
        if (severity == AlertSeverity.Info)
            return false;

        // Check cooldown for warnings
        if (DateTime.Now - _lastAlertTime < AlertCooldown && _lastAlertSeverity >= severity)
            return false;

        return true;
    }

    /// <summary>
    /// Sends an alert notification.
    /// </summary>
    protected virtual void SendAlert(TemperatureChangedEventArgs e, AlertSeverity severity)
    {
        _lastAlertTime = DateTime.Now;
        _lastAlertSeverity = severity;

        string icon = severity switch
        {
            AlertSeverity.Critical => "🚨",
            AlertSeverity.Warning => "⚠️",
            _ => "ℹ️"
        };

        string message = $"Temperature {severity}: {e.NewTemperature:F1}°C " +
                        $"(Threshold: {(severity == AlertSeverity.Critical ? CriticalThreshold : WarningThreshold)}°C)";

        Console.WriteLine($"  {icon} [{Name}] {message}");

        // Use injected service if available
        _alertService?.SendAlert(message, severity);
    }
}
