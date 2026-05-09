using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities.Definitions;

public static class LouseEnemy
{
    public const string Art = @"
     ___
    /   \__
   /  o  o \
   \      _/
    \_/\_/  ";

    public static Enemy Create(SeededRandom rng)
    {
        var hp = rng.Next(10, 16);
        return new Enemy
        {
            Id = "louse",
            Name = "Red Louse",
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
            self.ApplyStatus(StatusEffectType.Strength, rng.Next(3, 8));
        }
        var roll = rng.NextDouble();
        if (roll < 0.75)
        {
            return new Intent { Type = IntentType.Attack, Damage = 5 };
        }
        return new Intent
        {
            Type = IntentType.Buff,
            Description = "Grow: Gain 3 Strength.",
            Action = (c, e) => e.ApplyStatus(StatusEffectType.Strength, 3)
        };
    }
}
