using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class EnergyWidget
{
    public static string Render(int current, int max)
    {
        var orbs = new System.Text.StringBuilder();
        for (var i = 0; i < max; i++)
        {
            orbs.Append(i < current
                ? $"{AnsiColors.BrightYellow}◆{AnsiColors.Reset}"
                : $"{AnsiColors.Gray}◇{AnsiColors.Reset}");
            orbs.Append(' ');
        }
        return $"{AnsiColors.BrightYellow}ENERGY{AnsiColors.Reset} {orbs}{AnsiColors.BrightWhite}{current}{AnsiColors.Gray}/{max}{AnsiColors.Reset}";
    }
}
