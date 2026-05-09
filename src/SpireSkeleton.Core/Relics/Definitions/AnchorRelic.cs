using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;

namespace SpireSkeleton.Core.Relics.Definitions;

public class AnchorRelic : Relic
{
    public AnchorRelic()
        : base("anchor", "Anchor", "At the start of each combat, gain 10 Block.", RelicTier.Common) { }

    public override void Subscribe(EventBus events, RunContext run)
    {
        events.Subscribe<CombatStartedEvent>(e =>
        {
            run.Player.GainBlock(10);
            run.AddLog("Anchor granted 10 Block.");
        });
    }
}
