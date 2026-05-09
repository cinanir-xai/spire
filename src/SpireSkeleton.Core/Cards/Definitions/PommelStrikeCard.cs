using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class PommelStrikeCard
{
    public static Card Create() => new()
    {
        Id = "pommel_strike",
        Name = "Pommel Strike",
        Description = "Deal 9 damage. Draw 1 card.",
        Type = CardType.Attack,
        Rarity = CardRarity.Common,
        Target = CardTarget.SingleEnemy,
        BaseCost = 1,
        Cost = 1,
        Effects =
        {
            new DamageEffect(9),
            new DrawEffect(1)
        },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new DamageEffect(10));
            card.Effects.Add(new DrawEffect(2));
            card.Description = "Deal 10 damage. Draw 2 cards.";
        }
    };
}
