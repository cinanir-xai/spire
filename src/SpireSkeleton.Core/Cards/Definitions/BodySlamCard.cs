using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Cards.Definitions;

public static class BodySlamCard
{
    public static Card Create() => new()
    {
        Id = "body_slam",
        Name = "Body Slam",
        Description = "Deal damage equal to your current Block.",
        Type = CardType.Attack,
        Rarity = CardRarity.Common,
        Target = CardTarget.SingleEnemy,
        BaseCost = 1,
        Cost = 1,
        Effects = { new BodySlamEffect() },
        UpgradeAction = card =>
        {
            card.Cost = 0;
            card.Description = "Deal damage equal to your current Block.";
        }
    };

    private class BodySlamEffect : ICardEffect
    {
        public void Apply(CombatContext context, ICombatant source, ICombatant? target)
        {
            if (target == null) return;
            var damage = source.Block;
            if (target.HasStatus(StatusEffectType.Vulnerable))
                damage = (int)Math.Floor(damage * 1.5);
            context.DealAttackDamage(source, target, damage);
        }

        public string Describe() => "Deal damage equal to your current Block.";
    }
}
