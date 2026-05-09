using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class StrikeCard
{
    public static Card Create() => new()
    {
        Id = "strike",
        Name = "Strike",
        Description = "Deal 6 damage.",
        Type = CardType.Attack,
        Rarity = CardRarity.Basic,
        Target = CardTarget.SingleEnemy,
        BaseCost = 1,
        Cost = 1,
        Effects = { new DamageEffect(6) },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new DamageEffect(9));
            card.Description = "Deal 9 damage.";
        }
    };
}
