using SpireSkeleton.Core.Game;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Screens;

public class GameOverScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private readonly bool _victory;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public GameOverScreen(ConsoleRenderer renderer, RunContext run, bool victory)
    {
        _renderer = renderer;
        _run = run;
        _victory = victory;
        _run.State = victory ? RunState.Victory : RunState.GameOver;
    }

    public void Render()
    {
        var color = _victory ? AnsiColors.BrightGreen : AnsiColors.BrightRed;
        var title = _victory ? "VICTORY" : "GAME OVER";
        var lines = new List<string>
        {
            "",
            "",
            $"{color}{AsciiArt.GameOverArt}{AnsiColors.Reset}",
            "",
            ConsoleRenderer.Center($"{color}{(_victory ? "You climbed the Spire." : "Your soul has been claimed by the Spire.")}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightWhite}Floor reached: {_run.Floor}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            ConsoleRenderer.Center($"{AnsiColors.BrightWhite}Gold collected: ${_run.Player.Gold}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            ConsoleRenderer.Center($"{AnsiColors.BrightWhite}Cards in deck: {_run.Player.MasterDeck.Count}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            ConsoleRenderer.Center($"{AnsiColors.BrightWhite}Relics: {_run.Player.Relics.Count}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}Press ENTER to return to main menu{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth)
        };
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        ShouldExit = true;
        NextScreen = new MainMenuScreen(_renderer);
    }
}
