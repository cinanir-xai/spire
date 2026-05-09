using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class EnemyWidget
{
    public static List<string> Render(Enemy enemy, int hotkey, bool selected = false)
    {
        var lines = new List<string>();
        var nameColor = enemy.IsBoss ? AnsiColors.BrightRed : enemy.IsElite ? AnsiColors.BrightMagenta : AnsiColors.BrightYellow;
        var marker = selected ? $"{AnsiColors.BrightCyan}► " : "  ";

        var artLines = enemy.AsciiArt.Split('\n').Where(l => !string.IsNullOrEmpty(l.Trim('\r'))).ToList();
        foreach (var artLine in artLines)
        {
            lines.Add($"  {AnsiColors.Gray}{artLine.TrimEnd('\r')}{AnsiColors.Reset}");
        }

        lines.Add($"{marker}{AnsiColors.BrightYellow}[{hotkey}]{AnsiColors.Reset} {nameColor}{enemy.Name}{AnsiColors.Reset}");
        lines.Add($"  {HealthBar.Render(enemy.CurrentHp, enemy.MaxHp, 16, enemy.Block)}");
        lines.Add($"  {RenderIntent(enemy.CurrentIntent)}");
        var status = StatusEffectsWidget.Render(enemy.StatusEffects);
        lines.Add($"  {status}");
        return lines;
    }

    private static string RenderIntent(Intent? intent)
    {
        if (intent == null) return $"{AnsiColors.Gray}(planning…){AnsiColors.Reset}";
        var icon = intent.Type switch
        {
            IntentType.Attack => "⚔",
            IntentType.AttackBuff => "⚔↑",
            IntentType.AttackDebuff => "⚔↓",
            IntentType.AttackDefend => "⚔🛡",
            IntentType.Defend => "🛡",
            IntentType.DefendBuff => "🛡↑",
            IntentType.DefendDebuff => "🛡↓",
            IntentType.Buff => "↑",
            IntentType.Debuff => "↓",
            IntentType.StrongDebuff => "⇊",
            IntentType.Sleep => "z",
            IntentType.Stun => "✦",
            IntentType.Escape => "⤴",
            _ => "?"
        };
        var color = intent.Type switch
        {
            IntentType.Attack or IntentType.AttackBuff or IntentType.AttackDebuff or IntentType.AttackDefend => AnsiColors.BrightRed,
            IntentType.Defend or IntentType.DefendBuff or IntentType.DefendDebuff => AnsiColors.BrightCyan,
            IntentType.Buff => AnsiColors.BrightGreen,
            IntentType.Debuff or IntentType.StrongDebuff => AnsiColors.BrightMagenta,
            _ => AnsiColors.Gray
        };
        return $"{color}{icon} {intent.GetDisplayText()}{AnsiColors.Reset}";
    }
}
