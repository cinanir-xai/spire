using SpireSkeleton.Core.Combat;

namespace SpireSkeleton.Core.Cards.Effects;

public class HealEffect : ICardEffect
{
    public int Amount { get; }

    public HealEffect(int amount)
    {
        Amount = amount;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        source.Heal(Amount);
    }

    public string Describe() => $"Heal {Amount} HP.";
}
