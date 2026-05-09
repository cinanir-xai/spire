using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class IronWaveCard
{
    public static Card Create() => new()
    {
        Id = "iron_wave",
        Name = "Iron Wave",
        Description = "Deal 5 damage. Gain 5 Block.",
        Type = CardType.Attack,
        Rarity = CardRarity.Common,
        Target = CardTarget.SingleEnemy,
        BaseCost = 1,
        Cost = 1,
        Effects =
        {
            new DamageEffect(5),
            new BlockEffect(5)
        },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new DamageEffect(7));
            card.Effects.Add(new BlockEffect(7));
            card.Description = "Deal 7 damage. Gain 7 Block.";
        }
    };
}
