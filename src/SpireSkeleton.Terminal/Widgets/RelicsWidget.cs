using SpireSkeleton.Core.Relics;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class RelicsWidget
{
    public static string Render(IList<Relic> relics)
    {
        if (relics.Count == 0) return $"{AnsiColors.Gray}— no relics —{AnsiColors.Reset}";
        var icons = relics.Select(r => RelicIcon(r) + " " + r.Name);
        return string.Join("  ", icons.Select(i => $"{AnsiColors.BrightYellow}{i}{AnsiColors.Reset}"));
    }

    private static string RelicIcon(Relic relic) => relic.Tier switch
    {
        RelicTier.Starter => "◉",
        RelicTier.Common => "○",
        RelicTier.Uncommon => "◎",
        RelicTier.Rare => "◈",
        RelicTier.Boss => "✪",
        RelicTier.Event => "⊛",
        RelicTier.Shop => "$",
        _ => "·"
    };
}
