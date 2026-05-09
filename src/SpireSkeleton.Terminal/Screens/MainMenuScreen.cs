using SpireSkeleton.Core.Game;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Screens;

public class MainMenuScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private int _selected;
    private readonly string[] _options = { "Start New Run", "View Card Library", "Help", "Quit" };

    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public MainMenuScreen(ConsoleRenderer renderer)
    {
        _renderer = renderer;
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            AnsiColors.BrightRed + AsciiArt.Title + AnsiColors.Reset,
            AnsiColors.BrightYellow + AsciiArt.Subtitle + AnsiColors.Reset,
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}{AsciiArt.ThickDivider}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ""
        };

        for (var i = 0; i < _options.Length; i++)
        {
            var prefix = i == _selected
                ? $"{AnsiColors.BrightYellow}> {AnsiColors.BrightWhite}"
                : $"  {AnsiColors.Gray}";
            lines.Add(ConsoleRenderer.Center($"{prefix}{_options[i]}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }

        lines.Add("");
        lines.Add("");
        lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}[Up]/[Down] navigate  [Enter] select  [Esc] quit{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));

        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        switch (key.Key)
        {
            case ConsoleKey.UpArrow or ConsoleKey.K or ConsoleKey.W:
                _selected = (_selected - 1 + _options.Length) % _options.Length;
                break;
            case ConsoleKey.DownArrow or ConsoleKey.J or ConsoleKey.S:
                _selected = (_selected + 1) % _options.Length;
                break;
            case ConsoleKey.Enter:
                Choose();
                break;
            case ConsoleKey.Escape or ConsoleKey.Q:
                ShouldExit = true;
                NextScreen = null;
                break;
        }
    }

    private void Choose()
    {
        switch (_selected)
        {
            case 0:
                var run = RunFactory.NewIroncladRun();
                NextScreen = new MapScreen(_renderer, run);
                ShouldExit = true;
                break;
            case 1:
                NextScreen = new CardLibraryScreen(_renderer, this);
                ShouldExit = true;
                break;
            case 2:
                NextScreen = new HelpScreen(_renderer, this);
                ShouldExit = true;
                break;
            case 3:
                ShouldExit = true;
                NextScreen = null;
                break;
        }
    }
}
