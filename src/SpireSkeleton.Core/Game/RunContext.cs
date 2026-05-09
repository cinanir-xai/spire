using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Map;
using SpireSkeleton.Core.Random;

namespace SpireSkeleton.Core.Game;

public class RunContext
{
    public Player Player { get; }
    public GameMap Map { get; set; }
    public EventBus Events { get; }
    public SeededRandom Rng { get; }
    public Difficulty Difficulty { get; }
    public int Act { get; set; } = 1;
    public int Floor { get; set; }
    public List<string> Log { get; } = new();
    public bool RunActive { get; set; } = true;
    public RunState State { get; set; } = RunState.Map;

    public RunContext(Player player, GameMap map, EventBus events, SeededRandom rng, Difficulty difficulty)
    {
        Player = player;
        Map = map;
        Events = events;
        Rng = rng;
        Difficulty = difficulty;
    }

    public void AddLog(string entry)
    {
        Log.Add(entry);
        if (Log.Count > 200) Log.RemoveAt(0);
    }
}

public enum RunState
{
    Map,
    Combat,
    Reward,
    Rest,
    Shop,
    Event,
    Treasure,
    GameOver,
    Victory
}
