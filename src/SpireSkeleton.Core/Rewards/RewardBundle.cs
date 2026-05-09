namespace SpireSkeleton.Core.Rewards;

public class RewardBundle
{
    public List<Reward> Rewards { get; } = new();
    public List<bool> Claimed { get; } = new();

    public void Add(Reward reward)
    {
        Rewards.Add(reward);
        Claimed.Add(false);
    }

    public bool Claim(int index)
    {
        if (index < 0 || index >= Rewards.Count) return false;
        if (Claimed[index]) return false;
        Claimed[index] = true;
        return true;
    }

    public bool AllClaimed() => Claimed.All(c => c);
}
