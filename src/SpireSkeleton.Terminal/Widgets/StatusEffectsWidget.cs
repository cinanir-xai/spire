using SpireSkeleton.Core.StatusEffects;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class StatusEffectsWidget
{
    public static string Render(Dictionary<StatusEffectType, StatusEffect> effects)
    {
        if (effects.Count == 0) return $"{AnsiColors.Gray}— no status effects —{AnsiColors.Reset}";
        var parts = new List<string>();
        foreach (var (type, eff) in effects.Where(kv => kv.Value.Amount > 0))
        {
            var meta = StatusEffectInfo.Get(type);
            var color = meta.IsDebuff ? AnsiColors.BrightRed : AnsiColors.BrightGreen;
            parts.Add($"{color}{meta.ShortCode}{AnsiColors.Reset} {AnsiColors.BrightWhite}{eff.Amount}{AnsiColors.Reset}");
        }
        return string.Join(" · ", parts);
    }
}
