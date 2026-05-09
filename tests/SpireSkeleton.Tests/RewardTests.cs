using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.Rewards;
using Xunit;

namespace SpireSkeleton.Tests;

public class RewardTests
{
    [Fact]
    public void GenerateForCombat_AlwaysIncludesGold()
    {
        var gen = new RewardGenerator(new SeededRandom(7));
        var bundle = gen.GenerateForCombat(false, false);
        Assert.Contains(bundle.Rewards, r => r.Type == RewardType.Gold);
    }

    [Fact]
    public void GenerateForCombat_AlwaysIncludesCard()
    {
        var gen = new RewardGenerator(new SeededRandom(7));
        var bundle = gen.GenerateForCombat(false, false);
        Assert.Contains(bundle.Rewards, r => r.Type == RewardType.Card);
    }

    [Fact]
    public void GenerateForBoss_IncludesRelic()
    {
        var gen = new RewardGenerator(new SeededRandom(7));
        var bundle = gen.GenerateForCombat(false, true);
        Assert.Contains(bundle.Rewards, r => r.Type == RewardType.Relic);
    }

    [Fact]
    public void Bundle_ClaimMarksReward()
    {
        var bundle = new RewardBundle();
        bundle.Add(new Reward { Type = RewardType.Gold, GoldAmount = 25, Description = "25 Gold" });
        Assert.False(bundle.Claimed[0]);
        Assert.True(bundle.Claim(0));
        Assert.True(bundle.Claimed[0]);
        Assert.False(bundle.Claim(0));
    }

    [Fact]
    public void GenerateCardChoices_ReturnsThree()
    {
        var gen = new RewardGenerator(new SeededRandom(7));
        var choices = gen.GenerateCardChoices(false);
        Assert.Equal(3, choices.Count);
    }
}
