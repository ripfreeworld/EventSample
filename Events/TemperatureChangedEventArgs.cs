namespace EventSample.Events;

// ============================================================================
// TEMPERATURE CHANGED EVENT ARGS
// ============================================================================
//
// DESIGN PRINCIPLES:
// ------------------
// 1. Immutability: Properties are get-only, set via constructor
// 2. Single Responsibility: Only contains temperature change data
// 3. Inheritance: Extends SensorEventArgs for common sensor properties
//
// THREAD SAFETY:
// --------------
// Immutable objects are inherently thread-safe since their state
// cannot be modified after construction.
//
// ============================================================================

/// <summary>
/// Contains data for the TemperatureChanged event.
/// Immutable by design - properties can only be set via constructor.
/// </summary>
public class TemperatureChangedEventArgs : SensorEventArgs
{
    /// <summary>
    /// Gets the temperature before the change.
    /// </summary>
    public double OldTemperature { get; }

    /// <summary>
    /// Gets the temperature after the change.
    /// </summary>
    public double NewTemperature { get; }

    /// <summary>
    /// Gets the temperature unit (Celsius, Fahrenheit, Kelvin).
    /// </summary>
    public TemperatureUnit Unit { get; }

    /// <summary>
    /// Gets the temperature difference (NewTemperature - OldTemperature).
    /// </summary>
    public double Delta => NewTemperature - OldTemperature;

    /// <summary>
    /// Gets whether the temperature increased.
    /// </summary>
    public bool IsIncreasing => Delta > 0;

    /// <summary>
    /// Gets whether the temperature decreased.
    /// </summary>
    public bool IsDecreasing => Delta < 0;

    /// <summary>
    /// Creates a new instance of TemperatureChangedEventArgs.
    /// </summary>
    /// <param name="sourceId">The identifier of the temperature source.</param>
    /// <param name="oldTemp">The previous temperature value.</param>
    /// <param name="newTemp">The new temperature value.</param>
    /// <param name="unit">The temperature unit (default: Celsius).</param>
    public TemperatureChangedEventArgs(
        string sourceId,
        double oldTemp, 
        double newTemp,
        TemperatureUnit unit = TemperatureUnit.Celsius) 
        : base(sourceId)
    {
        OldTemperature = oldTemp;
        NewTemperature = newTemp;
        Unit = unit;
    }

    /// <summary>
    /// Returns a formatted string representation of the temperature change.
    /// </summary>
    public override string ToString()
    {
        string unitSymbol = Unit switch
        {
            TemperatureUnit.Celsius => "°C",
            TemperatureUnit.Fahrenheit => "°F",
            TemperatureUnit.Kelvin => "K",
            _ => "°"
        };
        
        return $"{OldTemperature:F1}{unitSymbol} → {NewTemperature:F1}{unitSymbol} (Δ{Delta:+0.0;-0.0}{unitSymbol})";
    }
}

/// <summary>
/// Defines temperature measurement units.
/// </summary>
public enum TemperatureUnit
{
    /// <summary>Celsius scale.</summary>
    Celsius,
    
    /// <summary>Fahrenheit scale.</summary>
    Fahrenheit,
    
    /// <summary>Kelvin scale.</summary>
    Kelvin
}
