using EventSample.Abstractions;
using EventSample.Events;

namespace EventSample.Subscribers;

// ============================================================================
// LOGGER - Concrete Subscriber Implementation
// ============================================================================
//
// DESIGN PATTERN: Observer Pattern - Concrete Observer
// -----------------------------------------------------
// - Demonstrates subscriber for logging/monitoring purposes
// - Stateless operation (just logs events)
// - Can be extended to log to file, database, or remote service
//
// C# MECHANISM: CLOSURES & LAMBDA EXPRESSIONS
// --------------------------------------------
// This class demonstrates how captured variables work:
// - Instance fields are captured in the handler closure
// - The _logPrefix is accessible within HandleTemperatureChange
//
// EXTENSION POSSIBILITIES:
// ------------------------
// - Add log levels (Debug, Info, Warning, Error)
// - Add file output with rotation
// - Add structured logging (JSON format)
// - Add async logging for performance
//
// ============================================================================

/// <summary>
/// Logs temperature changes to console.
/// Demonstrates a simple, stateless subscriber.
/// </summary>
public class Logger : TemperatureSubscriberBase
{
    // ========================================
    // CONFIGURATION
    // ========================================

    /// <summary>
    /// Gets the prefix used in log messages.
    /// </summary>
    public string LogPrefix { get; }

    /// <summary>
    /// Gets or sets whether to include timestamp in log messages.
    /// </summary>
    public bool IncludeTimestamp { get; set; } = true;

    /// <summary>
    /// Gets or sets the log level filter.
    /// </summary>
    public LogLevel MinimumLevel { get; set; } = LogLevel.Info;

    // ========================================
    // CONSTRUCTOR
    // ========================================

    /// <summary>
    /// Creates a new Logger with the specified prefix.
    /// </summary>
    /// <param name="prefix">The prefix to display in log messages.</param>
    public Logger(string prefix = "LOG")
        : base($"Logger:{prefix}")
    {
        LogPrefix = prefix;
    }

    // ========================================
    // TEMPERATURE HANDLING (Core Logic)
    // ========================================

    /// <inheritdoc />
    protected override void HandleTemperatureChange(
        ITemperaturePublisher? publisher, 
        TemperatureChangedEventArgs e)
    {
        string timestamp = IncludeTimestamp ? $"{e.Timestamp:HH:mm:ss} | " : "";
        
        Console.WriteLine(
            $"  📝 [{LogPrefix}] {timestamp}" +
            $"Temp: {e.OldTemperature:F1}°C → {e.NewTemperature:F1}°C " +
            $"(Δ{e.Delta:+0.0;-0.0}°C)");
    }

    // ========================================
    // ADDITIONAL LOGGING METHODS
    // ========================================

    /// <summary>
    /// Logs a custom message with the configured prefix.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="level">The log level.</param>
    public void Log(string message, LogLevel level = LogLevel.Info)
    {
        if (level < MinimumLevel) return;

        string levelIcon = level switch
        {
            LogLevel.Debug => "🔍",
            LogLevel.Info => "📝",
            LogLevel.Warning => "⚠️",
            LogLevel.Error => "❌",
            _ => "📝"
        };

        string timestamp = IncludeTimestamp ? $"{DateTime.Now:HH:mm:ss} | " : "";
        Console.WriteLine($"  {levelIcon} [{LogPrefix}] {timestamp}{message}");
    }
}

/// <summary>
/// Defines log severity levels.
/// </summary>
public enum LogLevel
{
    /// <summary>Detailed debugging information.</summary>
    Debug = 0,
    
    /// <summary>General informational messages.</summary>
    Info = 1,
    
    /// <summary>Warning conditions.</summary>
    Warning = 2,
    
    /// <summary>Error conditions.</summary>
    Error = 3
}
