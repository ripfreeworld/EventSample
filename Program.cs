using EventSample.Demo;

namespace EventSample;

/// <summary>
/// Entry point for the Event Sample application.
/// </summary>
class Program
{
    /// <summary>
    /// Main entry point.
    /// </summary>
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine();
        EventDemo.Run();
        Console.WriteLine();
        
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                      DEMO COMPLETE                           ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
