using SpireSkeleton.Core.Combat;

namespace SpireSkeleton.Core.Cards.Effects;

public class EnergyEffect : ICardEffect
{
    public int Amount { get; }

    public EnergyEffect(int amount)
    {
        Amount = amount;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        context.GainEnergy(Amount);
    }

    public string Describe() => $"Gain {Amount} Energy.";
}
