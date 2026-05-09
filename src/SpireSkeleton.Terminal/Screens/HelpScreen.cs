using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Screens;

public class HelpScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly IScreen _back;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public HelpScreen(ConsoleRenderer renderer, IScreen back)
    {
        _renderer = renderer;
        _back = back;
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightYellow}═══ HELP ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            $"  {AnsiColors.BrightWhite}OBJECTIVE{AnsiColors.Reset}",
            $"  Climb the Spire by clearing rooms. Defeat enemies, collect cards and relics, and reach the boss.",
            "",
            $"  {AnsiColors.BrightWhite}COMBAT{AnsiColors.Reset}",
            $"  • Each turn you draw a hand of cards and have 3 Energy.",
            $"  • Play cards by pressing their number. Cards may need a target.",
            $"  • {AnsiColors.BrightRed}Attack{AnsiColors.Reset} cards deal damage.",
            $"  • {AnsiColors.BrightGreen}Skill{AnsiColors.Reset} cards provide block, draw, or buffs.",
            $"  • {AnsiColors.BrightMagenta}Power{AnsiColors.Reset} cards have ongoing effects for the rest of combat.",
            $"  • Press {AnsiColors.BrightYellow}E{AnsiColors.Reset} to end your turn.",
            "",
            $"  {AnsiColors.BrightWhite}MAP{AnsiColors.Reset}",
            $"  • Use number keys to select an available next room.",
            $"  • {AsciiArt.MapMarkerCombat} Combat   {AsciiArt.MapMarkerElite} Elite   {AsciiArt.MapMarkerBoss} Boss",
            $"  • {AsciiArt.MapMarkerRest} Rest     {AsciiArt.MapMarkerShop} Shop    {AsciiArt.MapMarkerTreasure} Treasure",
            $"  • {AsciiArt.MapMarkerEvent} Event    {AsciiArt.MapMarkerUnknown} Unknown",
            "",
            $"  {AnsiColors.BrightWhite}STATUS EFFECTS{AnsiColors.Reset}",
            $"  • {AnsiColors.BrightRed}Vulnerable{AnsiColors.Reset}: take 50% more attack damage.",
            $"  • {AnsiColors.BrightRed}Weak{AnsiColors.Reset}: deal 25% less damage.",
            $"  • {AnsiColors.BrightGreen}Strength{AnsiColors.Reset}: deal more damage with attacks.",
            $"  • {AnsiColors.BrightGreen}Dexterity{AnsiColors.Reset}: gain more block from skills.",
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}Press any key to return…{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
        };
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        ShouldExit = true;
        NextScreen = _back;
    }
}
