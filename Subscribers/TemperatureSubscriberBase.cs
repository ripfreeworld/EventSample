using EventSample.Abstractions;
using EventSample.Events;

namespace EventSample.Subscribers;

// ============================================================================
// SUBSCRIBER BASE CLASS
// ============================================================================
//
// DESIGN PATTERN: Template Method Pattern
// ----------------------------------------
// - Defines the subscription/unsubscription algorithm skeleton
// - Derived classes implement HandleTemperatureChange() for specific behavior
// - Ensures consistent subscription management across all subscribers
//
// SOLID PRINCIPLES:
// -----------------
// - Single Responsibility: Handles subscription lifecycle only
// - Open/Closed: Open for extension via abstract method
// - Liskov Substitution: All derived subscribers are interchangeable
// - Interface Segregation: Implements focused ITemperatureSubscriber
// - Dependency Inversion: Depends on ITemperaturePublisher abstraction
//
// MEMORY LEAK PREVENTION:
// -----------------------
// Events create strong references from publisher to subscriber.
// Always call Unsubscribe() when subscriber is no longer needed,
// or use weak event patterns for long-lived publishers.
//
// ============================================================================

/// <summary>
/// Abstract base class for temperature subscribers (observers).
/// Provides common subscription infrastructure and lifecycle management.
/// </summary>
public abstract class TemperatureSubscriberBase : ITemperatureSubscriber, IDisposable
{
    // ========================================
    // PRIVATE FIELDS
    // ========================================
    private ITemperaturePublisher? _currentPublisher;
    private bool _disposed;

    // ========================================
    // IDENTITY PROPERTIES
    // ========================================
    
    /// <inheritdoc />
    public string Id { get; }
    
    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public bool IsSubscribed => _currentPublisher != null;

    /// <summary>
    /// Gets the publisher this subscriber is currently monitoring.
    /// </summary>
    protected ITemperaturePublisher? CurrentPublisher => _currentPublisher;

    // ========================================
    // CONSTRUCTOR
    // ========================================
    
    /// <summary>
    /// Initializes a new instance of TemperatureSubscriberBase.
    /// </summary>
    /// <param name="name">The display name for this subscriber.</param>
    protected TemperatureSubscriberBase(string name)
    {
        Id = Guid.NewGuid().ToString("N")[..8];
        Name = name;
    }

    // ========================================
    // SUBSCRIPTION MANAGEMENT
    // ========================================

    /// <inheritdoc />
    public virtual void Subscribe(ITemperaturePublisher publisher)
    {
        ArgumentNullException.ThrowIfNull(publisher);
        
        // Prevent double subscription
        if (_currentPublisher == publisher)
        {
            OnAlreadySubscribed(publisher);
            return;
        }

        // Unsubscribe from previous publisher if any
        if (_currentPublisher != null)
        {
            Unsubscribe(_currentPublisher);
        }

        _currentPublisher = publisher;
        publisher.TemperatureChanged += OnTemperatureChangedInternal;
        
        OnSubscribed(publisher);
    }

    /// <inheritdoc />
    public virtual void Unsubscribe(ITemperaturePublisher publisher)
    {
        ArgumentNullException.ThrowIfNull(publisher);
        
        if (_currentPublisher != publisher)
        {
            return;
        }

        publisher.TemperatureChanged -= OnTemperatureChangedInternal;
        _currentPublisher = null;
        
        OnUnsubscribed(publisher);
    }

    // ========================================
    // EVENT HANDLING
    // ========================================
    
    /// <summary>
    /// Internal handler that wraps the abstract method.
    /// </summary>
    private void OnTemperatureChangedInternal(object? sender, TemperatureChangedEventArgs e)
    {
        try
        {
            HandleTemperatureChange(sender as ITemperaturePublisher, e);
        }
        catch (Exception ex)
        {
            OnHandlerError(ex, e);
        }
    }

    /// <summary>
    /// When overridden in a derived class, handles temperature change events.
    /// This is the main extension point for subscriber behavior.
    /// </summary>
    /// <param name="publisher">The publisher that raised the event.</param>
    /// <param name="e">The event data containing temperature information.</param>
    protected abstract void HandleTemperatureChange(
        ITemperaturePublisher? publisher, 
        TemperatureChangedEventArgs e);

    // ========================================
    // LIFECYCLE HOOKS (Extension Points)
    // ========================================

    /// <summary>
    /// Called after successfully subscribing to a publisher.
    /// Override to add custom behavior.
    /// </summary>
    protected virtual void OnSubscribed(ITemperaturePublisher publisher)
    {
        Console.WriteLine($"[{Name}] Subscribed to {publisher.Name}");
    }

    /// <summary>
    /// Called after unsubscribing from a publisher.
    /// Override to add custom behavior.
    /// </summary>
    protected virtual void OnUnsubscribed(ITemperaturePublisher publisher)
    {
        Console.WriteLine($"[{Name}] Unsubscribed from {publisher.Name}");
    }

    /// <summary>
    /// Called when attempting to subscribe to an already-subscribed publisher.
    /// </summary>
    protected virtual void OnAlreadySubscribed(ITemperaturePublisher publisher)
    {
        Console.WriteLine($"[{Name}] Already subscribed to {publisher.Name}");
    }

    /// <summary>
    /// Called when an exception occurs in the event handler.
    /// Override to add custom error handling.
    /// </summary>
    protected virtual void OnHandlerError(Exception ex, TemperatureChangedEventArgs e)
    {
        Console.WriteLine($"[{Name}] Error handling event: {ex.Message}");
    }

    // ========================================
    // IDisposable IMPLEMENTATION
    // ========================================

    /// <summary>
    /// Disposes the subscriber and unsubscribes from any publishers.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Performs cleanup of managed and unmanaged resources.
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing && _currentPublisher != null)
        {
            Unsubscribe(_currentPublisher);
        }

        _disposed = true;
    }
}
