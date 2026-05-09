using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Effects;

public class MultiDamageEffect : ICardEffect
{
    public int BaseAmount { get; }

    public MultiDamageEffect(int baseAmount)
    {
        BaseAmount = baseAmount;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        foreach (var enemy in context.GetLivingEnemies())
        {
            var damage = CalculateDamage(source, enemy);
            context.DealAttackDamage(source, enemy, damage);
        }
    }

    private int CalculateDamage(ICombatant source, ICombatant target)
    {
        var damage = (double)BaseAmount;
        if (source.HasStatus(StatusEffectType.Strength))
            damage += source.GetStatusAmount(StatusEffectType.Strength);
        if (source.HasStatus(StatusEffectType.Weak))
            damage *= 0.75;
        if (target.HasStatus(StatusEffectType.Vulnerable))
            damage *= 1.5;
        return Math.Max(0, (int)Math.Floor(damage));
    }

    public string Describe() => $"Deal {BaseAmount} damage to ALL enemies.";
}
