using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Random;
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
        var lines = new List<string>
        {
            "",
            $"  {AnsiColors.BrightYellow}=== TREASURE ROOM ==={AnsiColors.Reset}",
            $"  {AnsiColors.Gray}{AsciiArt.ThinDivider}{AnsiColors.Reset}",
            "",
            $"  {AnsiColors.Gray}A bound chest sits before you.{AnsiColors.Reset}",
            ""
        };

        if (_opened)
        {
            lines.Add($"  {AnsiColors.BrightGreen}You found a relic:{AnsiColors.Reset} {AnsiColors.BrightYellow}{_relic.Name}{AnsiColors.Reset}");
            lines.Add($"  {AnsiColors.Gray}{_relic.Description}{AnsiColors.Reset}");
            lines.Add("");
            lines.Add($"  {AnsiColors.Gray}[Enter] continue{AnsiColors.Reset}");
        }
        else
        {
            lines.Add($"  {AnsiColors.Gray}[Enter] open chest  [S] skip{AnsiColors.Reset}");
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
