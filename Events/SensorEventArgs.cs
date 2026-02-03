namespace EventSample.Events;

// ============================================================================
// CUSTOM EVENT ARGS - BASE CLASS
// ============================================================================
// 
// WHY INHERIT FROM EventArgs?
// ----------------------------
// 1. Convention: All .NET event data classes derive from EventArgs
// 2. Type Safety: EventHandler<T> requires T : EventArgs
// 3. Extensibility: Can add properties without breaking existing subscribers
//
// C# MECHANISM: IMMUTABLE PATTERN (Records)
// ------------------------------------------
// Using C# record types provides:
// - Immutable by default (init-only properties)
// - Value-based equality
// - Built-in ToString(), GetHashCode(), Equals()
// - Concise syntax with positional parameters
//
// ============================================================================

/// <summary>
/// Base class for all sensor-related event arguments.
/// </summary>
/// <remarks>
/// <para>
/// Provides common properties for all sensor events, enabling:
/// <list type="bullet">
///   <item>Consistent timestamp tracking</item>
///   <item>Source identification</item>
///   <item>Polymorphic event handling</item>
/// </list>
/// </para>
/// </remarks>
public abstract class SensorEventArgs : EventArgs
{
    /// <summary>
    /// Gets the timestamp when the event occurred.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Gets the unique identifier of the source that raised this event.
    /// </summary>
    public string SourceId { get; }

    /// <summary>
    /// Initializes a new instance of SensorEventArgs.
    /// </summary>
    /// <param name="sourceId">The identifier of the event source.</param>
    protected SensorEventArgs(string sourceId)
    {
        Timestamp = DateTime.Now;
        SourceId = sourceId ?? string.Empty;
    }
}
