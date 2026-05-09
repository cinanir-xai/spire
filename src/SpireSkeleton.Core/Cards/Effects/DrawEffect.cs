using SpireSkeleton.Core.Combat;

namespace SpireSkeleton.Core.Cards.Effects;

public class DrawEffect : ICardEffect
{
    public int Amount { get; }

    public DrawEffect(int amount)
    {
        Amount = amount;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        context.DrawCards(Amount);
    }

    public string Describe() => $"Draw {Amount} card{(Amount > 1 ? "s" : "")}.";
}
