using SpireSkeleton.Core.Cards.Effects;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class BashCard
{
    public static Card Create() => new()
    {
        Id = "bash",
        Name = "Bash",
        Description = "Deal 8 damage. Apply 2 Vulnerable.",
        Type = CardType.Attack,
        Rarity = CardRarity.Basic,
        Target = CardTarget.SingleEnemy,
        BaseCost = 2,
        Cost = 2,
        Effects =
        {
            new DamageEffect(8),
            new ApplyStatusEffect(StatusEffectType.Vulnerable, 2)
        },
        UpgradeAction = card =>
        {
            card.Effects.Clear();
            card.Effects.Add(new DamageEffect(10));
            card.Effects.Add(new ApplyStatusEffect(StatusEffectType.Vulnerable, 3));
            card.Description = "Deal 10 damage. Apply 3 Vulnerable.";
        }
    };
}
