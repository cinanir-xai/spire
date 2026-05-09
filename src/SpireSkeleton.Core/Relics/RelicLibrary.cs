using SpireSkeleton.Core.Relics.Definitions;

namespace SpireSkeleton.Core.Relics;

public static class RelicLibrary
{
    public static readonly Dictionary<string, Func<Relic>> Factories = new()
    {
        ["burning_blood"] = () => new BurningBloodRelic(),
        ["akabeko"] = () => new AkabekoRelic(),
        ["anchor"] = () => new AnchorRelic(),
        ["vajra"] = () => new VajraRelic(),
        ["bag_of_marbles"] = () => new BagOfMarblesRelic(),
        ["bag_of_preparation"] = () => new BagOfPreparationRelic(),
    };

    public static Relic Create(string id) => Factories[id]();

    public static IEnumerable<Relic> AllStarters() =>
        new[] { Factories["burning_blood"]() };

    public static IEnumerable<Relic> AllCommon() =>
        new[] {
            Factories["akabeko"](),
            Factories["anchor"](),
            Factories["vajra"](),
            Factories["bag_of_marbles"](),
            Factories["bag_of_preparation"](),
        };
}
