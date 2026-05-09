namespace SpireSkeleton.Core.Random;

public class SeededRandom
{
    private readonly System.Random _random;
    public int Seed { get; }

    public SeededRandom() : this(Environment.TickCount) { }

    public SeededRandom(int seed)
    {
        Seed = seed;
        _random = new System.Random(seed);
    }

    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
    public int Next(int maxExclusive) => _random.Next(maxExclusive);
    public double NextDouble() => _random.NextDouble();
    public T Pick<T>(IList<T> items) => items[_random.Next(items.Count)];
    public bool Chance(double probability) => _random.NextDouble() < probability;

    public T WeightedPick<T>(IList<(T Item, double Weight)> items)
    {
        var total = items.Sum(i => i.Weight);
        var roll = _random.NextDouble() * total;
        var accum = 0.0;
        foreach (var (item, weight) in items)
        {
            accum += weight;
            if (roll <= accum) return item;
        }
        return items[^1].Item;
    }

    public void Shuffle<T>(IList<T> list)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = _random.Next(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
