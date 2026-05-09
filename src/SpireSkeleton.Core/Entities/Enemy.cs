using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities;

public class Enemy : ICombatant
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string AsciiArt { get; init; } = string.Empty;
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }
    public int Block { get; set; }
    public Dictionary<StatusEffectType, StatusEffect> StatusEffects { get; } = new();
    public bool IsBoss { get; init; }
    public bool IsElite { get; init; }
    public Intent? CurrentIntent { get; set; }
    public List<Intent> MoveHistory { get; } = new();
    public Func<Enemy, CombatContext, SeededRandom, Intent> IntentSelector { get; init; }
        = (_, _, _) => new Intent { Type = IntentType.None };

    public bool IsAlive => CurrentHp > 0;

    public int TakeDamage(int amount, bool isAttack)
    {
        if (HasStatus(StatusEffectType.Intangible) && isAttack)
        {
            amount = Math.Min(amount, 1);
        }
        var blocked = isAttack ? Math.Min(Block, amount) : 0;
        Block -= blocked;
        var hpDamage = amount - blocked;
        CurrentHp = Math.Max(0, CurrentHp - hpDamage);
        return hpDamage;
    }

    public void Heal(int amount)
    {
        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
    }

    public void GainBlock(int amount)
    {
        Block += amount;
    }

    public void ResetBlock()
    {
        Block = 0;
    }

    public void ApplyStatus(StatusEffectType type, int amount)
    {
        if (HasStatus(StatusEffectType.Artifact) && StatusEffectInfo.Get(type).IsDebuff)
        {
            var artifact = StatusEffects[StatusEffectType.Artifact];
            artifact.Amount -= 1;
            if (artifact.Amount <= 0) StatusEffects.Remove(StatusEffectType.Artifact);
            return;
        }

        var meta = StatusEffectInfo.Get(type);
        if (StatusEffects.TryGetValue(type, out var existing))
        {
            existing.Amount += amount;
        }
        else
        {
            StatusEffects[type] = new StatusEffect(type, amount, meta.IsDebuff, meta.DecaysEachTurn, meta.RemovedAtTurnEnd);
        }
    }

    public bool HasStatus(StatusEffectType type) =>
        StatusEffects.TryGetValue(type, out var s) && s.Amount > 0;

    public int GetStatusAmount(StatusEffectType type) =>
        StatusEffects.TryGetValue(type, out var s) ? s.Amount : 0;

    public void RemoveStatus(StatusEffectType type) => StatusEffects.Remove(type);

    public Intent SelectIntent(CombatContext context, SeededRandom rng)
    {
        var intent = IntentSelector(this, context, rng);
        CurrentIntent = intent;
        MoveHistory.Add(intent);
        return intent;
    }
}
