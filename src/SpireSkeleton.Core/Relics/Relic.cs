using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;

namespace SpireSkeleton.Core.Relics;

public abstract class Relic
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public RelicTier Tier { get; }
    public int Counter { get; set; }
    public bool CounterVisible { get; protected set; }

    protected Relic(string id, string name, string description, RelicTier tier)
    {
        Id = id;
        Name = name;
        Description = description;
        Tier = tier;
    }

    public abstract void Subscribe(EventBus events, RunContext run);
    public virtual void Unsubscribe(EventBus events) { }

    public virtual string GetCounterDisplay() => CounterVisible ? Counter.ToString() : string.Empty;
}
