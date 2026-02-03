using EventSample.Abstractions;
using EventSample.Events;

namespace EventSample.Subscribers;

// ============================================================================
// COOLER - Extended Subscriber Example
// ============================================================================
//
// DEMONSTRATES: Open/Closed Principle
// ------------------------------------
// - Added new functionality without modifying existing code
// - Reuses base class infrastructure
// - Shows inverse logic to Heater (turns on when hot)
//
// This class shows how easy it is to add new subscribers when the
// architecture is properly designed.
//
// ============================================================================

/// <summary>
/// Represents an air conditioner/cooler that responds to temperature changes.
/// Turns on when temperature rises above threshold, off when below.
/// </summary>
/// <remarks>
/// This is the inverse of <see cref="Heater"/> - demonstrates how the 
/// subscriber architecture enables easy extension with different behaviors.
/// </remarks>
public class Cooler : TemperatureSubscriberBase
{
    // ========================================
    // STATE & CONFIGURATION
    // ========================================
    
    private bool _isOn;

    /// <summary>
    /// Gets or sets the temperature threshold above which the cooler turns on.
    /// </summary>
    public double TurnOnThreshold { get; set; }

    /// <summary>
    /// Gets or sets the power level (1-100%).
    /// </summary>
    public int PowerLevel { get; set; }

    /// <summary>
    /// Gets whether the cooler is currently on.
    /// </summary>
    public bool IsOn => _isOn;

    // ========================================
    // CONSTRUCTOR
    // ========================================

    /// <summary>
    /// Creates a new Cooler with specified settings.
    /// </summary>
    /// <param name="name">Display name for the cooler.</param>
    /// <param name="turnOnThreshold">Temperature above which cooler turns on.</param>
    /// <param name="powerLevel">Initial power level (1-100%).</param>
    public Cooler(string name = "AC Unit", double turnOnThreshold = 25.0, int powerLevel = 50)
        : base(name)
    {
        TurnOnThreshold = turnOnThreshold;
        PowerLevel = Math.Clamp(powerLevel, 1, 100);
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
        bool shouldBeOn = e.NewTemperature > TurnOnThreshold;

        if (shouldBeOn && !_isOn)
        {
            TurnOn(e);
        }
        else if (!shouldBeOn && _isOn)
        {
            TurnOff(e);
        }
        else if (_isOn)
        {
            AdjustPower(e);
        }
        else
        {
            ReportStatus(e);
        }
    }

    // ========================================
    // COOLER-SPECIFIC METHODS
    // ========================================

    /// <summary>
    /// Turns the cooler on.
    /// </summary>
    protected virtual void TurnOn(TemperatureChangedEventArgs e)
    {
        _isOn = true;
        Console.WriteLine($"  ❄️ [{Name}] Temperature {e.NewTemperature:F1}°C > {TurnOnThreshold}°C → Turning ON at {PowerLevel}%!");
    }

    /// <summary>
    /// Turns the cooler off.
    /// </summary>
    protected virtual void TurnOff(TemperatureChangedEventArgs e)
    {
        _isOn = false;
        Console.WriteLine($"  🌡️ [{Name}] Temperature {e.NewTemperature:F1}°C <= {TurnOnThreshold}°C → Turning OFF");
    }

    /// <summary>
    /// Adjusts power level based on how far temperature is from threshold.
    /// </summary>
    protected virtual void AdjustPower(TemperatureChangedEventArgs e)
    {
        double excess = e.NewTemperature - TurnOnThreshold;
        int newPower = Math.Clamp((int)(50 + excess * 10), 1, 100);
        
        if (newPower != PowerLevel)
        {
            PowerLevel = newPower;
            Console.WriteLine($"  ⚡ [{Name}] Adjusting power to {PowerLevel}% for {e.NewTemperature:F1}°C");
        }
    }

    /// <summary>
    /// Reports the current status without state change.
    /// </summary>
    protected virtual void ReportStatus(TemperatureChangedEventArgs e)
    {
        Console.WriteLine($"  📊 [{Name}] Temperature {e.NewTemperature:F1}°C → Remaining OFF");
    }
}
