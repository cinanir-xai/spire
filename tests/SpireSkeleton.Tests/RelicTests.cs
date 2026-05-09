using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Entities.Definitions;
using SpireSkeleton.Core.Events;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.Relics;
using SpireSkeleton.Core.StatusEffects;
using Xunit;

namespace SpireSkeleton.Tests;

public class RelicTests
{
    private static (RunContext, Enemy) Setup()
    {
        var run = RunFactory.NewIroncladRun(seed: 42);
        var enemy = JawWormEnemy.Create(run.Rng);
        return (run, enemy);
    }

    [Fact]
    public void BurningBlood_HealsAfterCombatVictory()
    {
        var run = RunFactory.NewIroncladRun(seed: 1);
        run.Player.CurrentHp = 50;
        run.Events.Publish(new CombatEndedEvent(true));
        Assert.Equal(56, run.Player.CurrentHp);
    }

    [Fact]
    public void BurningBlood_DoesNotHealAfterDefeat()
    {
        var run = RunFactory.NewIroncladRun(seed: 1);
        run.Player.CurrentHp = 50;
        run.Events.Publish(new CombatEndedEvent(false));
        Assert.Equal(50, run.Player.CurrentHp);
    }

    [Fact]
    public void Anchor_GivesTenBlockOnCombatStart()
    {
        var run = RunFactory.NewIroncladRun(seed: 2);
        var anchor = RelicLibrary.Create("anchor");
        run.Player.Relics.Add(anchor);
        anchor.Subscribe(run.Events, run);

        var (_, enemy) = Setup();
        var enemies = new List<Enemy> { enemy };
        var ctx = new CombatContext(run.Player, enemies, run.Events);
        run.Events.Publish(new CombatStartedEvent(ctx));
        Assert.Equal(10, run.Player.Block);
    }

    [Fact]
    public void Vajra_GivesOneStrengthOnCombatStart()
    {
        var run = RunFactory.NewIroncladRun(seed: 3);
        var vajra = RelicLibrary.Create("vajra");
        run.Player.Relics.Add(vajra);
        vajra.Subscribe(run.Events, run);

        var enemies = new List<Enemy> { JawWormEnemy.Create(run.Rng) };
        var ctx = new CombatContext(run.Player, enemies, run.Events);
        run.Events.Publish(new CombatStartedEvent(ctx));
        Assert.Equal(1, run.Player.GetStatusAmount(StatusEffectType.Strength));
    }

    [Fact]
    public void BagOfMarbles_AppliesVulnerableToAllEnemies()
    {
        var run = RunFactory.NewIroncladRun(seed: 4);
        var relic = RelicLibrary.Create("bag_of_marbles");
        run.Player.Relics.Add(relic);
        relic.Subscribe(run.Events, run);

        var enemies = new List<Enemy>
        {
            JawWormEnemy.Create(run.Rng),
            CultistEnemy.Create(run.Rng)
        };
        var ctx = new CombatContext(run.Player, enemies, run.Events);
        run.Events.Publish(new CombatStartedEvent(ctx));
        Assert.All(enemies, e => Assert.Equal(1, e.GetStatusAmount(StatusEffectType.Vulnerable)));
    }

    [Fact]
    public void RelicLibrary_CreatesByIdConsistently()
    {
        var a = RelicLibrary.Create("burning_blood");
        var b = RelicLibrary.Create("burning_blood");
        Assert.Equal(a.Id, b.Id);
        Assert.NotSame(a, b);
    }
}
