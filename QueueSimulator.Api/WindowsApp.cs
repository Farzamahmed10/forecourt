using System.ComponentModel;
using System.Diagnostics;

namespace QueueSimulator.Api;

/// <summary>What the double-clicked .exe does once the server is ready.</summary>
public static class WindowsApp
{
    public static void OpenBrowser(string address)
    {
        Console.WriteLine($"forecourt is running at {address}");
        Console.WriteLine("Keep this window open. Close it to stop forecourt.");
        try
        {
            Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
        }
        catch (Win32Exception)
        {
            Console.WriteLine("Your browser did not open. Copy the address above into it.");
        }
    }
}
