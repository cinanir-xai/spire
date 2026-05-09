using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Relics.Definitions;

public class BagOfMarblesRelic : Relic
{
    public BagOfMarblesRelic()
        : base("bag_of_marbles", "Bag of Marbles", "At the start of each combat, apply 1 Vulnerable to ALL enemies.", RelicTier.Common) { }

    public override void Subscribe(EventBus events, RunContext run)
    {
        events.Subscribe<CombatStartedEvent>(e =>
        {
            foreach (var enemy in e.Context.GetLivingEnemies())
            {
                enemy.ApplyStatus(StatusEffectType.Vulnerable, 1);
            }
            run.AddLog("Bag of Marbles applied 1 Vulnerable to all enemies.");
        });
    }
}
