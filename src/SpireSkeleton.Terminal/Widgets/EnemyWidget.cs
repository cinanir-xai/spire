using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class EnemyWidget
{
    public static List<string> Render(Enemy enemy, int hotkey, bool selected = false)
    {
        var lines = new List<string>();
        var nameColor = enemy.IsBoss ? AnsiColors.BrightRed
            : enemy.IsElite ? AnsiColors.BrightMagenta
            : AnsiColors.BrightYellow;
        var marker = selected ? $"{AnsiColors.BrightCyan}> " : "  ";
        var dead = enemy.IsAlive ? "" : $" {AnsiColors.Gray}[DEAD]{AnsiColors.Reset}";
        lines.Add($"{marker}{AnsiColors.BrightYellow}[{hotkey}]{AnsiColors.Reset} {nameColor}{enemy.Name}{AnsiColors.Reset}{dead}");
        if (!enemy.IsAlive) return lines;
        lines.Add($"      HP     {HealthBar.Render(enemy.CurrentHp, enemy.MaxHp, 16)}");
        lines.Add($"      Block  {AnsiColors.BrightCyan}{enemy.Block}{AnsiColors.Reset}");
        lines.Add($"      Intent {RenderIntent(enemy.CurrentIntent)}");
        lines.Add($"      Status {StatusEffectsWidget.Render(enemy.StatusEffects)}");
        return lines;
    }

    private static string RenderIntent(Intent? intent)
    {
        if (intent == null) return $"{AnsiColors.Gray}(planning){AnsiColors.Reset}";
        var color = intent.Type switch
        {
            IntentType.Attack or IntentType.AttackBuff or IntentType.AttackDebuff or IntentType.AttackDefend => AnsiColors.BrightRed,
            IntentType.Defend or IntentType.DefendBuff or IntentType.DefendDebuff => AnsiColors.BrightCyan,
            IntentType.Buff => AnsiColors.BrightGreen,
            IntentType.Debuff or IntentType.StrongDebuff => AnsiColors.BrightMagenta,
            _ => AnsiColors.Gray
        };
        return $"{color}{intent.GetDisplayText()}{AnsiColors.Reset}";
    }
}
