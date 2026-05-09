using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Effects;

public class DamageEffect : ICardEffect
{
    public int BaseAmount { get; }
    public int Hits { get; }

    public DamageEffect(int baseAmount, int hits = 1)
    {
        BaseAmount = baseAmount;
        Hits = hits;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        if (target == null) return;
        for (var i = 0; i < Hits; i++)
        {
            var calculated = CalculateDamage(source, target);
            context.DealAttackDamage(source, target, calculated);
        }
    }

    private int CalculateDamage(ICombatant source, ICombatant target)
    {
        var damage = (double)BaseAmount;
        if (source.HasStatus(StatusEffectType.Strength))
        {
            damage += source.GetStatusAmount(StatusEffectType.Strength);
        }
        if (source.HasStatus(StatusEffectType.Weak))
        {
            damage *= 0.75;
        }
        if (target.HasStatus(StatusEffectType.Vulnerable))
        {
            damage *= 1.5;
        }
        return Math.Max(0, (int)Math.Floor(damage));
    }

    public string Describe() => Hits > 1
        ? $"Deal {BaseAmount} damage {Hits} times."
        : $"Deal {BaseAmount} damage.";
}
