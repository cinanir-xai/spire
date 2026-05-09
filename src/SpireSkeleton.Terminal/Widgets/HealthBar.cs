using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class HealthBar
{
    public static string Render(int current, int max, int width = 20)
    {
        var ratio = max > 0 ? (double)current / max : 0;
        var filled = (int)Math.Round(ratio * width);
        var empty = width - filled;
        var color = ColorFor(ratio);
        var fill = new string('#', filled);
        var bg = new string('-', empty);
        return $"{color}[{fill}{AnsiColors.Gray}{bg}{color}]{AnsiColors.Reset} {AnsiColors.BrightWhite}{current}{AnsiColors.Gray}/{max}{AnsiColors.Reset}";
    }

    public static string RenderCompact(int current, int max)
    {
        var ratio = max > 0 ? (double)current / max : 0;
        var color = ColorFor(ratio);
        return $"{color}HP {current}/{max}{AnsiColors.Reset}";
    }

    private static string ColorFor(double ratio)
    {
        if (ratio > 0.66) return AnsiColors.BrightGreen;
        if (ratio > 0.33) return AnsiColors.BrightYellow;
        return AnsiColors.BrightRed;
    }
}
