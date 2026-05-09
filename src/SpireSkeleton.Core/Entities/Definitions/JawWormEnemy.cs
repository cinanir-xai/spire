using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;

namespace SpireSkeleton.Core.Entities.Definitions;

public static class JawWormEnemy
{
    public const string Art = @"
   _.--""""""--._
  /  o     o  \
 |  /\  /\   |
 |  \/  \/   |
  \  ^^^^   /
   '------'";

    public static Enemy Create(SeededRandom rng)
    {
        var hp = rng.Next(40, 45);
        return new Enemy
        {
            Id = "jaw_worm",
            Name = "Jaw Worm",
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
            return new Intent { Type = IntentType.Attack, Damage = 11 };
        }

        var roll = rng.NextDouble();
        var lastTwo = self.MoveHistory.TakeLast(2).Select(m => m.Type).ToList();

        if (roll < 0.45 && !(lastTwo.Count == 2 && lastTwo.All(t => t == IntentType.AttackDefend)))
        {
            return new Intent { Type = IntentType.AttackDefend, Damage = 7, Block = 5 };
        }
        if (roll < 0.75 && !(lastTwo.Count >= 1 && lastTwo[^1] == IntentType.Buff))
        {
            return new Intent { Type = IntentType.Buff, Description = "Snarl: Gain 3 Strength and 6 Block." };
        }
        if (!(lastTwo.Count == 2 && lastTwo.All(t => t == IntentType.Attack)))
        {
            return new Intent { Type = IntentType.Attack, Damage = 11 };
        }
        return new Intent { Type = IntentType.AttackDefend, Damage = 7, Block = 5 };
    }
}
