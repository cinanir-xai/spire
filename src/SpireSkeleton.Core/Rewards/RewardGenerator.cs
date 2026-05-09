using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.Relics;

namespace SpireSkeleton.Core.Rewards;

public class RewardGenerator
{
    private readonly SeededRandom _rng;

    public RewardGenerator(SeededRandom rng)
    {
        _rng = rng;
    }

    public RewardBundle GenerateForCombat(bool isElite, bool isBoss)
    {
        var bundle = new RewardBundle();

        var gold = isBoss ? _rng.Next(95, 106) : isElite ? _rng.Next(25, 36) : _rng.Next(10, 21);
        bundle.Add(new Reward { Type = RewardType.Gold, GoldAmount = gold, Description = $"{gold} Gold" });

        bundle.Add(new Reward
        {
            Type = RewardType.Card,
            CardChoices = GenerateCardChoices(isElite || isBoss),
            Description = "Pick a card to add to your deck."
        });

        if (isElite || isBoss)
        {
            var relic = isBoss
                ? RelicLibrary.Create("akabeko")
                : PickRandomRelic();
            bundle.Add(new Reward { Type = RewardType.Relic, Relic = relic, Description = $"Relic: {relic.Name}" });
        }

        return bundle;
    }

    public List<Card> GenerateCardChoices(bool higherRarity)
    {
        var choices = new List<Card>();
        for (var i = 0; i < 3; i++)
        {
            var rarity = RollRarity(higherRarity);
            choices.Add(PickByRarity(rarity));
        }
        return choices;
    }

    private CardRarity RollRarity(bool higher)
    {
        var roll = _rng.NextDouble();
        if (higher)
        {
            if (roll < 0.10) return CardRarity.Rare;
            if (roll < 0.50) return CardRarity.Uncommon;
            return CardRarity.Common;
        }
        if (roll < 0.03) return CardRarity.Rare;
        if (roll < 0.40) return CardRarity.Uncommon;
        return CardRarity.Common;
    }

    private Card PickByRarity(CardRarity rarity)
    {
        var pool = rarity switch
        {
            CardRarity.Common => CardLibrary.AllCommons().ToList(),
            CardRarity.Uncommon => CardLibrary.AllUncommons().ToList(),
            CardRarity.Rare => CardLibrary.AllRares().ToList(),
            _ => CardLibrary.AllCommons().ToList()
        };
        return _rng.Pick(pool);
    }

    private Relic PickRandomRelic()
    {
        var pool = RelicLibrary.AllCommon().ToList();
        return _rng.Pick(pool);
    }
}
