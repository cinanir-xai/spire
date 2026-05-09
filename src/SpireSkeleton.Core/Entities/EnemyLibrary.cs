using SpireSkeleton.Core.Entities.Definitions;
using SpireSkeleton.Core.Random;

namespace SpireSkeleton.Core.Entities;

public static class EnemyLibrary
{
    public static readonly Dictionary<string, Func<SeededRandom, Enemy>> Factories = new()
    {
        ["jaw_worm"] = JawWormEnemy.Create,
        ["cultist"] = CultistEnemy.Create,
        ["acid_slime_s"] = AcidSlimeSEnemy.Create,
        ["louse"] = LouseEnemy.Create,
        ["gremlin_nob"] = GremlinNobEnemy.Create,
        ["hexaghost"] = HexaghostEnemy.Create,
    };

    public static Enemy Create(string id, SeededRandom rng) => Factories[id](rng);

    public static List<Enemy> CreateEncounter(EncounterTier tier, SeededRandom rng)
    {
        return tier switch
        {
            EncounterTier.Easy => RollEasy(rng),
            EncounterTier.Normal => RollNormal(rng),
            EncounterTier.Elite => new List<Enemy> { GremlinNobEnemy.Create(rng) },
            EncounterTier.Boss => new List<Enemy> { HexaghostEnemy.Create(rng) },
            _ => new List<Enemy>()
        };
    }

    private static List<Enemy> RollEasy(SeededRandom rng)
    {
        var roll = rng.NextDouble();
        if (roll < 0.33) return new List<Enemy> { CultistEnemy.Create(rng) };
        if (roll < 0.66) return new List<Enemy> { JawWormEnemy.Create(rng) };
        return new List<Enemy> { LouseEnemy.Create(rng), AcidSlimeSEnemy.Create(rng) };
    }

    private static List<Enemy> RollNormal(SeededRandom rng)
    {
        var roll = rng.NextDouble();
        if (roll < 0.5)
            return new List<Enemy> { LouseEnemy.Create(rng), LouseEnemy.Create(rng) };
        return new List<Enemy> { JawWormEnemy.Create(rng), AcidSlimeSEnemy.Create(rng) };
    }
}

public enum EncounterTier
{
    Easy,
    Normal,
    Elite,
    Boss
}
