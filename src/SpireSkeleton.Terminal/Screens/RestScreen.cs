using SpireSkeleton.Core.Game;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class RestScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private int _selected;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    private static readonly string[] Options =
    {
        "Rest (heal 30% of max HP)",
        "Smith (upgrade a card) [not implemented]",
        "Leave"
    };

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
            $"  {AnsiColors.BrightCyan}=== REST SITE ==={AnsiColors.Reset}",
            $"  {AnsiColors.Gray}{AsciiArt.ThinDivider}{AnsiColors.Reset}",
            "",
            $"  {AnsiColors.Gray}A warm fire crackles. Take a moment to recover.{AnsiColors.Reset}",
            "",
            $"  {AnsiColors.BrightWhite}{_run.Player.Class}{AnsiColors.Reset}   {HealthBar.RenderCompact(_run.Player.CurrentHp, _run.Player.MaxHp)}",
            "",
        };

        for (var i = 0; i < Options.Length; i++)
        {
            var prefix = i == _selected
                ? $"{AnsiColors.BrightYellow}> "
                : "  ";
            var color = i == _selected ? AnsiColors.BrightWhite : AnsiColors.Gray;
            lines.Add($"  {prefix}{color}{Options[i]}{AnsiColors.Reset}");
        }

        lines.Add("");
        lines.Add($"  {AnsiColors.Gray}[Up]/[Down] navigate  [Enter] select{AnsiColors.Reset}");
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
