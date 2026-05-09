using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities.Definitions;

public static class GremlinNobEnemy
{
    public const string Art = @"
       ___
      /   \
     | x x |
     |  >  |
      \___/
     //   \\
    //  W  \\
   //_______\\";

    public static Enemy Create(SeededRandom rng)
    {
        var hp = rng.Next(82, 87);
        return new Enemy
        {
            Id = "gremlin_nob",
            Name = "Gremlin Nob",
            AsciiArt = Art,
            MaxHp = hp,
            CurrentHp = hp,
            IsElite = true,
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
                Description = "Bellow: Gain 2 Enrage.",
                Action = (c, e) => e.ApplyStatus(StatusEffectType.Strength, 2)
            };
        }
        var roll = rng.NextDouble();
        if (roll < 0.33)
        {
            return new Intent
            {
                Type = IntentType.AttackDebuff,
                Damage = 6,
                Description = "Skull Bash: Deal 6 damage. Apply 2 Vulnerable.",
                Action = (c, e) =>
                {
                    var dmg = 6 + e.GetStatusAmount(StatusEffectType.Strength);
                    if (c.Player.HasStatus(StatusEffectType.Vulnerable)) dmg = (int)Math.Floor(dmg * 1.5);
                    c.DealAttackDamage(e, c.Player, dmg);
                    c.ApplyStatus(c.Player, StatusEffectType.Vulnerable, 2);
                }
            };
        }
        return new Intent { Type = IntentType.Attack, Damage = 14 };
    }
}
