using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Combat;

public interface ICombatant
{
    string Name { get; }
    int CurrentHp { get; }
    int MaxHp { get; }
    int Block { get; set; }
    bool IsAlive { get; }
    Dictionary<StatusEffectType, StatusEffect> StatusEffects { get; }

    int TakeDamage(int amount, bool isAttack);
    void Heal(int amount);
    void GainBlock(int amount);
    void ResetBlock();
    void ApplyStatus(StatusEffectType type, int amount);
    bool HasStatus(StatusEffectType type);
    int GetStatusAmount(StatusEffectType type);
    void RemoveStatus(StatusEffectType type);
}
