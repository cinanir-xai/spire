using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class AngerCard
{
    public static Card Create() => new()
    {
        Id = "anger",
        Name = "Anger",
        Description = "Deal 6 damage. Add a copy of this card to your discard pile.",
        Type = CardType.Attack,
        Rarity = CardRarity.Common,
        Target = CardTarget.SingleEnemy,
        BaseCost = 0,
        Cost = 0,
        Effects =
        {
            new DamageEffect(6),
            new AddCardToDiscardEffect("Anger", Create)
        },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new DamageEffect(8));
            card.Effects.Add(new AddCardToDiscardEffect("Anger", Create));
            card.Description = "Deal 8 damage. Add a copy of this card to your discard pile.";
        }
    };
}
