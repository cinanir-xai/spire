using SpireSkeleton.Core.Game;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Screens;

public class EventScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public EventScreen(ConsoleRenderer renderer, RunContext run)
    {
        _renderer = renderer;
        _run = run;
        _run.State = RunState.Event;
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightGreen}═══ A STRANGE ENCOUNTER ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}Mist swirls around you. A figure emerges, offering passage…{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ConsoleRenderer.Center(@"
              .-.
             ( ( )
              | |
              | |
              | |
             /  \
            /    \
           /______\", ConsoleRenderer.ScreenWidth),
            "",
            $"  {AnsiColors.BrightYellow}[1]{AnsiColors.Reset} Accept the offer (gain 25 gold, lose 5 HP)",
            $"  {AnsiColors.BrightYellow}[2]{AnsiColors.Reset} Refuse and continue (no effect)",
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}Press 1 or 2 to choose{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth)
        };
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        if (key.KeyChar == '1')
        {
            _run.Player.Gold += 25;
            _run.Player.TakeDamage(5, false);
            ShouldExit = true;
            NextScreen = new MapScreen(_renderer, _run);
        }
        else if (key.KeyChar == '2' || key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Escape)
        {
            ShouldExit = true;
            NextScreen = new MapScreen(_renderer, _run);
        }
    }
}
