using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class ShrugItOffCard
{
    public static Card Create() => new()
    {
        Id = "shrug_it_off",
        Name = "Shrug It Off",
        Description = "Gain 8 Block. Draw 1 card.",
        Type = CardType.Skill,
        Rarity = CardRarity.Common,
        Target = CardTarget.Self,
        BaseCost = 1,
        Cost = 1,
        Effects =
        {
            new BlockEffect(8),
            new DrawEffect(1)
        },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new BlockEffect(11));
            card.Effects.Add(new DrawEffect(1));
            card.Description = "Gain 11 Block. Draw 1 card.";
        }
    };
}
