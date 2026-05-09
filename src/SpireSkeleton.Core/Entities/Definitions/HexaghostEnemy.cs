using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;

namespace SpireSkeleton.Core.Entities.Definitions;

public static class HexaghostEnemy
{
    public const string Art = @"
        .  .
       /||\/||\
      / || || \
     /  ||*||  \
    |   \||/   |
    |   /||\   |
     \  ||*||  /
      \ || || /
       \||/\||/
        '  '";

    public static Enemy Create(SeededRandom rng)
    {
        var hp = 250;
        return new Enemy
        {
            Id = "hexaghost",
            Name = "Hexaghost",
            AsciiArt = Art,
            MaxHp = hp,
            CurrentHp = hp,
            IsBoss = true,
            IntentSelector = SelectIntent
        };
    }

    private static Intent SelectIntent(Enemy self, CombatContext ctx, SeededRandom rng)
    {
        if (self.MoveHistory.Count == 0)
        {
            return new Intent
            {
                Type = IntentType.Unknown,
                Description = "Activate: Reveal pattern based on player HP."
            };
        }
        var turn = self.MoveHistory.Count;
        return (turn % 6) switch
        {
            1 => new Intent { Type = IntentType.Attack, Damage = 6, Hits = 6, Description = "Divider: Deal 6 damage 6 times." },
            2 => new Intent { Type = IntentType.AttackDefend, Damage = 5, Block = 12, Description = "Sear: Add 1 Burn. Deal 5 damage." },
            3 => new Intent { Type = IntentType.Attack, Damage = 6, Description = "Tackle: Deal 6 damage twice.", Hits = 2 },
            4 => new Intent { Type = IntentType.Defend, Block = 12, Description = "Inflame: Gain 2 Strength. Gain 12 Block." },
            5 => new Intent { Type = IntentType.Attack, Damage = 20, Description = "Inferno: Deal 20 damage. Upgrade all Burns." },
            _ => new Intent { Type = IntentType.Attack, Damage = 6, Hits = 2, Description = "Tackle: Deal 6 damage twice." }
        };
    }
}
