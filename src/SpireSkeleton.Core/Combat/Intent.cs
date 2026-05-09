namespace SpireSkeleton.Core.Combat;

public class Intent
{
    public IntentType Type { get; init; }
    public int Damage { get; init; }
    public int Hits { get; init; } = 1;
    public int Block { get; init; }
    public string Description { get; init; } = string.Empty;
    public Action<CombatContext, ICombatant>? Action { get; init; }

    public int TotalDamage => Damage * Hits;

    public string GetDisplayText()
    {
        return Type switch
        {
            IntentType.Attack => Hits > 1 ? $"Attack {Damage}x{Hits}" : $"Attack {Damage}",
            IntentType.AttackDebuff => Hits > 1 ? $"Attack {Damage}x{Hits} + Debuff" : $"Attack {Damage} + Debuff",
            IntentType.AttackBuff => Hits > 1 ? $"Attack {Damage}x{Hits} + Buff" : $"Attack {Damage} + Buff",
            IntentType.AttackDefend => Hits > 1 ? $"Attack {Damage}x{Hits} + Defend" : $"Attack {Damage} + Defend",
            IntentType.Buff => "Buff",
            IntentType.Debuff => "Debuff",
            IntentType.StrongDebuff => "Strong Debuff",
            IntentType.Defend => $"Defend {Block}",
            IntentType.DefendDebuff => $"Defend {Block} + Debuff",
            IntentType.DefendBuff => $"Defend {Block} + Buff",
            IntentType.Escape => "Escape",
            IntentType.Sleep => "Sleep",
            IntentType.Stun => "Stunned",
            IntentType.Magic => "Magic",
            IntentType.None => "None",
            _ => "Unknown"
        };
    }
}
