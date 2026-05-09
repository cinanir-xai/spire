using SpireSkeleton.Core.Entities;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class PlayerWidget
{
    public const string IroncladPortrait = @"
      .-""""""-.
     /  o   o  \
    | ╱╲ /╲ |
    |  \V/  |
     \ ─── /
      '---'
     /|VVV|\
    / |   | \
      |___|";

    public static List<string> Render(Player player)
    {
        var lines = new List<string>();
        foreach (var artLine in IroncladPortrait.Split('\n').Where(l => l.Length > 0))
        {
            lines.Add($"  {AnsiColors.BrightRed}{artLine.TrimEnd('\r')}{AnsiColors.Reset}");
        }
        lines.Add($"  {AnsiColors.BrightWhite}{player.Class}{AnsiColors.Reset}");
        lines.Add($"  {HealthBar.Render(player.CurrentHp, player.MaxHp, 18, player.Block)}");
        lines.Add($"  {EnergyWidget.Render(player.Energy, player.MaxEnergy)}");
        lines.Add($"  {StatusEffectsWidget.Render(player.StatusEffects)}");
        return lines;
    }
}
