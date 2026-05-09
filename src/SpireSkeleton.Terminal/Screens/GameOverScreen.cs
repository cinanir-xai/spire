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
        var art = _victory ? AsciiArt.VictoryArt : AsciiArt.GameOverArt;
        var subtitle = _victory ? "You climbed the Spire." : "Your soul has been claimed by the Spire.";
        var lines = new List<string>
        {
            "",
            "",
            $"{color}{art}{AnsiColors.Reset}",
            "",
            $"  {color}{subtitle}{AnsiColors.Reset}",
            "",
            $"  {AnsiColors.BrightWhite}Floor reached:{AnsiColors.Reset}  {_run.Floor}",
            $"  {AnsiColors.BrightWhite}Gold collected:{AnsiColors.Reset} ${_run.Player.Gold}",
            $"  {AnsiColors.BrightWhite}Cards in deck:{AnsiColors.Reset}  {_run.Player.MasterDeck.Count}",
            $"  {AnsiColors.BrightWhite}Relics:{AnsiColors.Reset}         {_run.Player.Relics.Count}",
            "",
            "",
            $"  {AnsiColors.Gray}Press [Enter] to return to main menu{AnsiColors.Reset}"
        };
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        ShouldExit = true;
        NextScreen = new MainMenuScreen(_renderer);
    }
}
