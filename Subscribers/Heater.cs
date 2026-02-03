using EventSample.Abstractions;
using EventSample.Events;

namespace EventSample.Subscribers;

// ============================================================================
// HEATER - Concrete Subscriber Implementation
// ============================================================================
//
// DESIGN PATTERN: Observer Pattern - Concrete Observer
// -----------------------------------------------------
// - Inherits subscription infrastructure from base class
// - Implements specific reaction logic (turn on/off based on threshold)
// - Demonstrates stateful subscriber behavior
//
// EXTENSION POSSIBILITIES:
// ------------------------
// - Add power levels (Low/Medium/High)
// - Add scheduling (turn on only during certain hours)
// - Add hysteresis to prevent rapid on/off cycling
// - Add energy consumption tracking
//
// ============================================================================

/// <summary>
/// Represents a heater that responds to temperature changes.
/// Turns on when temperature falls below threshold, off when above.
/// </summary>
public class Heater : TemperatureSubscriberBase
{
    // ========================================
    // STATE & CONFIGURATION
    // ========================================
    
    private bool _isOn;

    /// <summary>
    /// Gets or sets the temperature threshold below which the heater turns on.
    /// </summary>
    public double TurnOnThreshold { get; set; }

    /// <summary>
    /// Gets whether the heater is currently on.
    /// </summary>
    public bool IsOn => _isOn;

    // ========================================
    // CONSTRUCTOR
    // ========================================

    /// <summary>
    /// Creates a new Heater with specified settings.
    /// </summary>
    /// <param name="name">Display name for the heater.</param>
    /// <param name="turnOnThreshold">Temperature below which heater turns on.</param>
    public Heater(string name = "Heater", double turnOnThreshold = 20.0)
        : base(name)
    {
        TurnOnThreshold = turnOnThreshold;
        _isOn = false;
    }

    // ========================================
    // TEMPERATURE HANDLING (Core Logic)
    // ========================================

    /// <inheritdoc />
    protected override void HandleTemperatureChange(
        ITemperaturePublisher? publisher, 
        TemperatureChangedEventArgs e)
    {
        bool shouldBeOn = e.NewTemperature < TurnOnThreshold;

        if (shouldBeOn && !_isOn)
        {
            TurnOn(e);
        }
        else if (!shouldBeOn && _isOn)
        {
            TurnOff(e);
        }
        else
        {
            ReportStatus(e);
        }
    }

    // ========================================
    // HEATER-SPECIFIC METHODS
    // ========================================

    /// <summary>
    /// Turns the heater on.
    /// </summary>
    protected virtual void TurnOn(TemperatureChangedEventArgs e)
    {
        _isOn = true;
        Console.WriteLine($"  🔥 [{Name}] Temperature {e.NewTemperature:F1}°C < {TurnOnThreshold}°C → Turning ON!");
    }

    /// <summary>
    /// Turns the heater off.
    /// </summary>
    protected virtual void TurnOff(TemperatureChangedEventArgs e)
    {
        _isOn = false;
        Console.WriteLine($"  ❄️ [{Name}] Temperature {e.NewTemperature:F1}°C >= {TurnOnThreshold}°C → Turning OFF");
    }

    /// <summary>
    /// Reports the current status without state change.
    /// </summary>
    protected virtual void ReportStatus(TemperatureChangedEventArgs e)
    {
        string status = _isOn ? "ON" : "OFF";
        Console.WriteLine($"  📊 [{Name}] Temperature {e.NewTemperature:F1}°C → Remaining {status}");
    }
}
