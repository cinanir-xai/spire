using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities.Definitions;

public static class CultistEnemy
{
    public const string Art = @"
      ___
     /   \
    | (o) |
     \___/
      |||
     /   \
    /_____\";

    public static Enemy Create(SeededRandom rng)
    {
        var hp = rng.Next(48, 55);
        return new Enemy
        {
            Id = "cultist",
            Name = "Cultist",
            AsciiArt = Art,
            MaxHp = hp,
            CurrentHp = hp,
            IntentSelector = SelectIntent
        };
    }

    private static Intent SelectIntent(Enemy self, CombatContext ctx, SeededRandom rng)
    {
        if (self.MoveHistory.Count == 0)
        {
            return new Intent
            {
                Type = IntentType.Buff,
                Description = "Incantation: Gain 3 Ritual.",
                Action = (c, e) => e.ApplyStatus(StatusEffectType.Ritual, 3)
            };
        }
        return new Intent { Type = IntentType.Attack, Damage = 6 };
    }
}
