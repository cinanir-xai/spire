using SpireSkeleton.Core.Combat;

namespace SpireSkeleton.Core.Cards.Effects;

public class AddCardToDiscardEffect : ICardEffect
{
    public Func<Card> CardFactory { get; }
    public int Count { get; }
    public string CardName { get; }

    public AddCardToDiscardEffect(string cardName, Func<Card> cardFactory, int count = 1)
    {
        CardName = cardName;
        CardFactory = cardFactory;
        Count = count;
    }

    public void Apply(CombatContext context, ICombatant source, ICombatant? target)
    {
        for (var i = 0; i < Count; i++)
        {
            context.AddCardToDiscard(CardFactory());
        }
    }

    public string Describe() => $"Add {Count} {CardName} to your discard pile.";
}
