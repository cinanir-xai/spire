using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Effects;

public class ApplyStatusEffect : ICardEffect
{
    public StatusEffectType Type { get; }
    public int Amount { get; }
    public bool TargetsSelf { get; }

    public ApplyStatusEffect(StatusEffectType type, int amount, bool targetsSelf = false)
    {
        Type = type;
        Amount = amount;
        TargetsSelf = targetsSelf;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        var actualTarget = TargetsSelf ? source : target;
        if (actualTarget == null) return;
        context.ApplyStatus(actualTarget, Type, Amount);
    }

    public string Describe()
    {
        var meta = StatusEffectInfo.Get(Type);
        return TargetsSelf
            ? $"Gain {Amount} {meta.Name}."
            : $"Apply {Amount} {meta.Name}.";
    }
}
