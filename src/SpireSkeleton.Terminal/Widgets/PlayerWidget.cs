using SpireSkeleton.Core.Entities;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class PlayerWidget
{
    public static List<string> Render(Player player)
    {
        var lines = new List<string>
        {
            $"{AnsiColors.BrightWhite}{player.Class.ToString().ToUpper()}{AnsiColors.Reset}",
            $"  HP    {HealthBar.Render(player.CurrentHp, player.MaxHp, 18)}",
            $"  Block {AnsiColors.BrightCyan}{player.Block}{AnsiColors.Reset}",
            $"  Energy {EnergyWidget.Render(player.Energy, player.MaxEnergy)}",
            $"  Status {StatusEffectsWidget.Render(player.StatusEffects)}"
        };
        return lines;
    }
}
