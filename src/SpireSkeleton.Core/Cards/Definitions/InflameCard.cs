using SpireSkeleton.Core.Cards.Effects;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class InflameCard
{
    public static Card Create() => new()
    {
        Id = "inflame",
        Name = "Inflame",
        Description = "Gain 2 Strength.",
        Type = CardType.Power,
        Rarity = CardRarity.Uncommon,
        Target = CardTarget.Self,
        BaseCost = 1,
        Cost = 1,
        Effects = { new ApplyStatusEffect(StatusEffectType.Strength, 2, true) },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new ApplyStatusEffect(StatusEffectType.Strength, 3, true));
            card.Description = "Gain 3 Strength.";
        }
    };
}
