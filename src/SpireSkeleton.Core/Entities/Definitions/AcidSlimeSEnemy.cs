using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities.Definitions;

public static class AcidSlimeSEnemy
{
    public const string Art = @"
    .-""""""-.
   /        \
  | o    o  |
   \   ~~   /
    '-....-'";

    public static Enemy Create(SeededRandom rng)
    {
        var hp = rng.Next(8, 13);
        return new Enemy
        {
            Id = "acid_slime_s",
            Name = "Acid Slime (S)",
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
            return rng.Chance(0.5)
                ? new Intent { Type = IntentType.Attack, Damage = 3 }
                : new Intent
                {
                    Type = IntentType.Debuff,
                    Description = "Apply 1 Weak.",
                    Action = (c, e) => c.ApplyStatus(c.Player, StatusEffectType.Weak, 1)
                };
        }
        var last = self.MoveHistory[^1];
        return last.Type == IntentType.Attack
            ? new Intent
            {
                Type = IntentType.Debuff,
                Description = "Apply 1 Weak.",
                Action = (c, e) => c.ApplyStatus(c.Player, StatusEffectType.Weak, 1)
            }
            : new Intent { Type = IntentType.Attack, Damage = 3 };
    }
}
