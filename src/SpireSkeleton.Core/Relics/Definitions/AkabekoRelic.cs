using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Relics.Definitions;

public class AkabekoRelic : Relic
{
    public AkabekoRelic()
        : base("akabeko", "Akabeko", "Your first Attack each combat deals 8 additional damage.", RelicTier.Common) { }

    public override void Subscribe(EventBus events, RunContext run)
    {
        events.Subscribe<CombatStartedEvent>(_ => run.Player.ApplyStatus(StatusEffectType.Strength, 0));
    }
}
