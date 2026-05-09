using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Screens;

namespace SpireSkeleton.Terminal;

public static class Program
{
    public static int Main(string[] args)
    {
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        try
        {
            EnableVirtualTerminalProcessing();
        }
        catch
        {
        }

        var renderer = new ConsoleRenderer();
        var manager = new ScreenManager(new MainMenuScreen(renderer));

        try
        {
            while (!manager.Quit)
            {
                manager.Step();
            }
        }
        finally
        {
            renderer.RestoreCursor();
            System.Console.Clear();
        }

        return 0;
    }

    private static void EnableVirtualTerminalProcessing()
    {
        if (!OperatingSystem.IsWindows()) return;
        var handle = NativeWindows.GetStdHandle(-11);
        if (NativeWindows.GetConsoleMode(handle, out var mode))
        {
            NativeWindows.SetConsoleMode(handle, mode | 0x0004);
        }
    }
}

internal static class NativeWindows
{
    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr GetStdHandle(int nStdHandle);

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    public static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    public static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
}
