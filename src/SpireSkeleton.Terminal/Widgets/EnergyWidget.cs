using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class EnergyWidget
{
    public static string Render(int current, int max)
    {
        var filled = new string('#', current);
        var empty = new string('-', Math.Max(0, max - current));
        return $"{AnsiColors.BrightYellow}[{filled}{AnsiColors.Gray}{empty}{AnsiColors.BrightYellow}]{AnsiColors.Reset} {AnsiColors.BrightWhite}{current}{AnsiColors.Gray}/{max}{AnsiColors.Reset}";
    }
}
