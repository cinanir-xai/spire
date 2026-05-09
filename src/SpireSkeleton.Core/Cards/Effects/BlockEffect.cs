using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Effects;

public class BlockEffect : ICardEffect
{
    public int BaseAmount { get; }

    public BlockEffect(int baseAmount)
    {
        BaseAmount = baseAmount;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        var amount = CalculateBlock(source);
        context.GainBlock(source, amount);
    }

    private int CalculateBlock(ICombatant source)
    {
        var amount = (double)BaseAmount;
        if (source.HasStatus(StatusEffectType.Dexterity))
            amount += source.GetStatusAmount(StatusEffectType.Dexterity);
        if (source.HasStatus(StatusEffectType.Frail))
            amount *= 0.75;
        return Math.Max(0, (int)Math.Floor(amount));
    }

    public string Describe() => $"Gain {BaseAmount} Block.";
}
