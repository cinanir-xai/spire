using SpireSkeleton.Core.Game;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Screens;

public class RestScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private int _selected;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    private static readonly string[] Options = { "Rest (heal 30% of max HP)", "Smith (upgrade a card) - not implemented", "Leave" };

    public RestScreen(ConsoleRenderer renderer, RunContext run)
    {
        _renderer = renderer;
        _run = run;
        _run.State = RunState.Rest;
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightCyan}═══ REST SITE ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}A warm fire crackles. Take a moment to recover.{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ConsoleRenderer.Center(@"
            (  )   (   )  )
             ) (   )  (  (
             ( )  (    ) )
             _____________
            <_____________> ___
            |             |/ _ \
            |               | | |
            |               |_| |
         ___|             |\___/
        /    \___________/    \
        \_____________________/", ConsoleRenderer.ScreenWidth),
            "",
            ""
        };
        for (var i = 0; i < Options.Length; i++)
        {
            var color = i == _selected ? AnsiColors.BrightYellow : AnsiColors.Gray;
            var prefix = i == _selected ? "►" : " ";
            lines.Add(ConsoleRenderer.Center($"{color}{prefix} {Options[i]}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }
        lines.Add("");
        lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}↑/↓ navigate · ENTER select{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        switch (key.Key)
        {
            case ConsoleKey.UpArrow or ConsoleKey.W:
                _selected = (_selected - 1 + Options.Length) % Options.Length;
                break;
            case ConsoleKey.DownArrow or ConsoleKey.S:
                _selected = (_selected + 1) % Options.Length;
                break;
            case ConsoleKey.Enter:
                if (_selected == 0)
                {
                    var heal = _run.Player.MaxHp * 30 / 100;
                    _run.Player.Heal(heal);
                }
                ShouldExit = true;
                NextScreen = new MapScreen(_renderer, _run);
                break;
        }
    }
}
