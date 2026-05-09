using SpireSkeleton.Core.Combat;

namespace SpireSkeleton.Core.Cards;

public interface ICardEffect
{
    void Apply(CombatContext context, ICombatant source, ICombatant? target);
    string Describe();
}
