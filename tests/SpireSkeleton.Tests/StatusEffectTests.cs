using SpireSkeleton.Core.Cards.Definitions;
using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Entities.Definitions;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;
using Xunit;

namespace SpireSkeleton.Tests;

public class StatusEffectTests
{
    [Fact]
    public void Vulnerable_DecaysAtTurnEnd()
    {
        var enemy = JawWormEnemy.Create(new SeededRandom(1));
        enemy.ApplyStatus(StatusEffectType.Vulnerable, 2);
        var player = new Player { MaxHp = 50, CurrentHp = 50, MaxEnergy = 3, Energy = 3 };
        var bus = new EventBus();
        var encounter = new CombatEncounter(player, new List<Enemy> { enemy }, bus, new SeededRandom(0));
        encounter.Start();
        encounter.EndPlayerTurn();
        Assert.Equal(1, enemy.GetStatusAmount(StatusEffectType.Vulnerable));
    }

    [Fact]
    public void StatusInfo_KnowsMetadata()
    {
        var meta = StatusEffectInfo.Get(StatusEffectType.Vulnerable);
        Assert.True(meta.IsDebuff);
        Assert.True(meta.DecaysEachTurn);
        Assert.Equal("Vulnerable", meta.Name);
    }

    [Fact]
    public void Strength_StacksAdditively()
    {
        var player = new Player { MaxHp = 50, CurrentHp = 50 };
        player.ApplyStatus(StatusEffectType.Strength, 2);
        player.ApplyStatus(StatusEffectType.Strength, 3);
        Assert.Equal(5, player.GetStatusAmount(StatusEffectType.Strength));
    }

    [Fact]
    public void Intangible_ReducesAttackDamageToOne()
    {
        var player = new Player { MaxHp = 50, CurrentHp = 50 };
        player.ApplyStatus(StatusEffectType.Intangible, 1);
        var dmg = player.TakeDamage(20, true);
        Assert.Equal(1, dmg);
        Assert.Equal(49, player.CurrentHp);
    }

    [Fact]
    public void Artifact_NegatesIncomingDebuff()
    {
        var enemy = JawWormEnemy.Create(new SeededRandom(2));
        enemy.ApplyStatus(StatusEffectType.Artifact, 1);
        enemy.ApplyStatus(StatusEffectType.Vulnerable, 2);
        Assert.False(enemy.HasStatus(StatusEffectType.Vulnerable));
        Assert.False(enemy.HasStatus(StatusEffectType.Artifact));
    }

    [Fact]
    public void RemoveStatus_CleansEffect()
    {
        var player = new Player { MaxHp = 50, CurrentHp = 50 };
        player.ApplyStatus(StatusEffectType.Strength, 5);
        player.RemoveStatus(StatusEffectType.Strength);
        Assert.False(player.HasStatus(StatusEffectType.Strength));
    }
}
