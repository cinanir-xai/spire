using SpireSkeleton.Core.Cards.Effects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class CleaveCard
{
    public static Card Create() => new()
    {
        Id = "cleave",
        Name = "Cleave",
        Description = "Deal 8 damage to ALL enemies.",
        Type = CardType.Attack,
        Rarity = CardRarity.Common,
        Target = CardTarget.AllEnemies,
        BaseCost = 1,
        Cost = 1,
        Effects = { new MultiDamageEffect(8) },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new MultiDamageEffect(11));
            card.Description = "Deal 11 damage to ALL enemies.";
        }
    };
}
