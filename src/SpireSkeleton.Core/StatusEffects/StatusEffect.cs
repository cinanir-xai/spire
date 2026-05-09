namespace SpireSkeleton.Core.StatusEffects;

public class StatusEffect
{
    public StatusEffectType Type { get; }
    public int Amount { get; set; }
    public bool IsDebuff { get; }
    public bool DecaysEachTurn { get; }
    public bool RemovedAtTurnEnd { get; }

    public StatusEffect(StatusEffectType type, int amount, bool isDebuff, bool decaysEachTurn = false, bool removedAtTurnEnd = false)
    {
        Type = type;
        Amount = amount;
        IsDebuff = isDebuff;
        DecaysEachTurn = decaysEachTurn;
        RemovedAtTurnEnd = removedAtTurnEnd;
    }

    public StatusEffect Clone() => new(Type, Amount, IsDebuff, DecaysEachTurn, RemovedAtTurnEnd);
}
