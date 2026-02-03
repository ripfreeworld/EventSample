using EventSample.Events;

namespace EventSample.Publishers;

// ============================================================================
// THERMOSTAT - Concrete Publisher Implementation
// ============================================================================
//
// DESIGN PATTERN: Observer Pattern - Concrete Subject
// ----------------------------------------------------
// - Inherits event publishing infrastructure from base class
// - Adds thermostat-specific functionality
// - Can be extended for different thermostat types
//
// EXTENSION EXAMPLES:
// -------------------
// - SmartThermostat: WiFi-connected, schedule support
// - ZoneThermostat: Controls multiple zones
// - LearningThermostat: AI-based temperature prediction
//
// ============================================================================

/// <summary>
/// Represents a thermostat that monitors temperature and raises events on changes.
/// This is a concrete PUBLISHER (Subject) in the Observer pattern.
/// </summary>
public class Thermostat : TemperaturePublisherBase
{
    // ========================================
    // THERMOSTAT-SPECIFIC PROPERTIES
    // ========================================
    
    /// <summary>
    /// Gets or sets the target temperature for the thermostat.
    /// </summary>
    public double TargetTemperature { get; set; }

    /// <summary>
    /// Gets or sets the acceptable temperature variance from target.
    /// </summary>
    public double Tolerance { get; set; }

    /// <summary>
    /// Gets the temperature unit used by this thermostat.
    /// </summary>
    public TemperatureUnit Unit { get; }

    /// <summary>
    /// Gets whether the current temperature is within acceptable range.
    /// </summary>
    public bool IsInRange => Math.Abs(Temperature - TargetTemperature) <= Tolerance;

    // ========================================
    // CONSTRUCTORS
    // ========================================

    /// <summary>
    /// Creates a new Thermostat with default settings.
    /// </summary>
    public Thermostat() 
        : this("Thermostat", 20.0)
    {
    }

    /// <summary>
    /// Creates a new Thermostat with specified settings.
    /// </summary>
    /// <param name="name">The display name for the thermostat.</param>
    /// <param name="initialTemperature">The initial temperature reading.</param>
    /// <param name="targetTemperature">The target temperature to maintain.</param>
    /// <param name="tolerance">The acceptable variance from target.</param>
    /// <param name="unit">The temperature unit.</param>
    public Thermostat(
        string name,
        double initialTemperature = 20.0,
        double targetTemperature = 22.0,
        double tolerance = 1.0,
        TemperatureUnit unit = TemperatureUnit.Celsius)
        : base(name, initialTemperature)
    {
        TargetTemperature = targetTemperature;
        Tolerance = tolerance;
        Unit = unit;
    }

    // ========================================
    // OVERRIDES (Extension of Base Behavior)
    // ========================================

    /// <inheritdoc />
    protected override TemperatureChangedEventArgs CreateEventArgs(double oldTemp, double newTemp)
    {
        return new TemperatureChangedEventArgs(Id, oldTemp, newTemp, Unit);
    }

    /// <inheritdoc />
    protected override void OnTemperatureChanging(double oldTemp, double newTemp)
    {
        // Could add logging, validation, or other pre-event processing
        base.OnTemperatureChanging(oldTemp, newTemp);
    }

    // ========================================
    // THERMOSTAT-SPECIFIC METHODS
    // ========================================

    /// <summary>
    /// Simulates a temperature reading from an external sensor.
    /// </summary>
    /// <param name="sensorReading">The temperature from the sensor.</param>
    public void UpdateFromSensor(double sensorReading)
    {
        Temperature = sensorReading;
    }

    /// <summary>
    /// Adjusts the target temperature by the specified amount.
    /// </summary>
    /// <param name="delta">The amount to adjust (positive or negative).</param>
    public void AdjustTarget(double delta)
    {
        TargetTemperature += delta;
    }
}
