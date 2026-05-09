using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Cards.Definitions;
using SpireSkeleton.Core.Cards.Effects;
using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Entities.Definitions;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.StatusEffects;
using Xunit;

namespace SpireSkeleton.Tests;

public class CombatTests
{
    private static (Player, Enemy, CombatContext, EventBus) Setup()
    {
        var player = new Player { Name = "Test", MaxHp = 50, CurrentHp = 50, MaxEnergy = 3, Energy = 3, HandSize = 5 };
        var enemy = JawWormEnemy.Create(new SeededRandom(42));
        var bus = new EventBus();
        var context = new CombatContext(player, new List<Enemy> { enemy }, bus);
        return (player, enemy, context, bus);
    }

    [Fact]
    public void Block_AbsorbsAttackDamage()
    {
        var (player, _, _, _) = Setup();
        player.GainBlock(5);
        var hpDamage = player.TakeDamage(7, true);
        Assert.Equal(2, hpDamage);
        Assert.Equal(48, player.CurrentHp);
        Assert.Equal(0, player.Block);
    }

    [Fact]
    public void Block_DoesNotApplyToLoseHpDamage()
    {
        var (player, _, _, _) = Setup();
        player.GainBlock(10);
        var hpDamage = player.TakeDamage(5, false);
        Assert.Equal(5, hpDamage);
        Assert.Equal(45, player.CurrentHp);
        Assert.Equal(10, player.Block);
    }

    [Fact]
    public void StrikeCard_DealsBaseDamage()
    {
        var (player, enemy, ctx, _) = Setup();
        var strike = StrikeCard.Create();
        strike.Play(ctx, player, enemy);
        Assert.Equal(enemy.MaxHp - 6, enemy.CurrentHp);
    }

    [Fact]
    public void Vulnerable_Increases_DamageBy50Percent()
    {
        var (player, enemy, ctx, _) = Setup();
        enemy.ApplyStatus(StatusEffectType.Vulnerable, 1);
        var strike = StrikeCard.Create();
        var initialHp = enemy.CurrentHp;
        strike.Play(ctx, player, enemy);
        Assert.Equal(initialHp - 9, enemy.CurrentHp);
    }

    [Fact]
    public void Strength_Increases_OutgoingDamage()
    {
        var (player, enemy, ctx, _) = Setup();
        player.ApplyStatus(StatusEffectType.Strength, 3);
        var strike = StrikeCard.Create();
        var initialHp = enemy.CurrentHp;
        strike.Play(ctx, player, enemy);
        Assert.Equal(initialHp - 9, enemy.CurrentHp);
    }

    [Fact]
    public void Weak_Reduces_OutgoingDamageBy25Percent()
    {
        var (player, enemy, ctx, _) = Setup();
        player.ApplyStatus(StatusEffectType.Weak, 1);
        var strike = StrikeCard.Create();
        var initialHp = enemy.CurrentHp;
        strike.Play(ctx, player, enemy);
        Assert.Equal(initialHp - 4, enemy.CurrentHp);
    }

    [Fact]
    public void DefendCard_GrantsBlock()
    {
        var (player, _, ctx, _) = Setup();
        var defend = DefendCard.Create();
        defend.Play(ctx, player, null);
        Assert.Equal(5, player.Block);
    }

    [Fact]
    public void BashCard_AppliesVulnerable()
    {
        var (player, enemy, ctx, _) = Setup();
        var bash = BashCard.Create();
        bash.Play(ctx, player, enemy);
        Assert.Equal(2, enemy.GetStatusAmount(StatusEffectType.Vulnerable));
    }

    [Fact]
    public void UpgradedStrike_DealsNineDamage()
    {
        var (player, enemy, ctx, _) = Setup();
        var strike = StrikeCard.Create();
        strike.Upgrade();
        strike.Play(ctx, player, enemy);
        Assert.Equal(enemy.MaxHp - 9, enemy.CurrentHp);
    }

    [Fact]
    public void DamageBeyondHp_DoesNotMakeHpNegative()
    {
        var (player, _, _, _) = Setup();
        player.TakeDamage(9999, true);
        Assert.Equal(0, player.CurrentHp);
        Assert.False(player.IsAlive);
    }

    [Fact]
    public void EncounterEnds_WhenAllEnemiesDead()
    {
        var (player, enemy, ctx, bus) = Setup();
        var encounter = new CombatEncounter(player, ctx.Enemies, bus, new SeededRandom(0));
        encounter.Start();
        enemy.TakeDamage(9999, true);
        encounter.CheckCombatEnd();
        Assert.Equal(CombatPhase.Victory, encounter.Phase);
    }

    [Fact]
    public void EncounterEnds_WhenPlayerDies()
    {
        var (player, _, ctx, bus) = Setup();
        var encounter = new CombatEncounter(player, ctx.Enemies, bus, new SeededRandom(0));
        encounter.Start();
        player.TakeDamage(9999, true);
        encounter.CheckCombatEnd();
        Assert.Equal(CombatPhase.Defeat, encounter.Phase);
    }
}
