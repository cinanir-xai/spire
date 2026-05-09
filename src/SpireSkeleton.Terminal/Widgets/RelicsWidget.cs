using SpireSkeleton.Core.Relics;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class RelicsWidget
{
    public static string Render(IList<Relic> relics)
    {
        if (relics.Count == 0) return $"{AnsiColors.Gray}none{AnsiColors.Reset}";
        var names = relics.Select(r => $"{AnsiColors.BrightYellow}{r.Name}{AnsiColors.Reset}");
        return string.Join($"{AnsiColors.Gray}, {AnsiColors.Reset}", names);
    }
}
