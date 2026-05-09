using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Entities.Definitions;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;
using Xunit;

namespace SpireSkeleton.Tests;

public class EnemyAITests
{
    [Fact]
    public void JawWorm_OpeningMoveIsChomp()
    {
        var rng = new SeededRandom(0);
        var jaw = JawWormEnemy.Create(rng);
        var player = new Player { MaxHp = 80, CurrentHp = 80 };
        var ctx = new CombatContext(player, new List<Enemy> { jaw }, new EventBus());
        var intent = jaw.SelectIntent(ctx, rng);
        Assert.Equal(IntentType.Attack, intent.Type);
        Assert.Equal(11, intent.Damage);
    }

    [Fact]
    public void Cultist_FirstTurnIsRitual()
    {
        var rng = new SeededRandom(0);
        var cultist = CultistEnemy.Create(rng);
        var player = new Player { MaxHp = 80, CurrentHp = 80 };
        var ctx = new CombatContext(player, new List<Enemy> { cultist }, new EventBus());
        var intent = cultist.SelectIntent(ctx, rng);
        Assert.Equal(IntentType.Buff, intent.Type);
    }

    [Fact]
    public void Cultist_GainsRitualOnFirstTurn()
    {
        var rng = new SeededRandom(0);
        var cultist = CultistEnemy.Create(rng);
        var player = new Player { MaxHp = 80, CurrentHp = 80 };
        var bus = new EventBus();
        var ctx = new CombatContext(player, new List<Enemy> { cultist }, bus);
        var intent = cultist.SelectIntent(ctx, rng);
        intent.Action?.Invoke(ctx, cultist);
        Assert.Equal(3, cultist.GetStatusAmount(StatusEffectType.Ritual));
    }

    [Fact]
    public void Enemy_DiesAtZeroHp()
    {
        var enemy = JawWormEnemy.Create(new SeededRandom(0));
        enemy.TakeDamage(9999, true);
        Assert.False(enemy.IsAlive);
    }

    [Fact]
    public void EnemyLibrary_CanCreateAllRegisteredEnemies()
    {
        foreach (var (id, _) in EnemyLibrary.Factories)
        {
            var enemy = EnemyLibrary.Create(id, new SeededRandom(0));
            Assert.False(string.IsNullOrEmpty(enemy.Name));
            Assert.True(enemy.MaxHp > 0);
        }
    }
}
