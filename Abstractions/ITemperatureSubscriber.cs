namespace EventSample.Abstractions;

/// <summary>
/// Defines the contract for a temperature subscriber (Observer in Observer pattern).
/// </summary>
/// <remarks>
/// <para>
/// <b>Design Pattern:</b> Observer Pattern - Observer Interface
/// </para>
/// <para>
/// Benefits:
/// <list type="bullet">
///   <item>Standardized subscription management</item>
///   <item>Enables subscriber collections and batch operations</item>
///   <item>Facilitates testing and mocking</item>
/// </list>
/// </para>
/// </remarks>
public interface ITemperatureSubscriber
{
    /// <summary>
    /// Gets the unique identifier for this subscriber.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Gets the display name for this subscriber.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets whether this subscriber is currently subscribed to a publisher.
    /// </summary>
    bool IsSubscribed { get; }

    /// <summary>
    /// Subscribes to temperature changes from the specified publisher.
    /// </summary>
    /// <param name="publisher">The temperature publisher to monitor.</param>
    void Subscribe(ITemperaturePublisher publisher);

    /// <summary>
    /// Unsubscribes from temperature changes.
    /// </summary>
    /// <param name="publisher">The temperature publisher to stop monitoring.</param>
    void Unsubscribe(ITemperaturePublisher publisher);
}
