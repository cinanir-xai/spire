using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;

namespace SpireSkeleton.Core.Relics.Definitions;

public class BagOfPreparationRelic : Relic
{
    public BagOfPreparationRelic()
        : base("bag_of_preparation", "Bag of Preparation", "At the start of each combat, draw 2 additional cards.", RelicTier.Common) { }

    public override void Subscribe(EventBus events, RunContext run)
    {
        events.Subscribe<CombatStartedEvent>(e =>
        {
            for (var i = 0; i < 2; i++) run.Player.DrawCard();
            run.AddLog("Bag of Preparation drew 2 cards.");
        });
    }
}
