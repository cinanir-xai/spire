using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Combat;
using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class CombatScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private readonly CombatEncounter _combat;
    private readonly List<string> _combatLog = new();
    private int _selectedEnemy;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public CombatScreen(ConsoleRenderer renderer, RunContext run, List<Enemy> enemies, bool isBoss, bool isElite)
    {
        _renderer = renderer;
        _run = run;
        _run.State = RunState.Combat;
        _combat = new CombatEncounter(run.Player, enemies, run.Events, run.Rng, isBoss, isElite);
        SubscribeLog();
        _combat.Start();
    }

    private void SubscribeLog()
    {
        _run.Events.Subscribe<Core.Events.CardPlayedEvent>(e => Log($"You play {e.Card.Name}."));
        _run.Events.Subscribe<Core.Events.DamageDealtEvent>(e => Log($"{e.Source.Name} -> {e.Target.Name} for {e.Amount}."));
        _run.Events.Subscribe<Core.Events.EnemyKilledEvent>(e => Log($"{e.Enemy.Name} defeated."));
        _run.Events.Subscribe<Core.Events.TurnStartedEvent>(e =>
        {
            if (e.IsPlayerTurn) Log($"-- Turn {e.TurnNumber} --");
        });
    }

    private void Log(string entry)
    {
        _combatLog.Add(entry);
        if (_combatLog.Count > 10) _combatLog.RemoveAt(0);
    }

    public void Render()
    {
        var lines = new List<string>();
        var label = _combat.IsBossFight ? " [BOSS]" : _combat.IsEliteFight ? " [ELITE]" : "";
        lines.Add("");
        lines.Add($"  {AnsiColors.BrightRed}=== COMBAT - Floor {_run.Floor}{label} ==={AnsiColors.Reset}");
        lines.Add($"  {AnsiColors.Gray}{AsciiArt.ThinDivider}{AnsiColors.Reset}");
        lines.Add("");

        var playerBlock = PlayerWidget.Render(_run.Player);
        var enemiesBlock = new List<string>();
        var enemies = _combat.Context.Enemies;
        for (var i = 0; i < enemies.Count; i++)
        {
            var rendered = EnemyWidget.Render(enemies[i], i + 1, _selectedEnemy == i && enemies[i].IsAlive);
            enemiesBlock.AddRange(rendered);
            enemiesBlock.Add("");
        }

        var combined = ConsoleRenderer.SideBySide(playerBlock, enemiesBlock, gap: 8);
        lines.AddRange(combined.Select(l => "  " + l));

        lines.Add("");
        lines.Add($"  {AnsiColors.Gray}{AsciiArt.ThinDivider}{AnsiColors.Reset}");
        lines.Add($"  {AnsiColors.BrightWhite}HAND{AnsiColors.Reset}");
        var hand = _run.Player.Hand;
        if (hand.Count == 0)
        {
            lines.Add($"  {AnsiColors.Gray}(empty){AnsiColors.Reset}");
        }
        else
        {
            for (var i = 0; i < hand.Count; i++)
            {
                lines.Add(CardWidget.RenderRow(hand[i], i + 1, hand[i].IsPlayable(_run.Player.Energy)));
            }
        }

        lines.Add("");
        lines.Add($"  {AnsiColors.Gray}Draw {AnsiColors.Reset}{AnsiColors.BrightWhite}{_run.Player.DrawPile.Count}{AnsiColors.Reset}   " +
                  $"{AnsiColors.Gray}Discard {AnsiColors.Reset}{AnsiColors.BrightWhite}{_run.Player.DiscardPile.Count}{AnsiColors.Reset}   " +
                  $"{AnsiColors.Gray}Exhaust {AnsiColors.Reset}{AnsiColors.BrightWhite}{_run.Player.ExhaustPile.Count}{AnsiColors.Reset}");
        lines.Add("");
        lines.Add($"  {AnsiColors.Gray}-- Combat Log --{AnsiColors.Reset}");
        foreach (var entry in _combatLog)
        {
            lines.Add($"  {AnsiColors.Gray}- {AnsiColors.Reset}{entry}");
        }
        lines.Add("");
        lines.Add($"  {AnsiColors.Gray}[1-9] play card  [<]/[>] switch enemy  [E] end turn  [Esc] menu{AnsiColors.Reset}");

        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        if (_combat.Phase == CombatPhase.Victory)
        {
            ShouldExit = true;
            NextScreen = new RewardScreen(_renderer, _run, _combat.IsBossFight, _combat.IsEliteFight);
            return;
        }
        if (_combat.Phase == CombatPhase.Defeat)
        {
            ShouldExit = true;
            NextScreen = new GameOverScreen(_renderer, _run, false);
            return;
        }

        var enemies = _combat.Context.Enemies;
        var aliveEnemies = enemies.Where(e => e.IsAlive).ToList();
        if (aliveEnemies.Count == 0) return;
        if (_selectedEnemy >= enemies.Count || !enemies[_selectedEnemy].IsAlive)
        {
            _selectedEnemy = enemies.IndexOf(aliveEnemies[0]);
        }

        switch (key.Key)
        {
            case ConsoleKey.E:
                _combat.EndPlayerTurn();
                break;
            case ConsoleKey.LeftArrow or ConsoleKey.A:
                _selectedEnemy = PrevAlive(enemies, _selectedEnemy);
                break;
            case ConsoleKey.RightArrow or ConsoleKey.D:
                _selectedEnemy = NextAlive(enemies, _selectedEnemy);
                break;
            case ConsoleKey.Escape:
                ShouldExit = true;
                NextScreen = new MainMenuScreen(_renderer);
                break;
            default:
                if (char.IsDigit(key.KeyChar))
                {
                    var idx = key.KeyChar - '1';
                    if (idx < 0 || idx >= _run.Player.Hand.Count) return;
                    var card = _run.Player.Hand[idx];
                    if (!card.IsPlayable(_run.Player.Energy))
                    {
                        Log($"Not enough energy for {card.Name}.");
                        return;
                    }
                    ICombatant? target = card.Target switch
                    {
                        CardTarget.SingleEnemy => enemies[_selectedEnemy],
                        CardTarget.RandomEnemy => _run.Rng.Pick(aliveEnemies),
                        _ => null
                    };
                    _combat.TryPlayCard(card, target);
                }
                break;
        }
    }

    private static int NextAlive(List<Enemy> enemies, int from)
    {
        for (var i = 1; i <= enemies.Count; i++)
        {
            var idx = (from + i) % enemies.Count;
            if (enemies[idx].IsAlive) return idx;
        }
        return from;
    }

    private static int PrevAlive(List<Enemy> enemies, int from)
    {
        for (var i = 1; i <= enemies.Count; i++)
        {
            var idx = (from - i + enemies.Count) % enemies.Count;
            if (enemies[idx].IsAlive) return idx;
        }
        return from;
    }
}
