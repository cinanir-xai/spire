namespace SpireSkeleton.Core.Events;

public class EventBus
{
    private readonly Dictionary<Type, List<Delegate>> _subscribers = new();

    public void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IGameEvent
    {
        var type = typeof(TEvent);
        if (!_subscribers.ContainsKey(type))
            _subscribers[type] = new List<Delegate>();
        _subscribers[type].Add(handler);
    }

    public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : IGameEvent
    {
        var type = typeof(TEvent);
        if (_subscribers.TryGetValue(type, out var handlers))
            handlers.Remove(handler);
    }

    public void Publish<TEvent>(TEvent gameEvent) where TEvent : IGameEvent
    {
        var type = typeof(TEvent);
        if (!_subscribers.TryGetValue(type, out var handlers)) return;
        foreach (var handler in handlers.ToList())
        {
            ((Action<TEvent>)handler)(gameEvent);
        }
    }

    public void ClearAll()
    {
        _subscribers.Clear();
    }
}
