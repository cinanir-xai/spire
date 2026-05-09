using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Relics.Definitions;

public class VajraRelic : Relic
{
    public VajraRelic()
        : base("vajra", "Vajra", "At the start of each combat, gain 1 Strength.", RelicTier.Common) { }

    public override void Subscribe(EventBus events, RunContext run)
    {
        events.Subscribe<CombatStartedEvent>(_ =>
        {
            run.Player.ApplyStatus(StatusEffectType.Strength, 1);
            run.AddLog("Vajra granted 1 Strength.");
        });
    }
}
