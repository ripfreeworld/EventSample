namespace EventSample.Abstractions;

/// <summary>
/// Defines the contract for a temperature publisher (Subject in Observer pattern).
/// </summary>
/// <remarks>
/// <para>
/// <b>Design Pattern:</b> Observer Pattern - Subject Interface
/// </para>
/// <para>
/// This interface enables:
/// <list type="bullet">
///   <item>Loose coupling between publishers and subscribers</item>
///   <item>Easy mocking for unit tests</item>
///   <item>Multiple publisher implementations (Thermostat, Sensor, etc.)</item>
/// </list>
/// </para>
/// </remarks>
public interface ITemperaturePublisher
{
    /// <summary>
    /// Occurs when the temperature changes.
    /// </summary>
    event EventHandler<Events.TemperatureChangedEventArgs>? TemperatureChanged;

    /// <summary>
    /// Gets or sets the current temperature.
    /// </summary>
    double Temperature { get; set; }

    /// <summary>
    /// Gets the unique identifier for this publisher.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Gets the display name for this publisher.
    /// </summary>
    string Name { get; }
}
