using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Relics;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Screens;

public class TreasureScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private readonly Relic _relic;
    private bool _opened;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public TreasureScreen(ConsoleRenderer renderer, RunContext run)
    {
        _renderer = renderer;
        _run = run;
        _run.State = RunState.Treasure;
        var pool = RelicLibrary.AllCommon().ToList();
        _relic = run.Rng.Pick(pool);
    }

    public void Render()
    {
        var chest = _opened ? @"
       __________
      /\         \
     /  \  ◆◆◆ \
    /    \________\
    \    /        /
     \  /  ____  /
      \/__/   /_/" : @"
       __________
      /          \
     /            \
    /______________\
    |  ▓▓▓▓▓▓▓▓  |
    |  ▓ TREASURE ▓ |
    |  ▓▓▓▓▓▓▓▓  |
    |____________|";

        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightYellow}═══ TREASURE ROOM ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            ""
        };
        foreach (var line in chest.Split('\n'))
        {
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.BrightYellow}{line}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }
        lines.Add("");
        if (_opened)
        {
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.BrightGreen}You found: {AnsiColors.BrightYellow}{_relic.Name}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}{_relic.Description}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
            lines.Add("");
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}ENTER to continue{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }
        else
        {
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}A bound chest sits before you. ENTER to open · S to skip{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        if (!_opened)
        {
            if (key.Key == ConsoleKey.Enter)
            {
                _opened = true;
                _run.Player.Relics.Add(_relic);
                _relic.Subscribe(_run.Events, _run);
            }
            else if (key.Key == ConsoleKey.S || key.Key == ConsoleKey.Escape)
            {
                ShouldExit = true;
                NextScreen = new MapScreen(_renderer, _run);
            }
            return;
        }
        if (key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Escape)
        {
            ShouldExit = true;
            NextScreen = new MapScreen(_renderer, _run);
        }
    }
}
