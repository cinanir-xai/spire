using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class DefendCard
{
    public static Card Create() => new()
    {
        Id = "defend",
        Name = "Defend",
        Description = "Gain 5 Block.",
        Type = CardType.Skill,
        Rarity = CardRarity.Basic,
        Target = CardTarget.Self,
        BaseCost = 1,
        Cost = 1,
        Effects = { new BlockEffect(5) },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new BlockEffect(8));
            card.Description = "Gain 8 Block.";
        }
    };
}
