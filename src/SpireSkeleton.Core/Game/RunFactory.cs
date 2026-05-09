using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Map;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.Relics;

namespace SpireSkeleton.Core.Game;

public static class RunFactory
{
    public static RunContext NewIroncladRun(int? seed = null, Difficulty difficulty = Difficulty.Normal)
    {
        var rng = seed.HasValue ? new SeededRandom(seed.Value) : new SeededRandom();
        var events = new EventBus();

        var player = new Player
        {
            Class = PlayerClass.Ironclad,
            Name = "Ironclad",
            MaxHp = 80,
            CurrentHp = 80,
            MaxEnergy = 3,
            Energy = 3,
            Gold = 99,
            Floor = 0,
            HandSize = 5
        };

        foreach (var card in CardLibrary.GetIroncladStartingDeck())
        {
            player.MasterDeck.Add(card);
        }

        var startingRelic = RelicLibrary.Create("burning_blood");
        player.Relics.Add(startingRelic);

        var generator = new MapGenerator(rng);
        var map = generator.Generate(act: 1);

        var run = new RunContext(player, map, events, rng, difficulty);
        startingRelic.Subscribe(events, run);
        return run;
    }
}
