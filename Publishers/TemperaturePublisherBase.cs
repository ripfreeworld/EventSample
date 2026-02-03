using EventSample.Abstractions;
using EventSample.Events;

namespace EventSample.Publishers;

// ============================================================================
// PUBLISHER BASE CLASS
// ============================================================================
//
// DESIGN PATTERN: Template Method Pattern
// ----------------------------------------
// - Defines skeleton of event publishing algorithm
// - Derived classes can override specific steps
// - Promotes code reuse and consistency
//
// SOLID PRINCIPLES:
// -----------------
// - Single Responsibility: Base class handles event mechanics
// - Open/Closed: Open for extension via inheritance
// - Liskov Substitution: All derived publishers are interchangeable
//
// ============================================================================

/// <summary>
/// Abstract base class for temperature publishers.
/// Provides common event publishing infrastructure.
/// </summary>
public abstract class TemperaturePublisherBase : ITemperaturePublisher
{
    // ========================================
    // PRIVATE BACKING FIELDS
    // ========================================
    private double _temperature;
    private readonly double _epsilon;

    // ========================================
    // IDENTITY PROPERTIES
    // ========================================
    
    /// <inheritdoc />
    public string Id { get; }
    
    /// <inheritdoc />
    public string Name { get; }

    // ========================================
    // EVENT DECLARATION
    // ========================================
    // 
    // EventHandler<T> is a built-in generic delegate:
    //   public delegate void EventHandler<TEventArgs>(object? sender, TEventArgs e);
    //
    /// <inheritdoc />
    public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;

    // ========================================
    // CONSTRUCTOR
    // ========================================
    
    /// <summary>
    /// Initializes a new instance of TemperaturePublisherBase.
    /// </summary>
    /// <param name="name">The display name for this publisher.</param>
    /// <param name="initialTemperature">The initial temperature value.</param>
    /// <param name="epsilon">The minimum change threshold to trigger events.</param>
    protected TemperaturePublisherBase(
        string name, 
        double initialTemperature = 20.0,
        double epsilon = 0.001)
    {
        Id = Guid.NewGuid().ToString("N")[..8];
        Name = name;
        _temperature = initialTemperature;
        _epsilon = epsilon;
    }

    // ========================================
    // TEMPERATURE PROPERTY
    // ========================================
    
    /// <inheritdoc />
    public double Temperature
    {
        get => _temperature;
        set
        {
            // Only raise event if value actually changed
            if (Math.Abs(_temperature - value) > _epsilon)
            {
                double oldTemp = _temperature;
                _temperature = value;

                // Allow derived classes to perform additional processing
                OnTemperatureChanging(oldTemp, value);

                // Raise the event
                OnTemperatureChanged(CreateEventArgs(oldTemp, value));
            }
        }
    }

    // ========================================
    // PROTECTED VIRTUAL METHODS (Extension Points)
    // ========================================

    /// <summary>
    /// Called before the temperature changed event is raised.
    /// Override to add pre-event processing.
    /// </summary>
    protected virtual void OnTemperatureChanging(double oldTemp, double newTemp)
    {
        // Base implementation does nothing - extension point for derived classes
    }

    /// <summary>
    /// Creates the event arguments for a temperature change.
    /// Override to customize event args creation.
    /// </summary>
    protected virtual TemperatureChangedEventArgs CreateEventArgs(double oldTemp, double newTemp)
    {
        return new TemperatureChangedEventArgs(Id, oldTemp, newTemp);
    }

    /// <summary>
    /// Raises the TemperatureChanged event.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Thread Safety:</b> Uses null-conditional operator (?.) for atomic invocation.
    /// </para>
    /// <para>
    /// <b>Why protected virtual?</b>
    /// <list type="bullet">
    ///   <item>protected: Derived classes can raise the event</item>
    ///   <item>virtual: Derived classes can customize event raising behavior</item>
    /// </list>
    /// </para>
    /// </remarks>
    protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
    {
        // Null-conditional operator for thread-safe invocation
        TemperatureChanged?.Invoke(this, e);
    }
}
