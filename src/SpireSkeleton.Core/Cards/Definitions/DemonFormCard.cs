using SpireSkeleton.Core.Cards.Effects;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class DemonFormCard
{
    public static Card Create() => new()
    {
        Id = "demon_form",
        Name = "Demon Form",
        Description = "At the start of each turn, gain 2 Strength.",
        Type = CardType.Power,
        Rarity = CardRarity.Rare,
        Target = CardTarget.Self,
        BaseCost = 3,
        Cost = 3,
        Effects = { new ApplyStatusEffect(StatusEffectType.DemonForm, 2, true) },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new ApplyStatusEffect(StatusEffectType.DemonForm, 3, true));
            card.Description = "At the start of each turn, gain 3 Strength.";
        }
    };
}
