using SpireSkeleton.Core.Cards.Definitions;

namespace SpireSkeleton.Core.Cards;

public static class CardLibrary
{
    public static readonly Dictionary<string, Func<Card>> Factories = new()
    {
        ["strike"] = StrikeCard.Create,
        ["defend"] = DefendCard.Create,
        ["bash"] = BashCard.Create,
        ["anger"] = AngerCard.Create,
        ["iron_wave"] = IronWaveCard.Create,
        ["pommel_strike"] = PommelStrikeCard.Create,
        ["cleave"] = CleaveCard.Create,
        ["shrug_it_off"] = ShrugItOffCard.Create,
        ["inflame"] = InflameCard.Create,
        ["demon_form"] = DemonFormCard.Create,
        ["body_slam"] = BodySlamCard.Create,
    };

    public static Card Create(string id) => Factories[id]();

    public static IEnumerable<Card> GetIroncladStartingDeck()
    {
        for (var i = 0; i < 5; i++) yield return StrikeCard.Create();
        for (var i = 0; i < 4; i++) yield return DefendCard.Create();
        yield return BashCard.Create();
    }

    public static IEnumerable<Card> AllCommons() => new[]
    {
        AngerCard.Create(),
        IronWaveCard.Create(),
        PommelStrikeCard.Create(),
        CleaveCard.Create(),
        ShrugItOffCard.Create(),
        BodySlamCard.Create(),
    };

    public static IEnumerable<Card> AllUncommons() => new[]
    {
        InflameCard.Create(),
    };

    public static IEnumerable<Card> AllRares() => new[]
    {
        DemonFormCard.Create(),
    };
}
