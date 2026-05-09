using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Relics;

namespace SpireSkeleton.Core.Rewards;

public class Reward
{
    public RewardType Type { get; init; }
    public int GoldAmount { get; init; }
    public List<Card>? CardChoices { get; init; }
    public Relic? Relic { get; init; }
    public string Description { get; init; } = string.Empty;
}
