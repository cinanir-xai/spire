using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;

namespace SpireSkeleton.Core.Relics.Definitions;

public class BurningBloodRelic : Relic
{
    public BurningBloodRelic()
        : base("burning_blood", "Burning Blood", "At the end of combat, heal 6 HP.", RelicTier.Starter) { }

    public override void Subscribe(EventBus events, RunContext run)
    {
        events.Subscribe<CombatEndedEvent>(e =>
        {
            if (e.Victory)
            {
                run.Player.Heal(6);
                run.AddLog("Burning Blood healed 6 HP.");
            }
        });
    }
}
